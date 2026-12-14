using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using SimpleRecordingTool.Audio;

namespace SimpleRecordingTool
{
    /// <summary>
    /// 主窗体
    /// 负责界面交互、按钮状态呈现与保存流程，不直接操作音频采集对象
    /// </summary>
    public partial class frmMain : AntdUI.BorderlessForm
    {
        /// <summary>
        /// 主按钮在就绪与已暂停状态下使用的图标
        /// </summary>
        private const string IconPlay = "PlayCircleOutlined";

        /// <summary>
        /// 主按钮在录制中状态下使用的图标
        /// </summary>
        private const string IconPause = "PauseOutlined";

        /// <summary>
        /// 主题色板
        /// Designer 里的颜色全部由它统一赋值，深浅色切换只需换一套实例
        /// </summary>
        private sealed class ThemePalette
        {
            public Color FormBack;
            public Color Border;
            public Color HeaderFore;
            public Color Divider;
            public Color PanelBack;
            public Color PanelBorder;
            public Color TextPrimary;
            public Color TextSecondary;
            public Color TextTertiary;
            public Color ProgressBack;
            public Color ProgressFill;
            public Color Primary;
            public Color PrimaryHover;
            public Color PrimaryActive;
            public Color SecondaryBack;
            public Color SecondaryHover;
            public Color SecondaryActive;
            public Color SecondaryFore;
            /// <summary>
            /// 停止按钮悬停态：AntdUI 的 Default+BorderWidth 分支把文字色强制设为 BackHover，
            /// 因此这里必须是深色，否则文字会随浅灰底色一起变淡至不可见
            /// </summary>
            public Color StopHover;
            public Color StopActive;
            public Color PinToggleBack;
            public Color PinToggleFore;
        }

        /// <summary>
        /// 浅色色板
        /// </summary>
        private static readonly ThemePalette LightPalette = new ThemePalette
        {
            FormBack = Color.White,
            Border = Color.FromArgb(229, 231, 235),
            HeaderFore = Color.FromArgb(29, 33, 41),
            Divider = Color.FromArgb(238, 240, 243),
            PanelBack = Color.FromArgb(247, 248, 250),
            PanelBorder = Color.FromArgb(229, 231, 235),
            TextPrimary = Color.FromArgb(29, 33, 41),
            TextSecondary = Color.FromArgb(78, 89, 105),
            TextTertiary = Color.FromArgb(134, 144, 156),
            ProgressBack = Color.FromArgb(233, 235, 239),
            ProgressFill = Color.FromArgb(43, 102, 195),
            Primary = Color.FromArgb(43, 102, 195),
            PrimaryHover = Color.FromArgb(61, 124, 214),
            PrimaryActive = Color.FromArgb(36, 88, 172),
            SecondaryBack = Color.White,
            SecondaryHover = Color.FromArgb(242, 243, 245),
            SecondaryActive = Color.FromArgb(229, 231, 235),
            SecondaryFore = Color.FromArgb(29, 33, 41),
            StopHover = Color.FromArgb(78, 89, 105),
            StopActive = Color.FromArgb(43, 102, 195),
            PinToggleBack = Color.FromArgb(234, 241, 251),
            PinToggleFore = Color.FromArgb(43, 102, 195)
        };

        /// <summary>
        /// 深色色板
        /// 品牌色在深色背景上整体提亮一档，保证对比度
        /// </summary>
        private static readonly ThemePalette DarkPalette = new ThemePalette
        {
            FormBack = Color.FromArgb(31, 31, 31),
            Border = Color.FromArgb(48, 48, 48),
            HeaderFore = Color.FromArgb(232, 232, 232),
            Divider = Color.FromArgb(48, 48, 48),
            PanelBack = Color.FromArgb(38, 38, 38),
            PanelBorder = Color.FromArgb(48, 48, 48),
            TextPrimary = Color.FromArgb(232, 232, 232),
            TextSecondary = Color.FromArgb(166, 166, 166),
            TextTertiary = Color.FromArgb(140, 140, 140),
            ProgressBack = Color.FromArgb(48, 48, 48),
            ProgressFill = Color.FromArgb(74, 134, 224),
            Primary = Color.FromArgb(61, 124, 214),
            PrimaryHover = Color.FromArgb(91, 147, 232),
            PrimaryActive = Color.FromArgb(43, 102, 195),
            SecondaryBack = Color.FromArgb(38, 38, 38),
            SecondaryHover = Color.FromArgb(48, 48, 48),
            SecondaryActive = Color.FromArgb(58, 58, 58),
            SecondaryFore = Color.FromArgb(232, 232, 232),
            StopHover = Color.FromArgb(201, 205, 212),
            StopActive = Color.FromArgb(91, 147, 232),
            PinToggleBack = Color.FromArgb(30, 42, 61),
            PinToggleFore = Color.FromArgb(91, 147, 232)
        };

