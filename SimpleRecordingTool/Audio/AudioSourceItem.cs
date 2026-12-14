using System;

namespace SimpleRecordingTool.Audio
{
    /// <summary>
    /// 录制源条目
    /// 描述一个可供用户选择的录制来源
    /// </summary>
    public sealed class AudioSourceItem
    {
        /// <summary>
        /// 初始化录制源条目
        /// </summary>
        /// <param name="kind">录制源类型</param>
        /// <param name="displayName">界面上显示的名称</param>
        /// <param name="deviceId">设备标识，系统声音来源时为空</param>
        public AudioSourceItem(AudioSourceKind kind, string displayName, string deviceId)
        {
            Kind = kind;
            DisplayName = displayName;
            DeviceId = deviceId;
        }

        /// <summary>
        /// 获取录制源类型
        /// </summary>
        public AudioSourceKind Kind { get; }

        /// <summary>
        /// 获取界面上显示的名称
        /// </summary>
        public string DisplayName { get; }

        /// <summary>
        /// 获取设备标识
        /// </summary>
        public string DeviceId { get; }

        /// <summary>
        /// 返回界面上显示的名称
        /// </summary>
        /// <returns>显示名称文本</returns>
        public override string ToString()
        {
            return DisplayName;
        }
    }
}
