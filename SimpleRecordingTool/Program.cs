using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleRecordingTool
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // AntdUI 全局配置必须在创建窗体之前完成
            // 强制浅色模式，避免跟随系统深色导致配色失控
            // AntdUI.Config.Mode = AntdUI.TMode.Dark;
            // 关闭焦点边框：Button 的 waveSize 默认 4，聚焦时会用 PrimaryBorder 画一圈描边，
            // 深色模式下是 #15325B，看起来像黑圈
            AntdUI.Config.FocusBorderEnabled = false;
            // 品牌主色取项目主题色 RGB(43,102,195)，由 AntdUI 自动生成悬停与按下色阶
            AntdUI.Style.SetPrimary(Color.FromArgb(43, 102, 195));

            Application.Run(new frmMain());
        }
    }
}