        /// <summary>
        /// 当前生效的色板
        /// Modal 按钮样式是静态方法，通过它取色
        /// </summary>
        private static ThemePalette _palette = LightPalette;

        /// <summary>
        /// 音频录制器
        /// </summary>
        private readonly AudioRecorder _recorder = new AudioRecorder();

        /// <summary>
        /// 当前下拉框中各项对应的录制源
        /// 与 cmbSource 的下标一一对应，避免依赖下拉控件的取值语义
        /// </summary>
        private IList<AudioSourceItem> _sources = new List<AudioSourceItem>();

        /// <summary>
        /// 是否已请求退出窗体
        /// 停止录制后据此决定是否继续退出
        /// </summary>
        private bool _closeRequested;

        /// <summary>
        /// 停止录制后是否直接丢弃录音
        /// 用于关闭窗体时用户选择「不保存直接退出」
        /// </summary>
        private bool _discardOnStop;

        /// <summary>
        /// 窗体是否已完成关闭流程
        /// 用于阻止关闭后残留的回调继续更新控件
        /// </summary>
        private bool _formClosed;

        /// <summary>
        /// 当前显示的峰值百分比，用于平滑电平显示
        /// </summary>
        private int _displayedLevel;

        /// <summary>
        /// 上一次写入格式标签的文本
        /// 仅在内容变化时才赋值，避免定时器每帧触发重绘
        /// </summary>
        private string _lastFormat;

        /// <summary>
        /// 上一次写入电平百分比标签的数值
        /// 仅在内容变化时才赋值，避免定时器每帧触发重绘
        /// </summary>
        private int _lastLevel = -1;

        /// <summary>
        /// 是否正在重载录制源列表
        /// 用于抑制重载过程中由 SelectedIndexChanged 引发的重复监听切换
        /// </summary>
        private bool _reloadingSources;

        /// <summary>
        /// 初始化主窗体
        /// 构造期间不访问音频设备，设备枚举推迟到 Load 事件
        /// </summary>
        public frmMain()
        {
            InitializeComponent();

            // 标题栏图标复用窗体图标，设计器无法直接把 Icon 资源赋给 Image 类型属性
            if (Icon != null)
            {
                hdrBar.Icon = Icon.ToBitmap();
            }

            ApplyTheme();

            // PageHeader 的最小化 / 关闭是自绘的，从不调用 SetCursor，鼠标移上去始终是默认箭头
            // 这里按与它内部 SizeChange 相同的几何重算命中区域，补上手型光标
            hdrBar.MouseMove += hdrBar_MouseMove;
            hdrBar.MouseLeave += hdrBar_MouseLeave;

            _recorder.Stopped += OnRecorderStopped;
            _recorder.CaptureFailed += OnCaptureFailed;
            ApplyState(RecorderState.Ready);
            tmrUpdate.Start();
        }

