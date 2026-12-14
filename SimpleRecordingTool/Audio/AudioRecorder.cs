using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace SimpleRecordingTool.Audio
{
    /// <summary>
    /// 音频录制器
    /// 采集实例常驻运行，录制只是写文件开关，因此电平与录制状态完全解耦
    /// 不引用任何界面类型，可脱离窗体独立运行
    /// </summary>
    public sealed class AudioRecorder : IDisposable
    {
        /// <summary>
        /// 单次录音允许写入的最大字节数
        /// WAV 文件头使用 32 位长度字段，超过约 4 GB 会导致文件损坏
        /// </summary>
        private const long MaxRecordedBytes = 3900000000L;

        /// <summary>
        /// 采集缓冲时长，毫秒
        /// NAudio 默认 100ms 会让电平明显滞后，取 25ms 属 WASAPI 安全区间
        /// </summary>
        private const int CaptureBufferMilliseconds = 25;

        /// <summary>
        /// 未收到数据多久后判定电平为 0，毫秒
        /// 无音频播放时 Loopback 可能根本不投递数据包，电平会卡在最后一个值
        /// </summary>
        private const int SilenceTimeoutMilliseconds = 150;

        /// <summary>
        /// 丢弃前一段录音时需要确认的最短时长，秒
        /// </summary>
        private const int DiscardConfirmSeconds = 10;

        /// <summary>
        /// 采集对象，为空表示当前未在监听
        /// </summary>
        private WasapiCapture _capture;

        /// <summary>
        /// WAV 写入器，仅由采集线程访问
        /// </summary>
        private WaveFileWriter _writer;

        /// <summary>
        /// 写入器访问锁
        /// 采集线程写入与停止线程关闭写入器互斥，避免并发访问同一文件流
        /// </summary>
        private readonly object _writeLock = new object();

        /// <summary>
        /// 临时文件路径
        /// </summary>
        private string _tempFilePath;

        /// <summary>
        /// 已写入的 PCM 字节数，用于换算已录时长
        /// </summary>
        private long _writtenBytes;

        /// <summary>
        /// 每秒字节数，用于把已写字节数换算为时长
        /// </summary>
        private int _bytesPerSecond;

        /// <summary>
        /// 最近一次采集块的归一化峰值，由采集线程写入、界面线程读取
        /// </summary>
        private volatile float _peak;

        /// <summary>
        /// 最近一次收到采集数据的时刻，由采集线程写入、界面线程读取
        /// </summary>
        private long _lastDataTicks;

        /// <summary>
        /// 是否已请求停止，用于阻止重复停止
        /// </summary>
        private volatile bool _stopRequested;

        /// <summary>
        /// 是否已释放
        /// </summary>
        private bool _disposed;

        /// <summary>
        /// 初始化音频录制器
        /// 构造期间不访问任何音频设备，设备访问推迟到 StartMonitoring
        /// </summary>
        public AudioRecorder()
        {
            State = RecorderState.Ready;
        }

        /// <summary>
        /// 采集异常事件
        /// 设备拔出等异常导致采集中断时触发，事件在采集线程上触发
        /// </summary>
        public event EventHandler<RecorderStoppedEventArgs> CaptureFailed;

        /// <summary>
        /// 录制结束事件
        /// 正常停止与异常中断都会触发，事件在采集线程上触发
        /// </summary>
        public event EventHandler<RecorderStoppedEventArgs> Stopped;

        /// <summary>
        /// 获取当前录制状态
        /// </summary>
        public RecorderState State { get; private set; }

        /// <summary>
        /// 获取是否正在监听音频设备
        /// </summary>
        public bool IsMonitoring
        {
            get { return _capture != null; }
        }

        /// <summary>
        /// 获取是否已请求停止但采集线程尚未收尾
        /// </summary>
        public bool IsStopping
        {
            get { return _stopRequested; }
        }

        /// <summary>
        /// 获取已录制时长
        /// 按实际写入的字节数换算，暂停期间不会增长
        /// </summary>
        public TimeSpan Elapsed
        {
            get
            {
                if (_bytesPerSecond <= 0)
                {
                    return TimeSpan.Zero;
                }

                long bytes = Interlocked.Read(ref _writtenBytes);
                return TimeSpan.FromSeconds((double)bytes / _bytesPerSecond);
            }
        }

        /// <summary>
        /// 获取当前归一化峰值
        /// 取值范围 0 到 1。超过超时未收到数据时返回 0，不受录制状态影响
        /// </summary>
        public float CurrentPeak
        {
            get
            {
                long lastTicks = Interlocked.Read(ref _lastDataTicks);
                if (lastTicks == 0)
                {
                    return 0f;
                }

                long elapsedMs = (DateTime.UtcNow.Ticks - lastTicks) / TimeSpan.TicksPerMillisecond;
                if (elapsedMs > SilenceTimeoutMilliseconds)
                {
                    return 0f;
                }

                return _peak;
            }
        }

        /// <summary>
        /// 获取当前录音的格式描述
        /// </summary>
        public string FormatDescription { get; private set; }

        /// <summary>
        /// 获取未能在清理时删除的临时文件路径
        /// 保存或丢弃录制后若该值非空，界面应提示用户手动删除该文件
        /// </summary>
        public string LeftoverTempFilePath
        {
            get
            {
                string path = _tempFilePath;
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                {
                    return null;
                }

                return path;
            }
        }

        /// <summary>
        /// 判断丢弃当前录音前是否需要用户确认
        /// 已停止且未保存的录音超过指定时长时需要确认
        /// </summary>
        /// <returns>需要确认返回 true，否则返回 false</returns>
        public bool RequiresDiscardConfirmation()
        {
            return State == RecorderState.Stopped && Elapsed.TotalSeconds > DiscardConfirmSeconds;
        }

        /// <summary>
        /// 开始监听指定录制源
        /// 采集实例常驻运行，录制状态不影响监听本身
        /// </summary>
        /// <param name="source">录制源</param>
        /// <exception cref="InvalidOperationException">设备无法打开时抛出</exception>
        public void StartMonitoring(AudioSourceItem source)
        {
            if (source == null)
            {
                throw new ArgumentNullException("source");
            }

            if (_disposed)
            {
                throw new ObjectDisposedException("AudioRecorder");
            }

            if (State == RecorderState.Recording || State == RecorderState.Paused)
            {
                throw new InvalidOperationException("正在录制，无法切换录制源。请先停止录制。");
            }

            StopMonitoring();

            WasapiCapture capture = CreateCapture(source);
            try
            {
                capture.DataAvailable += OnDataAvailable;
                capture.RecordingStopped += OnCaptureStopped;
                _capture = capture;
                _peak = 0f;
                Interlocked.Exchange(ref _lastDataTicks, 0);

                capture.StartRecording();
            }
            catch
            {
                capture.DataAvailable -= OnDataAvailable;
                capture.RecordingStopped -= OnCaptureStopped;
                _capture = null;
                try
                {
                    capture.Dispose();
                }
                catch (Exception)
                {
                    // 启动失败路径上的释放异常不改变原始错误
                }

                throw;
            }
        }

        /// <summary>
        /// 停止监听并释放采集对象
        /// 不会影响已有的未保存录音
        /// </summary>
        public void StopMonitoring()
        {
            WasapiCapture capture = _capture;
            _capture = null;
            _peak = 0f;
            Interlocked.Exchange(ref _lastDataTicks, 0);

            if (capture == null)
            {
                return;
            }

            capture.DataAvailable -= OnDataAvailable;
            capture.RecordingStopped -= OnCaptureStopped;
            try
            {
                capture.Dispose();
            }
            catch (Exception)
            {
                // 停止监听阶段的释放失败无法再向用户反馈
            }
        }

        /// <summary>
        /// 开始录制
        /// 监听已在运行，此处只创建写入器并打开写入开关
        /// </summary>
        /// <exception cref="InvalidOperationException">未在监听或状态不允许时抛出</exception>
        public void Start()
        {
            if (_capture == null)
            {
                throw new InvalidOperationException("尚未开始监听音频设备，请先选择录制源。");
            }

            if (State != RecorderState.Ready)
            {
                throw new InvalidOperationException("当前已有录音尚未处理完毕，请先保存或不保存直接开始新录制。");
            }

            WaveFormat sourceFormat = _capture.WaveFormat;
            var targetFormat = new WaveFormat(sourceFormat.SampleRate, 16, sourceFormat.Channels);

            _tempFilePath = Path.Combine(
                Path.GetTempPath(),
                "SimpleRecordingTool_" + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + ".wav");

            // 先复位停止标志再创建写入器，避免上一段录制的收尾任务误判
            _stopRequested = false;

            try
            {
                lock (_writeLock)
                {
                    _writer = new WaveFileWriter(_tempFilePath, targetFormat);
                }
            }
            catch
            {
                _writer = null;
                DeleteTempFile();
                throw;
            }

            _bytesPerSecond = targetFormat.AverageBytesPerSecond;
            Interlocked.Exchange(ref _writtenBytes, 0);
            FormatDescription = BuildFormatDescription(targetFormat);
            State = RecorderState.Recording;
        }

        /// <summary>
        /// 暂停录制
        /// 暂停期间采集到的数据不写入文件，监听与电平照常运行
        /// </summary>
        /// <exception cref="InvalidOperationException">当前不在录制中时抛出</exception>
        public void Pause()
        {
            if (State != RecorderState.Recording)
            {
                throw new InvalidOperationException("当前不在录制中，无法暂停。");
            }

            State = RecorderState.Paused;
        }

        /// <summary>
        /// 继续录制
        /// </summary>
        /// <exception cref="InvalidOperationException">当前不在暂停状态时抛出</exception>
        public void Resume()
        {
            if (State != RecorderState.Paused)
            {
                throw new InvalidOperationException("当前不在暂停状态，无法继续。");
            }

            State = RecorderState.Recording;
        }

        /// <summary>
        /// 请求停止录制
        /// 停止录制只关闭写入器，采集线程继续运行以维持电平
        /// </summary>
        public void Stop()
        {
            if (State != RecorderState.Recording && State != RecorderState.Paused)
            {
                return;
            }

            if (_stopRequested)
            {
                return;
            }

            _stopRequested = true;
            _peak = 0f;

            Task.Run(() => FinishRecording(null));
        }

        /// <summary>
        /// 把录音保存到指定路径
        /// 保存成功后删除临时文件并回到就绪状态，保存失败时保留临时文件供用户重试
        /// </summary>
        /// <param name="targetPath">目标 WAV 文件路径</param>
        /// <exception cref="InvalidOperationException">当前没有可保存的录音时抛出</exception>
        /// <exception cref="IOException">目标目录不可写或复制失败时抛出</exception>
        public void SaveTo(string targetPath)
        {
            if (State != RecorderState.Stopped)
            {
                throw new InvalidOperationException("当前没有可保存的录音。");
            }

            if (string.IsNullOrWhiteSpace(targetPath))
            {
                throw new ArgumentException("保存路径不能为空。", "targetPath");
            }

            if (string.IsNullOrEmpty(_tempFilePath) || !File.Exists(_tempFilePath))
            {
                throw new InvalidOperationException("临时录音文件已丢失，无法保存。请重新录制。");
            }

            string fullTarget = Path.GetFullPath(targetPath);
            string directory = Path.GetDirectoryName(fullTarget);
            if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
            {
                throw new IOException("保存目录不存在：" + directory);
            }

            if (!string.Equals(fullTarget, Path.GetFullPath(_tempFilePath), StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(_tempFilePath, fullTarget, true);
            }

            FileInfo saved = new FileInfo(fullTarget);
            if (!saved.Exists || saved.Length <= 44)
            {
                throw new IOException("保存失败：目标文件为空或未写入完整。请检查磁盘空间后重试。");
            }

            DeleteTempFile();
            ResetAfterRecording();
        }

        /// <summary>
        /// 丢弃本次录音并删除临时文件
        /// </summary>
        /// <exception cref="InvalidOperationException">录音仍在进行时抛出</exception>
        public void Discard()
        {
            if (State == RecorderState.Recording || State == RecorderState.Paused)
            {
                throw new InvalidOperationException("录音仍在进行，请先停止。");
            }

            DeleteTempFile();
            ResetAfterRecording();
        }

        /// <summary>
        /// 释放录制器占用的资源
        /// 若采集仍在进行会先请求停止，临时文件一并清理
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;

            StopMonitoring();
            CloseWriter();
            DeleteTempFile();
            State = RecorderState.Ready;
            FormatDescription = null;
        }

        /// <summary>
        /// 在后台线程上创建采集对象
        /// 这样采集线程的事件不会经由界面线程的同步上下文投递，行为更可预期
        /// </summary>
        /// <param name="source">录制源</param>
        /// <returns>采集对象</returns>
        /// <exception cref="InvalidOperationException">设备无法打开时抛出</exception>
        private static WasapiCapture CreateCapture(AudioSourceItem source)
        {
            try
            {
                return Task.Factory.StartNew(() =>
                {
                    if (source.Kind == AudioSourceKind.SystemSound)
                    {
                        MMDevice renderDevice = AudioDeviceCatalog.GetDefaultRenderDevice();
                        return new ShortBufferLoopbackCapture(renderDevice);
                    }

                    MMDevice captureDevice = AudioDeviceCatalog.GetCaptureDevice(source.DeviceId);
                    return new WasapiCapture(captureDevice, false, CaptureBufferMilliseconds);
                }).GetAwaiter().GetResult();
            }
            catch (AggregateException ex)
            {
                Exception inner = ex.GetBaseException();
                if (inner is InvalidOperationException)
                {
                    throw inner;
                }

                throw new InvalidOperationException(
                    "无法打开录制源：" + inner.Message + "。请确认所选设备已启用且未被其他程序独占。", inner);
            }
        }

        /// <summary>
        /// 处理采集到的数据块
        /// 录制中写入文件，其余状态只更新电平
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">采集数据</param>
        private void OnDataAvailable(object sender, WaveInEventArgs e)
        {
            if (e.BytesRecorded <= 0)
            {
                return;
            }

            WasapiCapture capture = _capture;
            if (capture == null)
            {
                return;
            }

            float peak;
            byte[] pcm = Pcm16Converter.Convert(e.Buffer, e.BytesRecorded, capture.WaveFormat, out peak);
            if (pcm.Length == 0)
            {
                return;
            }

            _peak = peak;
            Interlocked.Exchange(ref _lastDataTicks, DateTime.UtcNow.Ticks);

            if (State != RecorderState.Recording || _stopRequested)
            {
                return;
            }

            long total = Interlocked.Add(ref _writtenBytes, pcm.Length);
            if (total > MaxRecordedBytes)
            {
                _stopRequested = true;
                Task.Run(() => FinishRecording(new InvalidOperationException(
                    "录音已达到单个 WAV 文件的容量上限，录制已自动停止。请及时保存并开始新的录音。")));
                return;
            }

            lock (_writeLock)
            {
                if (_writer != null)
                {
                    _writer.Write(pcm, 0, pcm.Length);
                }
            }
        }

        /// <summary>
        /// 处理采集结束
        /// 录制进行中则收尾写入器并切换到已停止状态，否则按采集异常上报
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">结束参数，可能携带采集过程中的异常</param>
        private void OnCaptureStopped(object sender, StoppedEventArgs e)
        {
            bool wasRecording = State == RecorderState.Recording
                || State == RecorderState.Paused
                || _stopRequested;

            if (!wasRecording)
            {
                WasapiCapture failed = _capture;
                _capture = null;
                if (failed != null)
                {
                    failed.DataAvailable -= OnDataAvailable;
                    failed.RecordingStopped -= OnCaptureStopped;
                    try
                    {
                        failed.Dispose();
                    }
                    catch (Exception)
                    {
                        // 异常路径上的释放失败不影响上报原始错误
                    }
                }

                _peak = 0f;
                Interlocked.Exchange(ref _lastDataTicks, 0);

                EventHandler<RecorderStoppedEventArgs> failedHandler = CaptureFailed;
                if (failedHandler != null)
                {
                    failedHandler(this, new RecorderStoppedEventArgs(
                        e.Exception ?? new InvalidOperationException("音频采集已中断。")));
                }

                return;
            }

            // 录制中采集线程意外退出，录制随之结束
            Task.Run(() => FinishRecording(e.Exception));
        }

        /// <summary>
        /// 完成录制收尾
        /// 关闭写入器回写文件头，切换到已停止状态并通知界面
        /// 不停止采集线程，监听与电平继续工作
        /// </summary>
        /// <param name="error">录制过程中出现的异常，正常停止时为空</param>
        private void FinishRecording(Exception error)
        {
            try
            {
                CloseWriter();
            }
            catch (Exception ex)
            {
                if (error == null)
                {
                    error = ex;
                }
            }

            _peak = 0f;
            _stopRequested = false;
            State = RecorderState.Stopped;

            EventHandler<RecorderStoppedEventArgs> handler = Stopped;
            if (handler != null)
            {
                handler(this, new RecorderStoppedEventArgs(error));
            }
        }

        /// <summary>
        /// 关闭 WAV 写入器
        /// 关闭动作会回写文件头中的数据长度，必须在停止录制时执行
        /// </summary>
        private void CloseWriter()
        {
            lock (_writeLock)
            {
                WaveFileWriter writer = _writer;
                _writer = null;
                if (writer != null)
                {
                    writer.Dispose();
                }
            }
        }

        /// <summary>
        /// 录音处理完毕后复位状态
        /// </summary>
        private void ResetAfterRecording()
        {
            State = RecorderState.Ready;
            FormatDescription = null;
            Interlocked.Exchange(ref _writtenBytes, 0);
            _bytesPerSecond = 0;
        }

        /// <summary>
        /// 删除临时录音文件
        /// 删除失败时保留文件并交给调用方提示，避免静默遗留磁盘垃圾
        /// </summary>
        private void DeleteTempFile()
        {
            string path = _tempFilePath;
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                _tempFilePath = null;
            }
            catch (IOException)
            {
                // 文件仍被占用时保留路径，下次操作或关闭时会再次尝试
            }
            catch (UnauthorizedAccessException)
            {
                // 无权限删除时保留路径，由界面提示用户手动处理
            }
        }

        /// <summary>
        /// 生成格式描述文字
        /// </summary>
        /// <param name="format">目标波形格式</param>
        /// <returns>形如 48000 Hz / 16 bit / 立体声 的描述</returns>
        private static string BuildFormatDescription(WaveFormat format)
        {
            string channelText;
            if (format.Channels == 1)
            {
                channelText = "单声道";
            }
            else if (format.Channels == 2)
            {
                channelText = "立体声";
            }
            else
            {
                channelText = format.Channels + " 声道";
            }

            return format.SampleRate + " Hz / " + format.BitsPerSample + " bit / " + channelText;
        }

        /// <summary>
        /// 短缓冲的 Loopback 采集
        /// NAudio 自带的 WasapiLoopbackCapture 只有 100ms 缓冲的构造器
        /// 这里继承 WasapiCapture 并补上 Loopback 标志，以便把缓冲降到 25ms
        /// </summary>
        private sealed class ShortBufferLoopbackCapture : WasapiCapture
        {
            /// <summary>
            /// 初始化短缓冲 Loopback 采集
            /// </summary>
            /// <param name="renderDevice">系统输出设备</param>
            public ShortBufferLoopbackCapture(MMDevice renderDevice)
                : base(renderDevice, false, CaptureBufferMilliseconds)
            {
            }

            /// <summary>
            /// 指定 Loopback 采集标志
            /// 采集的是系统送入输出设备的混音信号
            /// </summary>
            /// <returns>音频客户端流标志</returns>
            protected override AudioClientStreamFlags GetAudioClientStreamFlags()
            {
                return AudioClientStreamFlags.Loopback | base.GetAudioClientStreamFlags();
            }
        }
    }
}
