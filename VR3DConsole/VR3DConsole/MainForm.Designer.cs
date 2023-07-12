namespace VR3DConsole
{
    public class DoubleBufferListView : System.Windows.Forms.ListView
    {
        public DoubleBufferListView()
        {
            SetStyle(System.Windows.Forms.ControlStyles.DoubleBuffer |
              System.Windows.Forms.ControlStyles.OptimizedDoubleBuffer |
              System.Windows.Forms.ControlStyles.AllPaintingInWmPaint, true);
            UpdateStyles();
        }
    }
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.listBoxReport = new System.Windows.Forms.ListBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.buttonFinishProject = new System.Windows.Forms.Button();
            this.buttonCheckPara = new System.Windows.Forms.Button();
            this.buttonGetCaptureNum = new System.Windows.Forms.Button();
            this.buttonLight = new System.Windows.Forms.Button();
            this.buttonGrab = new System.Windows.Forms.Button();
            this.buttonPreview = new System.Windows.Forms.Button();
            this.buttonNew = new System.Windows.Forms.Button();
            this.buttonQuit = new System.Windows.Forms.Button();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelCameras = new System.Windows.Forms.Panel();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.labelCurrentProject = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.buttonRecord = new System.Windows.Forms.Button();
            this.comboBoxRestart = new System.Windows.Forms.ComboBox();
            this.checkBoxForcetoshut = new System.Windows.Forms.CheckBox();
            this.comboBoxDowners = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.buttonRestart = new System.Windows.Forms.Button();
            this.textBoxDelay = new System.Windows.Forms.TextBox();
            this.buttonStartDowner = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.buttonShutDowners = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.listViewTerminal = new VR3DConsole.DoubleBufferListView();
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader13 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.listViewCameras = new VR3DConsole.DoubleBufferListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader16 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader17 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader18 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.清除下位机所有数据慎重ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.转换所有数据ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timerCapture = new System.Windows.Forms.Timer(this.components);
            this.timerStartDownerDelay = new System.Windows.Forms.Timer(this.components);
            this.timerRestart = new System.Windows.Forms.Timer(this.components);
            this.timerShutDownerDelay = new System.Windows.Forms.Timer(this.components);
            this.timerRepair = new System.Windows.Forms.Timer(this.components);
            this.comm = new System.IO.Ports.SerialPort(this.components);
            this.timerSetGain4D = new System.Windows.Forms.Timer(this.components);
            this.timerSetGainOLAT = new System.Windows.Forms.Timer(this.components);
            this.timerAllDelay = new System.Windows.Forms.Timer(this.components);
            this.backgroundWorkerBackupRecords = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorkerDeleteDirs = new System.ComponentModel.BackgroundWorker();
            this.timerGrab = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxSetDelay = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelCameras.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.listBoxReport);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1167, 72);
            this.panel1.TabIndex = 0;
            // 
            // listBoxReport
            // 
            this.listBoxReport.BackColor = System.Drawing.SystemColors.WindowText;
            this.listBoxReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listBoxReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxReport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.listBoxReport.FormattingEnabled = true;
            this.listBoxReport.ItemHeight = 12;
            this.listBoxReport.Location = new System.Drawing.Point(0, 0);
            this.listBoxReport.Name = "listBoxReport";
            this.listBoxReport.Size = new System.Drawing.Size(1167, 72);
            this.listBoxReport.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Gray;
            this.panel2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel2.BackgroundImage")));
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 72);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1167, 81);
            this.panel2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Gray;
            this.panel3.Controls.Add(this.buttonFinishProject);
            this.panel3.Controls.Add(this.buttonCheckPara);
            this.panel3.Controls.Add(this.buttonGetCaptureNum);
            this.panel3.Controls.Add(this.buttonLight);
            this.panel3.Controls.Add(this.buttonGrab);
            this.panel3.Controls.Add(this.buttonPreview);
            this.panel3.Controls.Add(this.buttonNew);
            this.panel3.Controls.Add(this.buttonQuit);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 973);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1167, 68);
            this.panel3.TabIndex = 2;
            // 
            // buttonFinishProject
            // 
            this.buttonFinishProject.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonFinishProject.BackColor = System.Drawing.Color.Transparent;
            this.buttonFinishProject.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonFinishProject.BackgroundImage")));
            this.buttonFinishProject.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonFinishProject.Enabled = false;
            this.buttonFinishProject.FlatAppearance.BorderSize = 0;
            this.buttonFinishProject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonFinishProject.Font = new System.Drawing.Font("等线", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonFinishProject.Location = new System.Drawing.Point(860, 11);
            this.buttonFinishProject.Name = "buttonFinishProject";
            this.buttonFinishProject.Size = new System.Drawing.Size(143, 46);
            this.buttonFinishProject.TabIndex = 12;
            this.buttonFinishProject.Text = "结束拍摄";
            this.buttonFinishProject.UseVisualStyleBackColor = false;
            this.buttonFinishProject.Click += new System.EventHandler(this.buttonFinishProject_Click);
            // 
            // buttonCheckPara
            // 
            this.buttonCheckPara.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCheckPara.BackColor = System.Drawing.Color.Transparent;
            this.buttonCheckPara.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonCheckPara.BackgroundImage")));
            this.buttonCheckPara.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonCheckPara.FlatAppearance.BorderSize = 0;
            this.buttonCheckPara.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCheckPara.Font = new System.Drawing.Font("等线", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonCheckPara.Location = new System.Drawing.Point(159, 11);
            this.buttonCheckPara.Name = "buttonCheckPara";
            this.buttonCheckPara.Size = new System.Drawing.Size(132, 46);
            this.buttonCheckPara.TabIndex = 10;
            this.buttonCheckPara.Text = "刷新信息";
            this.buttonCheckPara.UseVisualStyleBackColor = false;
            this.buttonCheckPara.Click += new System.EventHandler(this.buttonCheckPara_Click);
            // 
            // buttonGetCaptureNum
            // 
            this.buttonGetCaptureNum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonGetCaptureNum.BackColor = System.Drawing.Color.Transparent;
            this.buttonGetCaptureNum.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonGetCaptureNum.BackgroundImage")));
            this.buttonGetCaptureNum.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonGetCaptureNum.Enabled = false;
            this.buttonGetCaptureNum.FlatAppearance.BorderSize = 0;
            this.buttonGetCaptureNum.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonGetCaptureNum.Font = new System.Drawing.Font("等线", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonGetCaptureNum.Location = new System.Drawing.Point(711, 11);
            this.buttonGetCaptureNum.Name = "buttonGetCaptureNum";
            this.buttonGetCaptureNum.Size = new System.Drawing.Size(143, 46);
            this.buttonGetCaptureNum.TabIndex = 11;
            this.buttonGetCaptureNum.Text = "拍摄数量";
            this.buttonGetCaptureNum.UseVisualStyleBackColor = false;
            this.buttonGetCaptureNum.Click += new System.EventHandler(this.buttonGetCaptureNum_Click);
            // 
            // buttonLight
            // 
            this.buttonLight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonLight.BackColor = System.Drawing.Color.Transparent;
            this.buttonLight.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonLight.BackgroundImage")));
            this.buttonLight.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonLight.Enabled = false;
            this.buttonLight.FlatAppearance.BorderSize = 0;
            this.buttonLight.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonLight.Font = new System.Drawing.Font("等线", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonLight.Location = new System.Drawing.Point(435, 11);
            this.buttonLight.Name = "buttonLight";
            this.buttonLight.Size = new System.Drawing.Size(132, 46);
            this.buttonLight.TabIndex = 10;
            this.buttonLight.Text = "开始触发";
            this.buttonLight.UseVisualStyleBackColor = false;
            this.buttonLight.Visible = false;
            this.buttonLight.Click += new System.EventHandler(this.buttonCapture_Click);
            // 
            // buttonGrab
            // 
            this.buttonGrab.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonGrab.BackColor = System.Drawing.Color.Transparent;
            this.buttonGrab.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonGrab.BackgroundImage")));
            this.buttonGrab.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonGrab.Enabled = false;
            this.buttonGrab.FlatAppearance.BorderSize = 0;
            this.buttonGrab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonGrab.Font = new System.Drawing.Font("等线", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonGrab.Location = new System.Drawing.Point(573, 11);
            this.buttonGrab.Name = "buttonGrab";
            this.buttonGrab.Size = new System.Drawing.Size(132, 46);
            this.buttonGrab.TabIndex = 6;
            this.buttonGrab.Text = "停止采集";
            this.buttonGrab.UseVisualStyleBackColor = false;
            this.buttonGrab.Click += new System.EventHandler(this.buttonReadytoStorage_Click);
            // 
            // buttonPreview
            // 
            this.buttonPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonPreview.BackColor = System.Drawing.Color.Transparent;
            this.buttonPreview.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonPreview.BackgroundImage")));
            this.buttonPreview.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonPreview.FlatAppearance.BorderSize = 0;
            this.buttonPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonPreview.Font = new System.Drawing.Font("等线", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonPreview.Location = new System.Drawing.Point(21, 11);
            this.buttonPreview.Name = "buttonPreview";
            this.buttonPreview.Size = new System.Drawing.Size(132, 46);
            this.buttonPreview.TabIndex = 6;
            this.buttonPreview.Text = "开始预览";
            this.buttonPreview.UseVisualStyleBackColor = false;
            this.buttonPreview.Click += new System.EventHandler(this.buttonStartPreview_Click);
            // 
            // buttonNew
            // 
            this.buttonNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonNew.BackColor = System.Drawing.Color.Transparent;
            this.buttonNew.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonNew.BackgroundImage")));
            this.buttonNew.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonNew.Enabled = false;
            this.buttonNew.FlatAppearance.BorderSize = 0;
            this.buttonNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonNew.Font = new System.Drawing.Font("等线", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonNew.Location = new System.Drawing.Point(297, 11);
            this.buttonNew.Name = "buttonNew";
            this.buttonNew.Size = new System.Drawing.Size(132, 46);
            this.buttonNew.TabIndex = 6;
            this.buttonNew.Text = "新建";
            this.buttonNew.UseVisualStyleBackColor = false;
            this.buttonNew.Click += new System.EventHandler(this.buttonNew_Click);
            // 
            // buttonQuit
            // 
            this.buttonQuit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonQuit.BackColor = System.Drawing.Color.Transparent;
            this.buttonQuit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonQuit.BackgroundImage")));
            this.buttonQuit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonQuit.FlatAppearance.BorderSize = 0;
            this.buttonQuit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonQuit.Font = new System.Drawing.Font("等线", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonQuit.Location = new System.Drawing.Point(1017, 11);
            this.buttonQuit.Name = "buttonQuit";
            this.buttonQuit.Size = new System.Drawing.Size(143, 46);
            this.buttonQuit.TabIndex = 9;
            this.buttonQuit.Text = "退出";
            this.buttonQuit.UseVisualStyleBackColor = false;
            this.buttonQuit.Click += new System.EventHandler(this.buttonQuit_Click);
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.DarkGray;
            this.panelMain.Controls.Add(this.panelCameras);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 153);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1167, 820);
            this.panelMain.TabIndex = 3;
            // 
            // panelCameras
            // 
            this.panelCameras.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panelCameras.Controls.Add(this.groupBox4);
            this.panelCameras.Controls.Add(this.groupBox2);
            this.panelCameras.Controls.Add(this.groupBox1);
            this.panelCameras.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCameras.Location = new System.Drawing.Point(0, 0);
            this.panelCameras.Name = "panelCameras";
            this.panelCameras.Size = new System.Drawing.Size(1167, 820);
            this.panelCameras.TabIndex = 0;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.comboBoxSetDelay);
            this.groupBox4.Controls.Add(this.label1);
            this.groupBox4.Controls.Add(this.labelCurrentProject);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.buttonRecord);
            this.groupBox4.Controls.Add(this.comboBoxRestart);
            this.groupBox4.Controls.Add(this.checkBoxForcetoshut);
            this.groupBox4.Controls.Add(this.comboBoxDowners);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.buttonRestart);
            this.groupBox4.Controls.Add(this.textBoxDelay);
            this.groupBox4.Controls.Add(this.buttonStartDowner);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Controls.Add(this.buttonShutDowners);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox4.Font = new System.Drawing.Font("黑体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox4.Location = new System.Drawing.Point(0, 568);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(497, 248);
            this.groupBox4.TabIndex = 5;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "相关信息";
            // 
            // labelCurrentProject
            // 
            this.labelCurrentProject.AutoSize = true;
            this.labelCurrentProject.Location = new System.Drawing.Point(60, 68);
            this.labelCurrentProject.Name = "labelCurrentProject";
            this.labelCurrentProject.Size = new System.Drawing.Size(39, 16);
            this.labelCurrentProject.TabIndex = 18;
            this.labelCurrentProject.Text = "None";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(60, 32);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 16);
            this.label4.TabIndex = 18;
            this.label4.Text = "当前工程名：";
            // 
            // buttonRecord
            // 
            this.buttonRecord.Location = new System.Drawing.Point(65, 327);
            this.buttonRecord.Name = "buttonRecord";
            this.buttonRecord.Size = new System.Drawing.Size(101, 32);
            this.buttonRecord.TabIndex = 17;
            this.buttonRecord.Text = "开始录音";
            this.buttonRecord.UseVisualStyleBackColor = true;
            this.buttonRecord.Visible = false;
            this.buttonRecord.Click += new System.EventHandler(this.buttonRecord_Click);
            // 
            // comboBoxRestart
            // 
            this.comboBoxRestart.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxRestart.Enabled = false;
            this.comboBoxRestart.FormattingEnabled = true;
            this.comboBoxRestart.Location = new System.Drawing.Point(348, 300);
            this.comboBoxRestart.Name = "comboBoxRestart";
            this.comboBoxRestart.Size = new System.Drawing.Size(101, 24);
            this.comboBoxRestart.TabIndex = 11;
            this.comboBoxRestart.Visible = false;
            // 
            // checkBoxForcetoshut
            // 
            this.checkBoxForcetoshut.AutoSize = true;
            this.checkBoxForcetoshut.Checked = true;
            this.checkBoxForcetoshut.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxForcetoshut.Location = new System.Drawing.Point(174, 341);
            this.checkBoxForcetoshut.Name = "checkBoxForcetoshut";
            this.checkBoxForcetoshut.Size = new System.Drawing.Size(170, 20);
            this.checkBoxForcetoshut.TabIndex = 16;
            this.checkBoxForcetoshut.Text = "强制关闭下位机软件";
            this.checkBoxForcetoshut.UseVisualStyleBackColor = true;
            this.checkBoxForcetoshut.Visible = false;
            // 
            // comboBoxDowners
            // 
            this.comboBoxDowners.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDowners.Enabled = false;
            this.comboBoxDowners.FormattingEnabled = true;
            this.comboBoxDowners.Location = new System.Drawing.Point(102, 300);
            this.comboBoxDowners.Name = "comboBoxDowners";
            this.comboBoxDowners.Size = new System.Drawing.Size(206, 24);
            this.comboBoxDowners.TabIndex = 11;
            this.comboBoxDowners.Visible = false;
            this.comboBoxDowners.SelectedIndexChanged += new System.EventHandler(this.comboBoxDowners_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(460, 335);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(15, 16);
            this.label6.TabIndex = 15;
            this.label6.Text = "s";
            this.label6.Visible = false;
            // 
            // buttonRestart
            // 
            this.buttonRestart.BackColor = System.Drawing.Color.Transparent;
            this.buttonRestart.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonRestart.BackgroundImage")));
            this.buttonRestart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonRestart.Enabled = false;
            this.buttonRestart.FlatAppearance.BorderSize = 0;
            this.buttonRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRestart.Font = new System.Drawing.Font("等线", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonRestart.Location = new System.Drawing.Point(348, 270);
            this.buttonRestart.Name = "buttonRestart";
            this.buttonRestart.Size = new System.Drawing.Size(99, 24);
            this.buttonRestart.TabIndex = 12;
            this.buttonRestart.Text = "重启";
            this.buttonRestart.UseVisualStyleBackColor = false;
            this.buttonRestart.Visible = false;
            this.buttonRestart.Click += new System.EventHandler(this.buttonRestart_Click);
            // 
            // textBoxDelay
            // 
            this.textBoxDelay.Location = new System.Drawing.Point(425, 335);
            this.textBoxDelay.Name = "textBoxDelay";
            this.textBoxDelay.Size = new System.Drawing.Size(29, 26);
            this.textBoxDelay.TabIndex = 14;
            this.textBoxDelay.Text = "0";
            this.textBoxDelay.Visible = false;
            // 
            // buttonStartDowner
            // 
            this.buttonStartDowner.BackColor = System.Drawing.Color.Transparent;
            this.buttonStartDowner.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonStartDowner.BackgroundImage")));
            this.buttonStartDowner.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonStartDowner.Enabled = false;
            this.buttonStartDowner.FlatAppearance.BorderSize = 0;
            this.buttonStartDowner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonStartDowner.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonStartDowner.Location = new System.Drawing.Point(102, 270);
            this.buttonStartDowner.Name = "buttonStartDowner";
            this.buttonStartDowner.Size = new System.Drawing.Size(99, 24);
            this.buttonStartDowner.TabIndex = 12;
            this.buttonStartDowner.Text = "连接下位机";
            this.buttonStartDowner.UseVisualStyleBackColor = false;
            this.buttonStartDowner.Visible = false;
            this.buttonStartDowner.Click += new System.EventHandler(this.buttonStartDowner_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(357, 338);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 16);
            this.label5.TabIndex = 13;
            this.label5.Text = "拍摄延迟";
            this.label5.Visible = false;
            // 
            // buttonShutDowners
            // 
            this.buttonShutDowners.BackColor = System.Drawing.Color.Transparent;
            this.buttonShutDowners.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonShutDowners.BackgroundImage")));
            this.buttonShutDowners.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonShutDowners.Enabled = false;
            this.buttonShutDowners.FlatAppearance.BorderSize = 0;
            this.buttonShutDowners.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonShutDowners.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonShutDowners.Location = new System.Drawing.Point(209, 270);
            this.buttonShutDowners.Name = "buttonShutDowners";
            this.buttonShutDowners.Size = new System.Drawing.Size(99, 24);
            this.buttonShutDowners.TabIndex = 12;
            this.buttonShutDowners.Text = "断开下位机";
            this.buttonShutDowners.UseVisualStyleBackColor = false;
            this.buttonShutDowners.Visible = false;
            this.buttonShutDowners.Click += new System.EventHandler(this.buttonShutDowners_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.listViewTerminal);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox2.Font = new System.Drawing.Font("黑体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(497, 568);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "终端信息";
            // 
            // listViewTerminal
            // 
            this.listViewTerminal.BackColor = System.Drawing.Color.DarkGray;
            this.listViewTerminal.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader9,
            this.columnHeader12,
            this.columnHeader13,
            this.columnHeader10,
            this.columnHeader11});
            this.listViewTerminal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewTerminal.Font = new System.Drawing.Font("黑体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listViewTerminal.ForeColor = System.Drawing.SystemColors.WindowText;
            this.listViewTerminal.FullRowSelect = true;
            this.listViewTerminal.GridLines = true;
            this.listViewTerminal.HideSelection = false;
            this.listViewTerminal.Location = new System.Drawing.Point(3, 22);
            this.listViewTerminal.MultiSelect = false;
            this.listViewTerminal.Name = "listViewTerminal";
            this.listViewTerminal.Size = new System.Drawing.Size(491, 543);
            this.listViewTerminal.TabIndex = 1;
            this.listViewTerminal.UseCompatibleStateImageBehavior = false;
            this.listViewTerminal.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "下位机名";
            this.columnHeader9.Width = 99;
            // 
            // columnHeader12
            // 
            this.columnHeader12.Text = "主程序状态";
            this.columnHeader12.Width = 97;
            // 
            // columnHeader13
            // 
            this.columnHeader13.Text = "剩余空间（GB）";
            this.columnHeader13.Width = 136;
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "相机数";
            this.columnHeader10.Width = 72;
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "应连接";
            this.columnHeader11.Width = 82;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.listViewCameras);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Right;
            this.groupBox1.Font = new System.Drawing.Font("黑体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox1.Location = new System.Drawing.Point(497, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(666, 816);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "相机信息";
            // 
            // listViewCameras
            // 
            this.listViewCameras.BackColor = System.Drawing.Color.DarkGray;
            this.listViewCameras.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader16,
            this.columnHeader17,
            this.columnHeader18});
            this.listViewCameras.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewCameras.Font = new System.Drawing.Font("黑体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listViewCameras.FullRowSelect = true;
            this.listViewCameras.GridLines = true;
            this.listViewCameras.HideSelection = false;
            this.listViewCameras.Location = new System.Drawing.Point(3, 22);
            this.listViewCameras.MultiSelect = false;
            this.listViewCameras.Name = "listViewCameras";
            this.listViewCameras.Size = new System.Drawing.Size(660, 791);
            this.listViewCameras.TabIndex = 0;
            this.listViewCameras.UseCompatibleStateImageBehavior = false;
            this.listViewCameras.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "下位机名";
            this.columnHeader1.Width = 96;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "相机SN";
            this.columnHeader2.Width = 141;
            // 
            // columnHeader16
            // 
            this.columnHeader16.Text = "拍摄数量";
            this.columnHeader16.Width = 88;
            // 
            // columnHeader17
            // 
            this.columnHeader17.Text = "打开状态";
            this.columnHeader17.Width = 92;
            // 
            // columnHeader18
            // 
            this.columnHeader18.Text = "采集状态";
            this.columnHeader18.Width = 88;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.清除下位机所有数据慎重ToolStripMenuItem,
            this.转换所有数据ToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(245, 48);
            // 
            // 清除下位机所有数据慎重ToolStripMenuItem
            // 
            this.清除下位机所有数据慎重ToolStripMenuItem.Name = "清除下位机所有数据慎重ToolStripMenuItem";
            this.清除下位机所有数据慎重ToolStripMenuItem.Size = new System.Drawing.Size(244, 22);
            this.清除下位机所有数据慎重ToolStripMenuItem.Text = "清除下位机所有数据（慎重！）";
            this.清除下位机所有数据慎重ToolStripMenuItem.Click += new System.EventHandler(this.清除下位机所有数据慎重ToolStripMenuItem_Click);
            // 
            // 转换所有数据ToolStripMenuItem
            // 
            this.转换所有数据ToolStripMenuItem.Name = "转换所有数据ToolStripMenuItem";
            this.转换所有数据ToolStripMenuItem.Size = new System.Drawing.Size(244, 22);
            this.转换所有数据ToolStripMenuItem.Text = "转换所有数据";
            this.转换所有数据ToolStripMenuItem.Click += new System.EventHandler(this.转换所有数据ToolStripMenuItem_Click);
            // 
            // timerCapture
            // 
            this.timerCapture.Tick += new System.EventHandler(this.timerCapture_Tick);
            // 
            // timerStartDownerDelay
            // 
            this.timerStartDownerDelay.Interval = 90000;
            this.timerStartDownerDelay.Tick += new System.EventHandler(this.timerStartDownerDelay_Tick);
            // 
            // timerRestart
            // 
            this.timerRestart.Interval = 5000;
            this.timerRestart.Tick += new System.EventHandler(this.timerRestart_Tick);
            // 
            // timerShutDownerDelay
            // 
            this.timerShutDownerDelay.Interval = 90000;
            this.timerShutDownerDelay.Tick += new System.EventHandler(this.timerShutDownerDelay_Tick);
            // 
            // timerRepair
            // 
            this.timerRepair.Interval = 1;
            this.timerRepair.Tick += new System.EventHandler(this.timerRepair_Tick);
            // 
            // comm
            // 
            this.comm.BaudRate = 115200;
            // 
            // timerSetGain4D
            // 
            this.timerSetGain4D.Interval = 800;
            this.timerSetGain4D.Tick += new System.EventHandler(this.timerSetGain4D_Tick);
            // 
            // timerSetGainOLAT
            // 
            this.timerSetGainOLAT.Interval = 800;
            this.timerSetGainOLAT.Tick += new System.EventHandler(this.timerSetGainOLAT_Tick);
            // 
            // timerAllDelay
            // 
            this.timerAllDelay.Interval = 3000;
            this.timerAllDelay.Tick += new System.EventHandler(this.timerAllDelay_Tick);
            // 
            // backgroundWorkerBackupRecords
            // 
            this.backgroundWorkerBackupRecords.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorkerBackupRecords_DoWork);
            this.backgroundWorkerBackupRecords.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorkerBackupRecords_RunWorkerCompleted);
            // 
            // backgroundWorkerDeleteDirs
            // 
            this.backgroundWorkerDeleteDirs.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorkerDeleteDirs_DoWork);
            this.backgroundWorkerDeleteDirs.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorkerDeleteDirs_RunWorkerCompleted);
            // 
            // timerGrab
            // 
            this.timerGrab.Interval = 1;
            this.timerGrab.Tick += new System.EventHandler(this.timerGrab_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(60, 146);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 16);
            this.label1.TabIndex = 19;
            this.label1.Text = "延时设置";
            // 
            // comboBoxSetDelay
            // 
            this.comboBoxSetDelay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSetDelay.FormattingEnabled = true;
            this.comboBoxSetDelay.Items.AddRange(new object[] {
            "100",
            "200",
            "300",
            "400",
            "500",
            "600",
            "700",
            "800",
            "900",
            "1000"});
            this.comboBoxSetDelay.Location = new System.Drawing.Point(137, 143);
            this.comboBoxSetDelay.Name = "comboBoxSetDelay";
            this.comboBoxSetDelay.Size = new System.Drawing.Size(222, 24);
            this.comboBoxSetDelay.TabIndex = 20;
            this.comboBoxSetDelay.SelectedIndexChanged += new System.EventHandler(this.comboBoxSetDelay_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(365, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(23, 16);
            this.label2.TabIndex = 21;
            this.label2.Text = "us";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1167, 1041);
            this.ContextMenuStrip = this.contextMenuStrip1;
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VR3DConsole";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.panelCameras.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ListBox listBoxReport;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button buttonQuit;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelCameras;
        private DoubleBufferListView listViewCameras;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private DoubleBufferListView listViewTerminal;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.ColumnHeader columnHeader12;
        private System.Windows.Forms.ColumnHeader columnHeader13;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button buttonNew;
        private System.Windows.Forms.Button buttonCheckPara;
        private System.Windows.Forms.Button buttonLight;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 清除下位机所有数据慎重ToolStripMenuItem;
        private System.Windows.Forms.ComboBox comboBoxRestart;
        private System.Windows.Forms.Button buttonRestart;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Timer timerCapture;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBoxDelay;
        private System.Windows.Forms.ColumnHeader columnHeader10;
        private System.Windows.Forms.Button buttonStartDowner;
        private System.Windows.Forms.ComboBox comboBoxDowners;
        private System.Windows.Forms.Timer timerStartDownerDelay;
        private System.Windows.Forms.Timer timerRestart;
        private System.Windows.Forms.Button buttonShutDowners;
        private System.Windows.Forms.CheckBox checkBoxForcetoshut;
        private System.Windows.Forms.Timer timerShutDownerDelay;
        private System.Windows.Forms.ColumnHeader columnHeader11;
        private System.Windows.Forms.Timer timerRepair;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.ColumnHeader columnHeader16;
        private System.Windows.Forms.ColumnHeader columnHeader17;
        private System.Windows.Forms.Button buttonGrab;
        private System.Windows.Forms.Button buttonPreview;
        private System.Windows.Forms.ColumnHeader columnHeader18;
        private System.Windows.Forms.Button buttonGetCaptureNum;
        private System.IO.Ports.SerialPort comm;
        private System.Windows.Forms.Button buttonRecord;
        private System.Windows.Forms.Timer timerSetGain4D;
        private System.Windows.Forms.Timer timerSetGainOLAT;
        private System.Windows.Forms.Timer timerAllDelay;
        private System.Windows.Forms.Label labelCurrentProject;
        private System.Windows.Forms.Label label4;
        private System.ComponentModel.BackgroundWorker backgroundWorkerBackupRecords;
        private System.ComponentModel.BackgroundWorker backgroundWorkerDeleteDirs;
        private System.Windows.Forms.Timer timerGrab;
        private System.Windows.Forms.Button buttonFinishProject;
        private System.Windows.Forms.ToolStripMenuItem 转换所有数据ToolStripMenuItem;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBoxSetDelay;
        private System.Windows.Forms.Label label1;
    }
}