        /// <summary>
        /// 按 AntdUI.Config.Mode 应用深浅色色板
        /// Designer 里保留的浅色值只是设计时预览，运行时一律由此覆盖
        /// </summary>
        private void ApplyTheme()
        {
            _palette = AntdUI.Config.Mode == AntdUI.TMode.Dark ? DarkPalette : LightPalette;
            ThemePalette p = _palette;

            BackColor = p.FormBack;
            BorderColor = p.Border;

            hdrBar.ForeColor = p.HeaderFore;
            hdrBar.DividerColor = p.Divider;

            btnPin.DefaultBack = p.FormBack;
            btnPin.BackHover = p.SecondaryHover;
            btnPin.BackActive = p.SecondaryActive;
            btnPin.ForeColor = p.TextSecondary;
            btnPin.ForeHover = p.TextPrimary;
            btnPin.ToggleBack = p.PinToggleBack;
            btnPin.ToggleBackHover = p.SecondaryHover;
            btnPin.ToggleBackActive = p.SecondaryActive;
            btnPin.ToggleFore = p.PinToggleFore;

            // 主题切换按钮：toggle 态用中性色，与置顶按钮的蓝色激活态区分
            btn_mode.DefaultBack = p.FormBack;
            btn_mode.BackHover = p.SecondaryHover;
            btn_mode.BackActive = p.SecondaryActive;
            btn_mode.ForeColor = p.TextSecondary;
            btn_mode.ForeHover = p.TextPrimary;
            btn_mode.ToggleBack = p.SecondaryHover;
            btn_mode.ToggleBackHover = p.SecondaryHover;
            btn_mode.ToggleBackActive = p.SecondaryActive;
            btn_mode.ToggleFore = p.TextPrimary;
            // 与全局模式同步；值未变化时 Toggle setter 直接返回，不会触发 ToggleChanged 造成递归
            btn_mode.Toggle = AntdUI.Config.IsDark;

            lblSourceCaption.ForeColor = p.TextSecondary;
            cmbSource.BorderColor = p.Border;
            cmbSource.BorderHover = p.Primary;
            cmbSource.BorderActive = p.Primary;

            btnRefresh.BackColor = p.Primary;
            btnRefresh.BackHover = p.PrimaryHover;
            btnRefresh.BackActive = p.PrimaryActive;
            btnRefresh.ForeColor = Color.White;

            pnlStatus.Back = p.PanelBack;
            pnlStatus.BorderColor = p.PanelBorder;

            lblElapsedCaption.BackColor = p.PanelBack;
            lblElapsedCaption.ForeColor = p.TextTertiary;
            lblElapsed.BackColor = p.PanelBack;
            lblElapsed.ForeColor = p.TextPrimary;
            lblFormat.BackColor = p.PanelBack;
            lblFormat.ForeColor = p.TextTertiary;
            lblLevelCaption.BackColor = p.PanelBack;
            lblLevelCaption.ForeColor = p.TextTertiary;
            lblLevel.BackColor = p.PanelBack;
            lblLevel.ForeColor = p.TextSecondary;

            prgLevel.Back = p.ProgressBack;
            prgLevel.BackColor = p.PanelBack;
            prgLevel.Fill = p.ProgressFill;
            prgLevel.ForeColor = p.TextSecondary;

            btnStart.BackColor = p.Primary;
            btnStart.BackHover = p.PrimaryHover;
            btnStart.BackActive = p.PrimaryActive;
            btnStart.ForeColor = Color.White;

            btnStop.BackColor = p.SecondaryBack;
            btnStop.DefaultBack = p.SecondaryBack;
            btnStop.BackHover = p.StopHover;
            btnStop.BackActive = p.StopActive;
            btnStop.DefaultBorderColor = p.Border;
            btnStop.ForeColor = p.SecondaryFore;

            btnSave.BackColor = p.Primary;
            btnSave.BackHover = p.PrimaryHover;
            btnSave.BackActive = p.PrimaryActive;
            btnSave.ForeColor = Color.White;
        }

        /// <summary>
        /// 标题栏自绘按钮的手型光标
        /// PageHeader 的最小化 / 关闭由它自己绘制，从不调用 SetCursor，
        /// 几何与它内部的 SizeChange 保持一致：从右往左依次是关闭、全屏、最大化、最小化
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数</param>
        private void hdrBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (!hdrBar.ShowButton)
            {
                hdrBar.SetCursor(false);
                return;
            }

            int closeSize = hdrBar.CloseSize
                ?? (hdrBar.FullBox || hdrBar.MaximizeBox || hdrBar.MinimizeBox ? 48 : 40);
            int btnSize = (int)Math.Round(closeSize * hdrBar.Dpi);
            if (btnSize <= 0)
            {
                hdrBar.SetCursor(false);
                return;
            }

            int left = hdrBar.ClientRectangle.Right - hdrBar.Padding.Right - btnSize;
            bool over = e.X >= left;

            if (!over && hdrBar.FullBox)
            {
                left -= btnSize;
                over = e.X >= left;
            }

            if (!over && hdrBar.MaximizeBox)
            {
                left -= btnSize;
                over = e.X >= left;
            }

            if (!over && hdrBar.MinimizeBox)
            {
                left -= btnSize;
                over = e.X >= left;
            }

            hdrBar.SetCursor(over);
        }

