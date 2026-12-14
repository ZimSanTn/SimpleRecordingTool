namespace SimpleRecordingTool
{
    partial class frmMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.hdrBar = new AntdUI.PageHeader();
            this.btn_mode = new AntdUI.Button();
            this.btnPin = new AntdUI.Button();
            this.lblSourceCaption = new AntdUI.Label();
            this.cmbSource = new AntdUI.Select();
            this.btnRefresh = new AntdUI.Button();
            this.pnlStatus = new AntdUI.Panel();
            this.lblElapsedCaption = new AntdUI.Label();
            this.lblElapsed = new AntdUI.Label();
            this.lblFormat = new AntdUI.Label();
            this.lblLevelCaption = new AntdUI.Label();
            this.prgLevel = new AntdUI.Progress();
            this.lblLevel = new AntdUI.Label();
            this.btnStart = new AntdUI.Button();
            this.btnStop = new AntdUI.Button();
            this.btnSave = new AntdUI.Button();
            this.tmrUpdate = new System.Windows.Forms.Timer(this.components);
            this.dlgSave = new System.Windows.Forms.SaveFileDialog();
            this.hdrBar.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // hdrBar
            // 
            this.hdrBar.CancelButton = true;
            this.hdrBar.CloseSize = 44;
            this.hdrBar.Controls.Add(this.btn_mode);
            this.hdrBar.Controls.Add(this.btnPin);
            this.hdrBar.DividerColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(240)))), ((int)(((byte)(243)))));
            this.hdrBar.DividerShow = true;
            this.hdrBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.hdrBar.EnableDoubleClickMaximize = false;
            this.hdrBar.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F);
            this.hdrBar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(33)))), ((int)(((byte)(41)))));
            this.hdrBar.Location = new System.Drawing.Point(0, 0);
            this.hdrBar.MaximizeBox = false;
            this.hdrBar.Name = "hdrBar";
            this.hdrBar.ShowButton = true;
            this.hdrBar.ShowIcon = true;
            this.hdrBar.Size = new System.Drawing.Size(557, 44);
            this.hdrBar.TabIndex = 0;
            this.hdrBar.Text = "录音";
            this.hdrBar.UseTextBold = false;
            // 
            // btn_mode
            // 
            this.btn_mode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_mode.AutoToggle = true;
            this.btn_mode.BackActive = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btn_mode.BackHover = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.btn_mode.DefaultBack = System.Drawing.Color.White;
            this.btn_mode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(89)))), ((int)(((byte)(105)))));
            this.btn_mode.ForeHover = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(33)))), ((int)(((byte)(41)))));
            this.btn_mode.IconRatio = 0.8F;
            this.btn_mode.IconSvg = "SunOutlined";
            this.btn_mode.Location = new System.Drawing.Point(425, -1);
            this.btn_mode.Name = "btn_mode";
            this.btn_mode.Radius = 0;
            this.btn_mode.Size = new System.Drawing.Size(44, 44);
            this.btn_mode.TabIndex = 1;
            this.btn_mode.ToggleBack = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(251)))));
            this.btn_mode.ToggleBackActive = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btn_mode.ToggleBackHover = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.btn_mode.ToggleFore = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(102)))), ((int)(((byte)(195)))));
            this.btn_mode.ToggleIconSvg = "MoonOutlined";
            this.btn_mode.WaveSize = 0;
            this.btn_mode.ToggleChanged += new AntdUI.BoolEventHandler(this.btn_mode_ToggleChanged);
            // 
            // btnPin
            // 
            this.btnPin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPin.AutoToggle = true;
            this.btnPin.BackActive = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnPin.BackHover = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.btnPin.DefaultBack = System.Drawing.Color.White;
            this.btnPin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(89)))), ((int)(((byte)(105)))));
            this.btnPin.ForeHover = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(33)))), ((int)(((byte)(41)))));
            this.btnPin.IconRatio = 0.8F;
            this.btnPin.IconSvg = "PushpinOutlined";
            this.btnPin.Location = new System.Drawing.Point(381, -1);
            this.btnPin.Name = "btnPin";
            this.btnPin.Radius = 0;
            this.btnPin.Size = new System.Drawing.Size(44, 44);
            this.btnPin.TabIndex = 0;
            this.btnPin.ToggleBack = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(251)))));
            this.btnPin.ToggleBackActive = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnPin.ToggleBackHover = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.btnPin.ToggleFore = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(102)))), ((int)(((byte)(195)))));
            this.btnPin.ToggleIconSvg = "PushpinFilled";
            this.btnPin.WaveSize = 0;
            this.btnPin.ToggleChanged += new AntdUI.BoolEventHandler(this.btnPin_ToggleChanged);
            // 
            // lblSourceCaption
            // 
            this.lblSourceCaption.AutoSizeMode = AntdUI.TAutoSize.Auto;
            this.lblSourceCaption.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F);
            this.lblSourceCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(89)))), ((int)(((byte)(105)))));
            this.lblSourceCaption.Location = new System.Drawing.Point(24, 71);
            this.lblSourceCaption.Name = "lblSourceCaption";
            this.lblSourceCaption.Size = new System.Drawing.Size(42, 18);
            this.lblSourceCaption.TabIndex = 1;
            this.lblSourceCaption.Text = "录制源";
            // 
            // cmbSource
            // 
            this.cmbSource.BorderActive = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(102)))), ((int)(((byte)(195)))));
            this.cmbSource.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.cmbSource.BorderHover = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(102)))), ((int)(((byte)(195)))));
            this.cmbSource.DropDownRadius = 8;
            this.cmbSource.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F);
            this.cmbSource.Location = new System.Drawing.Point(74, 60);
            this.cmbSource.Name = "cmbSource";
            this.cmbSource.Size = new System.Drawing.Size(407, 40);
            this.cmbSource.TabIndex = 2;
            this.cmbSource.SelectedIndexChanged += new AntdUI.IntEventHandler(this.cmbSource_SelectedIndexChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackActive = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(88)))), ((int)(((byte)(172)))));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(102)))), ((int)(((byte)(195)))));
            this.btnRefresh.BackHover = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(124)))), ((int)(((byte)(214)))));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.IconRatio = 0.85F;
            this.btnRefresh.IconSvg = "RetweetOutlined";
            this.btnRefresh.Location = new System.Drawing.Point(493, 60);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Shape = AntdUI.TShape.Circle;
            this.btnRefresh.Size = new System.Drawing.Size(40, 40);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Type = AntdUI.TTypeMini.Primary;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pnlStatus
            // 
            this.pnlStatus.Back = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.pnlStatus.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.pnlStatus.BorderWidth = 1F;
            this.pnlStatus.Controls.Add(this.lblElapsedCaption);
            this.pnlStatus.Controls.Add(this.lblElapsed);
            this.pnlStatus.Controls.Add(this.lblFormat);
            this.pnlStatus.Controls.Add(this.lblLevelCaption);
            this.pnlStatus.Controls.Add(this.prgLevel);
            this.pnlStatus.Controls.Add(this.lblLevel);
            this.pnlStatus.Location = new System.Drawing.Point(24, 116);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Radius = 10;
            this.pnlStatus.Size = new System.Drawing.Size(509, 96);
            this.pnlStatus.TabIndex = 4;
            // 
            // lblElapsedCaption
            // 
            this.lblElapsedCaption.AutoSizeMode = AntdUI.TAutoSize.Auto;
            this.lblElapsedCaption.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.lblElapsedCaption.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F);
            this.lblElapsedCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(134)))), ((int)(((byte)(144)))), ((int)(((byte)(156)))));
            this.lblElapsedCaption.Location = new System.Drawing.Point(18, 26);
            this.lblElapsedCaption.Name = "lblElapsedCaption";
            this.lblElapsedCaption.Size = new System.Drawing.Size(56, 18);
            this.lblElapsedCaption.TabIndex = 0;
            this.lblElapsedCaption.Text = "已录时长";
            // 
            // lblElapsed
            // 
            this.lblElapsed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.lblElapsed.Font = new System.Drawing.Font("Consolas", 22F);
            this.lblElapsed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(33)))), ((int)(((byte)(41)))));
            this.lblElapsed.Location = new System.Drawing.Point(80, 16);
            this.lblElapsed.Name = "lblElapsed";
            this.lblElapsed.Size = new System.Drawing.Size(200, 38);
            this.lblElapsed.TabIndex = 1;
            this.lblElapsed.Text = "00:00:00";
            // 
            // lblFormat
            // 
            this.lblFormat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.lblFormat.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F);
            this.lblFormat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(134)))), ((int)(((byte)(144)))), ((int)(((byte)(156)))));
            this.lblFormat.Location = new System.Drawing.Point(311, 25);
            this.lblFormat.Name = "lblFormat";
            this.lblFormat.Size = new System.Drawing.Size(180, 20);
            this.lblFormat.TabIndex = 2;
            this.lblFormat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblLevelCaption
            // 
            this.lblLevelCaption.AutoSizeMode = AntdUI.TAutoSize.Auto;
            this.lblLevelCaption.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.lblLevelCaption.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F);
            this.lblLevelCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(134)))), ((int)(((byte)(144)))), ((int)(((byte)(156)))));
            this.lblLevelCaption.Location = new System.Drawing.Point(18, 66);
            this.lblLevelCaption.Name = "lblLevelCaption";
            this.lblLevelCaption.Size = new System.Drawing.Size(56, 18);
            this.lblLevelCaption.TabIndex = 3;
            this.lblLevelCaption.Text = "录音音量";
            // 
            // prgLevel
            // 
            this.prgLevel.Animation = 0;
            this.prgLevel.Back = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(235)))), ((int)(((byte)(239)))));
            this.prgLevel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.prgLevel.Fill = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(102)))), ((int)(((byte)(195)))));
            this.prgLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(89)))), ((int)(((byte)(105)))));
            this.prgLevel.Location = new System.Drawing.Point(80, 70);
            this.prgLevel.Name = "prgLevel";
            this.prgLevel.Size = new System.Drawing.Size(365, 10);
            this.prgLevel.TabIndex = 4;
            this.prgLevel.UseSystemText = true;
            // 
            // lblLevel
            // 
            this.lblLevel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.lblLevel.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F);
            this.lblLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(89)))), ((int)(((byte)(105)))));
            this.lblLevel.Location = new System.Drawing.Point(451, 66);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(45, 18);
            this.lblLevel.TabIndex = 5;
            this.lblLevel.Text = "0%";
            this.lblLevel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblLevel.Visible = false;
            // 
            // btnStart
            // 
            this.btnStart.BackActive = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(88)))), ((int)(((byte)(172)))));
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(102)))), ((int)(((byte)(195)))));
            this.btnStart.BackHover = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(124)))), ((int)(((byte)(214)))));
            this.btnStart.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.IconRatio = 0.8F;
            this.btnStart.IconSvg = "PlayCircleOutlined";
            this.btnStart.Location = new System.Drawing.Point(24, 230);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(161, 49);
            this.btnStart.TabIndex = 5;
            this.btnStart.Text = "开始录制";
            this.btnStart.Type = AntdUI.TTypeMini.Primary;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.BackActive = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(102)))), ((int)(((byte)(195)))));
            this.btnStop.BackColor = System.Drawing.Color.White;
            this.btnStop.BackHover = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(89)))), ((int)(((byte)(105)))));
            this.btnStop.BorderWidth = 1F;
            this.btnStop.DefaultBack = System.Drawing.Color.White;
            this.btnStop.DefaultBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnStop.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F);
            this.btnStop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(33)))), ((int)(((byte)(41)))));
            this.btnStop.IconRatio = 0.8F;
            this.btnStop.IconSvg = "StopOutlined";
            this.btnStop.Location = new System.Drawing.Point(198, 230);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(161, 49);
            this.btnStop.TabIndex = 6;
            this.btnStop.Text = "停止";
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackActive = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(88)))), ((int)(((byte)(172)))));
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(102)))), ((int)(((byte)(195)))));
            this.btnSave.BackHover = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(124)))), ((int)(((byte)(214)))));
            this.btnSave.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.IconRatio = 0.8F;
            this.btnSave.IconSvg = "SaveOutlined";
            this.btnSave.Location = new System.Drawing.Point(372, 230);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(161, 49);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "保存";
            this.btnSave.Type = AntdUI.TTypeMini.Primary;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // tmrUpdate
            // 
            this.tmrUpdate.Interval = 35;
            this.tmrUpdate.Tick += new System.EventHandler(this.tmrUpdate_Tick);
            // 
            // dlgSave
            // 
            this.dlgSave.DefaultExt = "wav";
            this.dlgSave.Filter = "WAV 音频文件 (*.wav)|*.wav";
            this.dlgSave.Title = "保存录音";
            // 
            // frmMain
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(557, 295);
            this.Controls.Add(this.hdrBar);
            this.Controls.Add(this.lblSourceCaption);
            this.Controls.Add(this.cmbSource);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnSave);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMain";
            this.Radius = 10;
            this.Resizable = false;
            this.Shadow = 12;
            this.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "简易录音工具";
            this.UseDwm = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMain_FormClosed);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.hdrBar.ResumeLayout(false);
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private AntdUI.PageHeader hdrBar;
        private AntdUI.Button btnPin;
        private AntdUI.Label lblSourceCaption;
        private AntdUI.Select cmbSource;
        private AntdUI.Button btnRefresh;
        private AntdUI.Panel pnlStatus;
        private AntdUI.Label lblElapsedCaption;
        private AntdUI.Label lblElapsed;
        private AntdUI.Label lblFormat;
        private AntdUI.Label lblLevelCaption;
        private AntdUI.Progress prgLevel;
        private AntdUI.Label lblLevel;
        private AntdUI.Button btnStart;
        private AntdUI.Button btnStop;
        private AntdUI.Button btnSave;
        private System.Windows.Forms.Timer tmrUpdate;
        private System.Windows.Forms.SaveFileDialog dlgSave;
        private AntdUI.Button btn_mode;
    }
}
