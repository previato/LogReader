namespace LogReader
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnPauseContinue = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.chkClearWhenNewFile = new System.Windows.Forms.CheckBox();
            this.chkPlayAlert = new System.Windows.Forms.CheckBox();
            this.txtAlertCondition = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.chkAutoScroll = new System.Windows.Forms.CheckBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.lstDirectories = new System.Windows.Forms.ListBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblRootDirectory = new System.Windows.Forms.Label();
            this.btnBrowserRootDirectory = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.logReaderComponent1 = new LogReader.LogReaderComponent(this.components);
            this.btnRefreshDirectories = new System.Windows.Forms.Button();
            this.ctxMenuDirectories = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tmrServiceStatus = new System.Windows.Forms.Timer(this.components);
            this.statusBar = new System.Windows.Forms.StatusStrip();
            this.tslOpenFolder = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslLogFilePath = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslSpring = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslServiceStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslReadingStatus = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.statusBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnPauseContinue
            // 
            this.btnPauseContinue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPauseContinue.Location = new System.Drawing.Point(778, 8);
            this.btnPauseContinue.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnPauseContinue.Name = "btnPauseContinue";
            this.btnPauseContinue.Size = new System.Drawing.Size(88, 59);
            this.btnPauseContinue.TabIndex = 0;
            this.btnPauseContinue.Tag = "0";
            this.btnPauseContinue.Text = "Pausar";
            this.btnPauseContinue.UseVisualStyleBackColor = true;
            this.btnPauseContinue.Click += new System.EventHandler(this.BtnPauseResume_Click);
            // 
            // txtLog
            // 
            this.txtLog.BackColor = System.Drawing.Color.Black;
            this.txtLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLog.ForeColor = System.Drawing.Color.Lime;
            this.txtLog.Location = new System.Drawing.Point(0, 76);
            this.txtLog.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(875, 585);
            this.txtLog.TabIndex = 2;
            // 
            // chkClearWhenNewFile
            // 
            this.chkClearWhenNewFile.AutoSize = true;
            this.chkClearWhenNewFile.Checked = true;
            this.chkClearWhenNewFile.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkClearWhenNewFile.Location = new System.Drawing.Point(180, 46);
            this.chkClearWhenNewFile.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.chkClearWhenNewFile.Name = "chkClearWhenNewFile";
            this.chkClearWhenNewFile.Size = new System.Drawing.Size(114, 19);
            this.chkClearWhenNewFile.TabIndex = 9;
            this.chkClearWhenNewFile.Text = "Clear on new file";
            this.chkClearWhenNewFile.UseVisualStyleBackColor = true;
            // 
            // chkPlayAlert
            // 
            this.chkPlayAlert.AutoSize = true;
            this.chkPlayAlert.Location = new System.Drawing.Point(9, 15);
            this.chkPlayAlert.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.chkPlayAlert.Name = "chkPlayAlert";
            this.chkPlayAlert.Size = new System.Drawing.Size(87, 19);
            this.chkPlayAlert.TabIndex = 10;
            this.chkPlayAlert.Text = "Enable alert";
            this.chkPlayAlert.UseVisualStyleBackColor = true;
            this.chkPlayAlert.CheckedChanged += new System.EventHandler(this.chkPlayAlert_CheckedChanged);
            // 
            // txtAlertCondition
            // 
            this.txtAlertCondition.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAlertCondition.Location = new System.Drawing.Point(200, 12);
            this.txtAlertCondition.Name = "txtAlertCondition";
            this.txtAlertCondition.Size = new System.Drawing.Size(571, 23);
            this.txtAlertCondition.TabIndex = 11;
            this.txtAlertCondition.Text = "exception";
            this.txtAlertCondition.TextChanged += new System.EventHandler(this.txtAlertCondition_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(104, 16);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 15);
            this.label2.TabIndex = 12;
            this.label2.Text = "Alert condition:";
            // 
            // chkAutoScroll
            // 
            this.chkAutoScroll.AutoSize = true;
            this.chkAutoScroll.Checked = true;
            this.chkAutoScroll.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoScroll.Location = new System.Drawing.Point(9, 46);
            this.chkAutoScroll.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.chkAutoScroll.Name = "chkAutoScroll";
            this.chkAutoScroll.Size = new System.Drawing.Size(85, 19);
            this.chkAutoScroll.TabIndex = 13;
            this.chkAutoScroll.Text = "Auto Scroll";
            this.chkAutoScroll.UseVisualStyleBackColor = true;
            this.chkAutoScroll.CheckedChanged += new System.EventHandler(this.chkAutoScroll_CheckedChanged);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.lstDirectories);
            this.splitContainer1.Panel1.Controls.Add(this.panel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.txtLog);
            this.splitContainer1.Panel2.Controls.Add(this.panel2);
            this.splitContainer1.Size = new System.Drawing.Size(1179, 661);
            this.splitContainer1.SplitterDistance = 300;
            this.splitContainer1.TabIndex = 14;
            // 
            // lstDirectories
            // 
            this.lstDirectories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstDirectories.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstDirectories.FormattingEnabled = true;
            this.lstDirectories.Location = new System.Drawing.Point(0, 76);
            this.lstDirectories.Name = "lstDirectories";
            this.lstDirectories.Size = new System.Drawing.Size(300, 585);
            this.lstDirectories.TabIndex = 1;
            this.lstDirectories.SelectedIndexChanged += new System.EventHandler(this.lstDirectories_SelectedIndexChanged);
            this.lstDirectories.MouseUp += new System.Windows.Forms.MouseEventHandler(this.lstDirectories_MouseUp);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnRefreshDirectories);
            this.panel1.Controls.Add(this.lblRootDirectory);
            this.panel1.Controls.Add(this.btnBrowserRootDirectory);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(5);
            this.panel1.Size = new System.Drawing.Size(300, 76);
            this.panel1.TabIndex = 0;
            // 
            // lblRootDirectory
            // 
            this.lblRootDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRootDirectory.Location = new System.Drawing.Point(8, 34);
            this.lblRootDirectory.Name = "lblRootDirectory";
            this.lblRootDirectory.Size = new System.Drawing.Size(284, 23);
            this.lblRootDirectory.TabIndex = 1;
            this.lblRootDirectory.Text = "(selecione um diretório)";
            // 
            // btnBrowserRootDirectory
            // 
            this.btnBrowserRootDirectory.Location = new System.Drawing.Point(8, 8);
            this.btnBrowserRootDirectory.Name = "btnBrowserRootDirectory";
            this.btnBrowserRootDirectory.Size = new System.Drawing.Size(75, 23);
            this.btnBrowserRootDirectory.TabIndex = 0;
            this.btnBrowserRootDirectory.Text = "Selecionar Diretório";
            this.btnBrowserRootDirectory.UseVisualStyleBackColor = true;
            this.btnBrowserRootDirectory.Click += new System.EventHandler(this.btnBrowserRootDirectory_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.chkClearWhenNewFile);
            this.panel2.Controls.Add(this.chkAutoScroll);
            this.panel2.Controls.Add(this.btnPauseContinue);
            this.panel2.Controls.Add(this.txtAlertCondition);
            this.panel2.Controls.Add(this.chkPlayAlert);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(5);
            this.panel2.Size = new System.Drawing.Size(875, 76);
            this.panel2.TabIndex = 3;
            // 
            // logReaderComponent1
            // 
            this.logReaderComponent1.LogChanged += new System.EventHandler<LogReader.LogChangedEventArgs>(this.LogReaderComponent1_LogChanged);
            this.logReaderComponent1.LogFileChanged += new System.EventHandler<LogReader.LogFileChangedEventArgs>(this.LogReaderComponent1_LogFileChanged);
            this.logReaderComponent1.AlertConditionOcurred += new System.EventHandler(this.logReaderComponent1_AlertConditionOcurred);
            // 
            // btnRefreshDirectories
            // 
            this.btnRefreshDirectories.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshDirectories.Location = new System.Drawing.Point(217, 8);
            this.btnRefreshDirectories.Name = "btnRefreshDirectories";
            this.btnRefreshDirectories.Size = new System.Drawing.Size(75, 23);
            this.btnRefreshDirectories.TabIndex = 2;
            this.btnRefreshDirectories.Text = "Atualizar";
            this.btnRefreshDirectories.UseVisualStyleBackColor = true;
            this.btnRefreshDirectories.Click += new System.EventHandler(this.btnRefreshDirectories_Click);
            // 
            // ctxMenuDirectories
            // 
            this.ctxMenuDirectories.Name = "ctxMenuDirectories";
            this.ctxMenuDirectories.Size = new System.Drawing.Size(61, 4);
            // 
            // tmrServiceStatus
            // 
            this.tmrServiceStatus.Interval = 3000;
            this.tmrServiceStatus.Tick += new System.EventHandler(this.TmrServiceStatus_Tick);
            // 
            // statusBar
            // 
            this.statusBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslOpenFolder,
            this.tslLogFilePath,
            this.tslSpring,
            this.tslServiceStatus,
            this.tslReadingStatus});
            this.statusBar.Location = new System.Drawing.Point(0, 639);
            this.statusBar.Name = "statusBar";
            this.statusBar.Size = new System.Drawing.Size(1179, 22);
            this.statusBar.TabIndex = 15;
            // 
            // tslOpenFolder
            // 
            this.tslOpenFolder.IsLink = true;
            this.tslOpenFolder.Name = "tslOpenFolder";
            this.tslOpenFolder.Size = new System.Drawing.Size(18, 17);
            this.tslOpenFolder.Text = "📂";
            this.tslOpenFolder.ToolTipText = "Abrir diretório de log";
            this.tslOpenFolder.Click += new System.EventHandler(this.tslOpenFolder_Click);
            // 
            // tslLogFilePath
            // 
            this.tslLogFilePath.Name = "tslLogFilePath";
            this.tslLogFilePath.Size = new System.Drawing.Size(0, 17);
            this.tslLogFilePath.Text = "";
            // 
            // tslSpring
            // 
            this.tslSpring.Name = "tslSpring";
            this.tslSpring.Size = new System.Drawing.Size(1144, 17);
            this.tslSpring.Spring = true;
            // 
            // tslServiceStatus
            // 
            this.tslServiceStatus.Name = "tslServiceStatus";
            this.tslServiceStatus.Size = new System.Drawing.Size(0, 17);
            this.tslServiceStatus.Text = "";
            // 
            // tslReadingStatus
            // 
            this.tslReadingStatus.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.tslReadingStatus.ForeColor = System.Drawing.Color.Gray;
            this.tslReadingStatus.Name = "tslReadingStatus";
            this.tslReadingStatus.Size = new System.Drawing.Size(15, 17);
            this.tslReadingStatus.Text = "●";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1179, 661);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.statusBar);
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "FormMain";
            this.Text = "Saipher - Log Reader";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain_FormClosing);
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.statusBar.ResumeLayout(false);
            this.statusBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnPauseContinue;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.CheckBox chkClearWhenNewFile;
        private System.Windows.Forms.CheckBox chkPlayAlert;
        private System.Windows.Forms.TextBox txtAlertCondition;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox chkAutoScroll;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ListBox lstDirectories;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblRootDirectory;
        private System.Windows.Forms.Button btnBrowserRootDirectory;
        private System.Windows.Forms.Panel panel2;
        private LogReaderComponent logReaderComponent1;
        private System.Windows.Forms.Button btnRefreshDirectories;
        private System.Windows.Forms.ContextMenuStrip ctxMenuDirectories;
        private System.Windows.Forms.Timer tmrServiceStatus;
        private System.Windows.Forms.StatusStrip statusBar;
        private System.Windows.Forms.ToolStripStatusLabel tslOpenFolder;
        private System.Windows.Forms.ToolStripStatusLabel tslLogFilePath;
        private System.Windows.Forms.ToolStripStatusLabel tslSpring;
        private System.Windows.Forms.ToolStripStatusLabel tslServiceStatus;
        private System.Windows.Forms.ToolStripStatusLabel tslReadingStatus;
    }
}