        /// <summary>
        /// 鼠标移出标题栏时恢复默认光标
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数</param>
        private void hdrBar_MouseLeave(object sender, EventArgs e)
        {
            hdrBar.SetCursor(false);
        }

        /// <summary>
        /// 窗体加载完成后枚举录制源并开始监听
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数</param>
        private async void frmMain_Load(object sender, EventArgs e)
        {
            await LoadAudioSourcesAsync();
        }

        /// <summary>
        /// 异步枚举并填充录制源列表，随后开始监听当前选中项
        /// 设备枚举可能耗时，放在后台线程执行后回到界面线程填充
        /// </summary>
        /// <returns>异步任务</returns>
        private async Task LoadAudioSourcesAsync()
        {
            _reloadingSources = true;
            btnRefresh.Enabled = false;
            cmbSource.Enabled = false;

            IList<AudioSourceItem> items;
            try
            {
                items = await Task.Run(() => AudioDeviceCatalog.Load());
            }
            catch (Exception ex)
            {
                _reloadingSources = false;
                btnRefresh.Enabled = true;
                ShowMessage(AntdUI.TType.Warn,
                    "检测音频设备失败：" + ex.Message + Environment.NewLine +
                    "请确认声卡已安装并启用后点击“刷新设备”重试。");
                return;
            }

            if (_formClosed)
            {
                _reloadingSources = false;
                return;
            }

            AudioSourceItem previous = GetSelectedSource();

            // AntdUI 的 Select 没有 DisplayMember，用 SelectItem 承载显示文本，
            // 真实录制源按选中下标从 _sources 取，避免依赖控件的取值语义。
            // Items 的类型是 BaseCollection，没有 object[] 的隐式转换，必须走 Clear + AddRange
            _sources = items;
            object[] entries = new object[items.Count];
            for (int i = 0; i < items.Count; i++)
            {
                entries[i] = new AntdUI.SelectItem(items[i].DisplayName, items[i]);
            }

            cmbSource.Items.Clear();
            cmbSource.Items.AddRange(entries);

            int selectedIndex = 0;
            if (previous != null)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (IsSameSource(items[i], previous))
                    {
                        selectedIndex = i;
                        break;
                    }
                }
            }

            if (items.Count > 0)
            {
                // 先归零再赋值，避免 SelectedIndex 命中「值未变化直接返回」的短路分支
                cmbSource.SelectedIndex = -1;
                cmbSource.SelectedIndex = selectedIndex;
            }

            _reloadingSources = false;
            btnRefresh.Enabled = true;
            cmbSource.Enabled = true;

            await StartMonitoringSelectedSourceAsync();
        }

        /// <summary>
        /// 刷新录制源列表
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数</param>
        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            if (_recorder.State == RecorderState.Recording || _recorder.State == RecorderState.Paused)
            {
                return;
            }

            await LoadAudioSourcesAsync();
        }

        /// <summary>
        /// 切换录制源时重新开始监听
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数，包含新的选中序号</param>
        private async void cmbSource_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            if (_reloadingSources || _formClosed)
            {
                return;
            }

            if (_recorder.State == RecorderState.Recording || _recorder.State == RecorderState.Paused)
            {
                return;
            }

            await StartMonitoringSelectedSourceAsync();
        }

        /// <summary>
        /// 开始监听当前选中的录制源
        /// 监听失败时提示用户，界面保持就绪状态
        /// </summary>
        /// <returns>异步任务</returns>
        private async Task StartMonitoringSelectedSourceAsync()
        {
            AudioSourceItem source = GetSelectedSource();
            if (source == null)
            {
                return;
            }

            try
            {
                await Task.Run(() => _recorder.StartMonitoring(source));
            }
            catch (Exception ex)
            {
                if (_formClosed)
                {
                    return;
                }

                ShowMessage(AntdUI.TType.Error, "无法监听录制源：" + ex.Message);
                ApplyState(RecorderState.Ready);
            }
        }

        /// <summary>
        /// 主按钮的三态处理：开始录制 / 暂停 / 继续
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数</param>
        private void btnStart_Click(object sender, EventArgs e)
        {
            RecorderState state = _recorder.State;

            if (state == RecorderState.Recording)
            {
                PauseRecording();
                return;
            }

            if (state == RecorderState.Paused)
            {
                ResumeRecording();
                return;
            }

            StartRecording();
        }

        /// <summary>
        /// 停止录制
        /// 停止是异步的，采集线程收尾后由 OnRecorderStopped 弹出保存对话框
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数</param>
        private void btnStop_Click(object sender, EventArgs e)
        {
            RequestStop();
        }

        /// <summary>
        /// 保存当前录音
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数</param>
        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveRecording();
        }

        /// <summary>
        /// 定时刷新时长与电平显示
        /// 电平与录制状态无关，窗体存续期间持续刷新
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数</param>
        private void tmrUpdate_Tick(object sender, EventArgs e)
        {
            if (_formClosed)
            {
                tmrUpdate.Stop();
                return;
            }

            lblElapsed.Text = FormatElapsed(_recorder.Elapsed);

            // 格式文本只在变化时写入，避免 35ms 定时器每帧触发标签重绘
            string format = _recorder.FormatDescription ?? string.Empty;
            if (!string.Equals(format, _lastFormat, StringComparison.Ordinal))
            {
                _lastFormat = format;
                lblFormat.Text = format;
            }

            int current = (int)Math.Round(_recorder.CurrentPeak * 100f);
            if (current < 0)
            {
                current = 0;
            }
            else if (current > 100)
            {
                current = 100;
            }

            // 上升立即跟随，下降平滑回落，避免电平条跳动过快看不清
            _displayedLevel = current > _displayedLevel
                ? current
                : Math.Max(current, _displayedLevel - 12);

            // AntdUI 的 Progress.Value 是 0F-1F 的比例，不是 0-100 的整数
            prgLevel.Value = _displayedLevel / 100f;

            // 百分比交给固定宽度的 lblLevel 承载。
            // Progress 自绘文本时会按「控件宽 - 文本宽」重算进度条宽度，
            // 而文本宽随位数变化（7% 与 15% 字符数不同），导致进度条忽宽忽窄。
            if (_displayedLevel != _lastLevel)
            {
                _lastLevel = _displayedLevel;
                lblLevel.Text = _displayedLevel.ToString(CultureInfo.InvariantCulture) + "%";
            }
        }

        /// <summary>
        /// 处理录制结束事件
        /// 事件在采集线程触发，需切换回界面线程后再更新控件与弹出保存对话框
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数</param>
        private void OnRecorderStopped(object sender, RecorderStoppedEventArgs e)
        {
            if (_formClosed || !IsHandleCreated)
            {
                return;
            }

            try
            {
                BeginInvoke(new Action(() => HandleRecorderStopped(e)));
            }
            catch (ObjectDisposedException)
            {
                // 窗体已销毁，回调直接丢弃
            }
            catch (InvalidOperationException)
            {
                // 窗体句柄已释放，回调直接丢弃
            }
        }

        /// <summary>
        /// 处理采集异常事件
        /// 设备拔出等异常导致监听中断，尝试重新监听当前录制源
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数</param>
        private void OnCaptureFailed(object sender, RecorderStoppedEventArgs e)
        {
            if (_formClosed || !IsHandleCreated)
            {
                return;
            }

            try
            {
                BeginInvoke(new Action(() => HandleCaptureFailed(e)));
            }
            catch (ObjectDisposedException)
            {
                // 窗体已销毁，回调直接丢弃
            }
            catch (InvalidOperationException)
            {
                // 窗体句柄已释放，回调直接丢弃
            }
        }

        /// <summary>
        /// 在界面线程上处理录制结束
        /// </summary>
        /// <param name="e">事件参数</param>
        private void HandleRecorderStopped(RecorderStoppedEventArgs e)
        {
            if (_formClosed)
            {
                return;
            }

            lblElapsed.Text = FormatElapsed(_recorder.Elapsed);

            if (!e.IsNormal)
            {
                ShowMessage(AntdUI.TType.Warn,
                    "录制过程中断：" + e.Error.Message + Environment.NewLine +
                    "已录制的部分仍可保存。");
            }

            ApplyState(RecorderState.Stopped);

            if (_discardOnStop)
            {
                _discardOnStop = false;
                DiscardRecording();
                Close();
                return;
            }

            bool saved = SaveRecording();

            if (_closeRequested)
            {
                if (saved || _recorder.State == RecorderState.Ready)
                {
                    Close();
                }
                else
                {
                    _closeRequested = false;
                }
            }
        }

        /// <summary>
        /// 在界面线程上处理采集异常
        /// 先尝试重新监听一次，仍失败则提示并刷新设备列表
        /// </summary>
        /// <param name="e">事件参数</param>
        private async void HandleCaptureFailed(RecorderStoppedEventArgs e)
        {
            if (_formClosed)
            {
                return;
            }

            AudioSourceItem source = GetSelectedSource();
            bool recovered = false;

            if (source != null)
            {
                try
                {
                    await Task.Run(() => _recorder.StartMonitoring(source));
                    recovered = true;
                }
                catch (Exception)
                {
                    recovered = false;
                }
            }

            if (_formClosed)
            {
                return;
            }

            if (recovered)
            {
                return;
            }

            ShowMessage(AntdUI.TType.Warn,
                "音频采集已中断：" + e.Error.Message + Environment.NewLine +
                "请检查设备连接后点击“刷新设备”重新检测。");

            ApplyState(_recorder.State);
            await LoadAudioSourcesAsync();
        }

        /// <summary>
        /// 开始一段新录制
        /// 存在未保存录音时先按需确认，确认后丢弃前一段
        /// </summary>
        private void StartRecording()
        {
            if (_recorder.State == RecorderState.Stopped)
            {
                if (!ConfirmDiscardIfNeeded())
                {
                    return;
                }

                if (!DiscardRecording())
                {
                    return;
                }
            }

            if (_recorder.State != RecorderState.Ready)
            {
                return;
            }

            try
            {
                _recorder.Start();
            }
            catch (Exception ex)
            {
                ShowMessage(AntdUI.TType.Error, "无法开始录制：" + ex.Message);
                ApplyState(RecorderState.Ready);
                return;
            }

            ApplyState(RecorderState.Recording);
        }

        /// <summary>
        /// 暂停录制
        /// </summary>
        private void PauseRecording()
        {
            try
            {
                _recorder.Pause();
                ApplyState(RecorderState.Paused);
            }
            catch (Exception ex)
            {
                ShowMessage(AntdUI.TType.Error, "无法暂停：" + ex.Message);
            }
        }

        /// <summary>
        /// 继续录制
        /// </summary>
        private void ResumeRecording()
        {
            try
            {
                _recorder.Resume();
                ApplyState(RecorderState.Recording);
            }
            catch (Exception ex)
            {
                ShowMessage(AntdUI.TType.Error, "无法继续：" + ex.Message);
            }
        }

        /// <summary>
        /// 丢弃前一段录音前是否需要用户确认
        /// 只有较长的录音才提示，短录音直接丢弃
        /// </summary>
        /// <returns>允许丢弃返回 true，用户取消返回 false</returns>
        private bool ConfirmDiscardIfNeeded()
        {
            if (!_recorder.RequiresDiscardConfirmation())
            {
                return true;
            }

            return ConfirmClose("丢弃上一段录音", "上一段录音尚未保存（已录 " + FormatElapsed(_recorder.Elapsed) + "），开始新录制将丢弃它。");
        }

        /// <summary>
        /// 请求停止录制并更新界面状态
        /// 停止是异步的，采集线程尚未收尾，因此此时不开放保存
        /// </summary>
        private void RequestStop()
        {
            if (_recorder.State != RecorderState.Recording && _recorder.State != RecorderState.Paused)
            {
                return;
            }

            _recorder.Stop();

            btnStart.Enabled = false;
            btnStop.Enabled = false;
            btnSave.Enabled = false;
            cmbSource.Enabled = false;
            btnRefresh.Enabled = false;
        }

        /// <summary>
        /// 弹出保存对话框并保存录音
        /// 用户取消时保留录音，等待用户再次保存或开始新录制
        /// </summary>
        /// <returns>是否保存成功</returns>
        private bool SaveRecording()
        {
            if (_recorder.State != RecorderState.Stopped)
            {
                return false;
            }

            dlgSave.FileName = "录音_" + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
            dlgSave.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);

            DialogResult result = dlgSave.ShowDialog(this);
            if (result != DialogResult.OK)
            {
                ApplyState(RecorderState.Stopped);
                return false;
            }

            try
            {
                _recorder.SaveTo(dlgSave.FileName);
            }
            catch (Exception ex)
            {
                ShowMessage(AntdUI.TType.Error,
                    "保存失败：" + ex.Message + Environment.NewLine +
                    "本次录音仍然保留，可以重新选择保存位置。");
                ApplyState(RecorderState.Stopped);
                return false;
            }

            ReportLeftoverTempFile();
            ResetDisplay();
            ApplyState(RecorderState.Ready);
            return true;
        }

        /// <summary>
        /// 丢弃本次录音并复位界面
        /// </summary>
        /// <returns>是否丢弃成功</returns>
        private bool DiscardRecording()
        {
            try
            {
                _recorder.Discard();
            }
            catch (Exception ex)
            {
                ShowMessage(AntdUI.TType.Error, "无法丢弃录音：" + ex.Message);
                return false;
            }

            ReportLeftoverTempFile();
            ResetDisplay();
            ApplyState(RecorderState.Ready);
            return true;
        }

        /// <summary>
        /// 录音处理完毕后复位时长与格式显示
        /// </summary>
        private void ResetDisplay()
        {
            lblElapsed.Text = "00:00:00";
        }

        /// <summary>
        /// 若临时文件未能删除则提示用户手动处理
        /// </summary>
        private void ReportLeftoverTempFile()
        {
            string leftover = _recorder.LeftoverTempFilePath;
            if (string.IsNullOrEmpty(leftover))
            {
                return;
            }

            ShowMessage(AntdUI.TType.Info,
                "录音已处理完毕，但临时文件未能删除：" + Environment.NewLine + leftover +
                Environment.NewLine + "该文件不影响已保存的录音，可手动删除。");
        }

        /// <summary>
        /// 拦截窗体关闭
        /// 录制进行中或存在未保存录音时先询问用户，不静默丢弃数据
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数</param>
        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_formClosed)
            {
                return;
            }

            RecorderState state = _recorder.State;

            if (state == RecorderState.Recording || state == RecorderState.Paused)
            {
                if (!ConfirmClose("正在录制","正在录制，关闭窗口将中断录音。"))
                {
                    e.Cancel = true;
                    return;
                }

                // 确认直接关闭：停止录制后丢弃录音再退出，不弹保存对话框
                e.Cancel = true;
                _closeRequested = true;
                _discardOnStop = true;
                RequestStop();
                return;
            }

            if (state == RecorderState.Stopped)
            {
                if (!ConfirmClose("录音未保存", "本次录音尚未保存（已录 " + FormatElapsed(_recorder.Elapsed) + "）。" ))
                {
                    e.Cancel = true;
                    return;
                }

                // 确认直接退出：丢弃录音，丢弃失败时取消关闭让用户重试
                if (!DiscardRecording())
                {
                    e.Cancel = true;
                }
            }
        }

        /// <summary>
        /// 弹出 AntdUI 关闭确认对话框
        /// </summary>
        /// <param name="title">对话框标题</param>
        /// <param name="content">正文内容</param>
        /// <returns>true 表示用户确认直接关闭，false 表示取消并返回界面</returns>
        private bool ConfirmClose(string title, string content)
        {
            content = Environment.NewLine + content + Environment.NewLine;
            AntdUI.Modal.Config config = new AntdUI.Modal.Config(this, title, content + Environment.NewLine)
            {
                Icon = AntdUI.TType.Warn,
                OkText = "确认",
                CancelText = "取消",
                // 点遮罩不应关闭，避免误触丢掉录音
                MaskClosable = false,
                // 回车不触发确认，默认焦点让给「取消」
                DefaultAcceptButton = false,
                OnButtonStyle = ApplyModalButtonStyle
            };

            return AntdUI.Modal.open(config) == DialogResult.OK;
        }

        /// <summary>
        /// 弹出 AntdUI 全局提示
        /// 替代原先的 MessageBox 单按钮提示，不阻塞界面、自动消失
        /// </summary>
        /// <param name="icon">提示类型，决定图标与语义色</param>
        /// <param name="text">提示正文</param>
        private void ShowMessage(AntdUI.TType icon, string text)
        {
            AntdUI.Message.Config config = new AntdUI.Message.Config(this, text, icon)
            {
                // 限制宽度让长文本自动换行，避免横向撑满整个窗口
                MaxWidth = 360
            };

            AntdUI.Message.open(config);
        }

        /// <summary>
        /// Modal 按钮样式
        /// 显式套用项目主题色，并把默认焦点让给「取消」，避免回车误触直接关闭
        /// </summary>
        /// <param name="name">按钮名，AntdUI 固定传 "OK" 或 "Cancel"</param>
        /// <param name="button">按钮控件</param>
        private static void ApplyModalButtonStyle(string name, AntdUI.Button button)
        {
            if (name == "OK")
            {
                button.BackColor = _palette.Primary;
                button.BackHover = _palette.PrimaryHover;
                button.BackActive = _palette.PrimaryActive;
                button.ForeColor = Color.White;
                button.ForeHover = Color.White;
                button.ForeActive = Color.White;
                button.TabIndex = 1;
            }
            else if (name == "Cancel")
            {
                button.TabIndex = 0;
            }
        }

        /// <summary>
        /// 窗体关闭后释放录制器
        /// 关闭流程已在 FormClosing 中处理完毕，此处只做资源释放与回调屏蔽
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数</param>
        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            _formClosed = true;
            tmrUpdate.Stop();
            _recorder.Stopped -= OnRecorderStopped;
            _recorder.CaptureFailed -= OnCaptureFailed;
            _recorder.Dispose();
        }

        /// <summary>
        /// 按录制状态更新控件可用性与按钮文字
        /// </summary>
        /// <param name="state">录制状态</param>
        private void ApplyState(RecorderState state)
        {
            bool ready = state == RecorderState.Ready;
            bool recording = state == RecorderState.Recording;
            bool paused = state == RecorderState.Paused;
            bool stopped = state == RecorderState.Stopped;

            btnStart.Enabled = ready || recording || paused || stopped;
            btnStop.Enabled = recording || paused;
            btnSave.Enabled = stopped;
            cmbSource.Enabled = ready || stopped;
            btnRefresh.Enabled = ready || stopped;

            if (recording)
            {
                btnStart.Text = "暂停";
                btnStart.IconSvg = IconPause;
            }
            else if (paused)
            {
                btnStart.Text = "继续";
                btnStart.IconSvg = IconPlay;
            }
            else
            {
                btnStart.Text = "开始录制";
                btnStart.IconSvg = IconPlay;
            }
        }

        /// <summary>
        /// 取当前选中的录制源
        /// </summary>
        /// <returns>选中项对应的录制源，未选中或下标越界时返回 null</returns>
        private AudioSourceItem GetSelectedSource()
        {
            int index = cmbSource.SelectedIndex;
            if (index < 0 || index >= _sources.Count)
            {
                return null;
            }

            return _sources[index];
        }

        /// <summary>
        /// 置顶按钮状态变化时切换窗体置顶
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数，包含切换后的选中状态</param>
        private void btnPin_ToggleChanged(object sender, AntdUI.BoolEventArgs e)
        {
            TopMost = e.Value;
        }

        /// <summary>
        /// 判断两个录制源是否指向同一设备
        /// </summary>
        /// <param name="left">录制源</param>
        /// <param name="right">录制源</param>
        /// <returns>指向同一设备返回 true，否则返回 false</returns>
        private static bool IsSameSource(AudioSourceItem left, AudioSourceItem right)
        {
            if (left.Kind != right.Kind)
            {
                return false;
            }

            if (left.Kind == AudioSourceKind.SystemSound)
            {
                return true;
            }

            return string.Equals(left.DeviceId, right.DeviceId, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 把时长格式化为 时:分:秒
        /// </summary>
        /// <param name="elapsed">已录时长</param>
        /// <returns>格式化后的文本</returns>
        private static string FormatElapsed(TimeSpan elapsed)
        {
            if (elapsed < TimeSpan.Zero)
            {
                elapsed = TimeSpan.Zero;
            }

            int hours = (int)elapsed.TotalHours;
            return hours.ToString("00", CultureInfo.InvariantCulture) + ":"
                + elapsed.Minutes.ToString("00", CultureInfo.InvariantCulture) + ":"
                + elapsed.Seconds.ToString("00", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 主题切换按钮状态变化时切换全局色彩模式
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件参数，包含切换后的选中状态</param>
        private void btn_mode_ToggleChanged(object sender, AntdUI.BoolEventArgs e)
        {
            // ApplyTheme 里会回写 btn_mode.Toggle，值相同时 setter 直接返回，不会递归
            if (AntdUI.Config.IsDark == e.Value)
            {
                return;
            }

            // Mode setter 会按新模式重算主色阶并派发 THEME 事件
            AntdUI.Config.IsDark = e.Value;
            ApplyTheme();

            // 自绘控件可能残留旧色，强制整窗连同子控件重绘
            Invalidate(true);
        }
    }
}
