using System;

namespace SimpleRecordingTool.Audio
{
    /// <summary>
    /// 录制结束事件参数
    /// 携带录制过程中出现的异常信息
    /// </summary>
    public sealed class RecorderStoppedEventArgs : EventArgs
    {
        /// <summary>
        /// 初始化录制结束事件参数
        /// </summary>
        /// <param name="error">录制过程中出现的异常，正常结束时为空</param>
        public RecorderStoppedEventArgs(Exception error)
        {
            Error = error;
        }

        /// <summary>
        /// 获取录制过程中出现的异常
        /// </summary>
        public Exception Error { get; }

        /// <summary>
        /// 获取录制是否正常结束
        /// </summary>
        public bool IsNormal
        {
            get { return Error == null; }
        }
    }
}
