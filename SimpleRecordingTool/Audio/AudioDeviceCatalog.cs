using System;
using System.Collections.Generic;
using NAudio.CoreAudioApi;

namespace SimpleRecordingTool.Audio
{
    /// <summary>
    /// 录制源目录
    /// 负责枚举系统声音来源与可用的麦克风设备
    /// </summary>
    public static class AudioDeviceCatalog
    {
        /// <summary>
        /// 系统声音来源的显示名称
        /// </summary>
        public const string SystemSoundDisplayName = "系统声音";

        /// <summary>
        /// 枚举全部可用录制源
        /// 系统声音固定排在首位，其后是处于活动状态的麦克风设备
        /// 设备枚举必须在窗体加载之后调用，不得在构造函数中执行
        /// </summary>
        /// <returns>录制源列表，系统声音项始终存在</returns>
        /// <exception cref="InvalidOperationException">系统未安装可用的音频输出设备时抛出</exception>
        public static IList<AudioSourceItem> Load()
        {
            var items = new List<AudioSourceItem>();
            items.Add(new AudioSourceItem(AudioSourceKind.SystemSound, SystemSoundDisplayName, null));

            using (var enumerator = new MMDeviceEnumerator())
            {
                EnsureRenderDeviceExists(enumerator);

                foreach (MMDevice device in enumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active))
                {
                    string name = string.IsNullOrWhiteSpace(device.FriendlyName)
                        ? "未命名麦克风"
                        : device.FriendlyName;
                    items.Add(new AudioSourceItem(AudioSourceKind.Microphone, name, device.ID));
                }
            }

            return items;
        }

        /// <summary>
        /// 按设备标识获取麦克风设备
        /// </summary>
        /// <param name="deviceId">设备标识</param>
        /// <returns>对应的麦克风设备</returns>
        /// <exception cref="InvalidOperationException">设备不存在或已停用时抛出</exception>
        public static MMDevice GetCaptureDevice(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                throw new InvalidOperationException("未指定麦克风设备，请重新选择录制源。");
            }

            using (var enumerator = new MMDeviceEnumerator())
            {
                try
                {
                    return enumerator.GetDevice(deviceId);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        "无法打开所选麦克风，设备可能已被拔出或停用。请重新选择录制源。", ex);
                }
            }
        }

        /// <summary>
        /// 获取系统默认音频输出设备
        /// 用于 Loopback 采集系统播放的声音
        /// </summary>
        /// <returns>系统默认输出设备</returns>
        /// <exception cref="InvalidOperationException">没有可用输出设备时抛出</exception>
        public static MMDevice GetDefaultRenderDevice()
        {
            using (var enumerator = new MMDeviceEnumerator())
            {
                try
                {
                    MMDevice renderDevice = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
                    if (renderDevice == null)
                    {
                        throw new InvalidOperationException("系统没有可用的音频输出设备，无法录制系统声音。");
                    }

                    return renderDevice;
                }
                catch (InvalidOperationException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        "系统没有可用的音频输出设备，无法录制系统声音。请先安装或启用声卡。", ex);
                }
            }
        }

        /// <summary>
        /// 校验系统存在可用的音频输出设备
        /// 没有输出设备时系统声音录制无法进行
        /// </summary>
        /// <param name="enumerator">设备枚举器</param>
        /// <exception cref="InvalidOperationException">没有可用输出设备时抛出</exception>
        private static void EnsureRenderDeviceExists(MMDeviceEnumerator enumerator)
        {
            try
            {
                MMDevice renderDevice = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
                if (renderDevice == null)
                {
                    throw new InvalidOperationException("系统没有可用的音频输出设备，无法录制系统声音。");
                }
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "系统没有可用的音频输出设备，无法录制系统声音。请先安装或启用声卡。", ex);
            }
        }
    }
}
