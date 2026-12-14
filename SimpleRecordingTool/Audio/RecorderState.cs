using System;

namespace SimpleRecordingTool.Audio
{
    /// <summary>
    /// 录制状态枚举
    /// 用于控制按钮可用性与状态提示文字
    /// </summary>
    public enum RecorderState
    {
        /// <summary>
        /// 就绪，尚未开始或上一次录音已处理完毕
        /// </summary>
        Ready = 0,

        /// <summary>
        /// 录制中
        /// </summary>
        Recording = 1,

        /// <summary>
        /// 已暂停，可继续或停止
        /// </summary>
        Paused = 2,

        /// <summary>
        /// 已停止，录音尚未保存，等待用户保存或放弃
        /// </summary>
        Stopped = 3
    }
}
