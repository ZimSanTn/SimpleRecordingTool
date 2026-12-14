using System;

namespace SimpleRecordingTool.Audio
{
    /// <summary>
    /// 录制源类型枚举
    /// 用于区分录制系统播放的声音与录制麦克风输入
    /// </summary>
    public enum AudioSourceKind
    {
        /// <summary>
        /// 系统声音，即电脑当前正在播放的声音
        /// </summary>
        SystemSound = 0,

        /// <summary>
        /// 麦克风输入
        /// </summary>
        Microphone = 1
    }
}
