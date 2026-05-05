namespace TerminalService
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.panelLeft = new System.Windows.Forms.Panel();
            this.listViewIPChannel = new System.Windows.Forms.ListView();
            this.ColumnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ColumnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panelPTZ = new System.Windows.Forms.Panel();
            this.label21 = new System.Windows.Forms.Label();
            this.comboBoxSpeed = new System.Windows.Forms.ComboBox();
            this.btnZoomOut = new System.Windows.Forms.Button();
            this.btnZoomIn = new System.Windows.Forms.Button();
            this.pictureBoxCenter = new System.Windows.Forms.PictureBox();
            this.pictureBoxRight = new System.Windows.Forms.PictureBox();
            this.pictureBoxDown = new System.Windows.Forms.PictureBox();
            this.pictureBoxLeft = new System.Windows.Forms.PictureBox();
            this.pictureBoxUp = new System.Windows.Forms.PictureBox();
            this.panelMid = new System.Windows.Forms.Panel();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnBMP = new System.Windows.Forms.Button();
            this.btnRecord = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnWindow16 = new System.Windows.Forms.Button();
            this.btnWindow9 = new System.Windows.Forms.Button();
            this.btnWindow4 = new System.Windows.Forms.Button();
            this.btnWindow1 = new System.Windows.Forms.Button();
            this.panelVideo = new System.Windows.Forms.Panel();
            this.btnHide = new System.Windows.Forms.Button();
            this.panelLeft.SuspendLayout();
            this.panelPTZ.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCenter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxUp)).BeginInit();
            this.panelMid.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelLeft
            // 
            this.panelLeft.Controls.Add(this.listViewIPChannel);
            this.panelLeft.Controls.Add(this.panelPTZ);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(283, 729);
            this.panelLeft.TabIndex = 78;
            // 
            // listViewIPChannel
            // 
            this.listViewIPChannel.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ColumnHeader1,
            this.ColumnHeader2});
            this.listViewIPChannel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewIPChannel.FullRowSelect = true;
            this.listViewIPChannel.GridLines = true;
            this.listViewIPChannel.Location = new System.Drawing.Point(0, 329);
            this.listViewIPChannel.MultiSelect = false;
            this.listViewIPChannel.Name = "listViewIPChannel";
            this.listViewIPChannel.Size = new System.Drawing.Size(283, 400);
            this.listViewIPChannel.TabIndex = 80;
            this.listViewIPChannel.UseCompatibleStateImageBehavior = false;
            this.listViewIPChannel.View = System.Windows.Forms.View.Details;
            this.listViewIPChannel.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.listViewIPChannel_ItemSelectionChanged);
            this.listViewIPChannel.MouseClick += new System.Windows.Forms.MouseEventHandler(this.listViewIPChannel_MouseClick);
            // 
            // ColumnHeader1
            // 
            this.ColumnHeader1.Text = "通道";
            this.ColumnHeader1.Width = 184;
            // 
            // ColumnHeader2
            // 
            this.ColumnHeader2.Text = "状态";
            this.ColumnHeader2.Width = 100;
            // 
            // panelPTZ
            // 
            this.panelPTZ.Controls.Add(this.label21);
            this.panelPTZ.Controls.Add(this.comboBoxSpeed);
            this.panelPTZ.Controls.Add(this.btnZoomOut);
            this.panelPTZ.Controls.Add(this.btnZoomIn);
            this.panelPTZ.Controls.Add(this.pictureBoxCenter);
            this.panelPTZ.Controls.Add(this.pictureBoxRight);
            this.panelPTZ.Controls.Add(this.pictureBoxDown);
            this.panelPTZ.Controls.Add(this.pictureBoxLeft);
            this.panelPTZ.Controls.Add(this.pictureBoxUp);
            this.panelPTZ.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelPTZ.Location = new System.Drawing.Point(0, 0);
            this.panelPTZ.Name = "panelPTZ";
            this.panelPTZ.Size = new System.Drawing.Size(283, 329);
            this.panelPTZ.TabIndex = 79;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label21.Location = new System.Drawing.Point(39, 233);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(104, 19);
            this.label21.TabIndex = 30;
            this.label21.Text = "云台速度：";
            // 
            // comboBoxSpeed
            // 
            this.comboBoxSpeed.Enabled = false;
            this.comboBoxSpeed.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBoxSpeed.FormattingEnabled = true;
            this.comboBoxSpeed.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7"});
            this.comboBoxSpeed.Location = new System.Drawing.Point(148, 230);
            this.comboBoxSpeed.Name = "comboBoxSpeed";
            this.comboBoxSpeed.Size = new System.Drawing.Size(83, 27);
            this.comboBoxSpeed.TabIndex = 29;
            // 
            // btnZoomOut
            // 
            this.btnZoomOut.Enabled = false;
            this.btnZoomOut.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnZoomOut.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnZoomOut.ImageKey = "zoomOut.png";
            this.btnZoomOut.Location = new System.Drawing.Point(149, 279);
            this.btnZoomOut.Name = "btnZoomOut";
            this.btnZoomOut.Size = new System.Drawing.Size(112, 41);
            this.btnZoomOut.TabIndex = 28;
            this.btnZoomOut.Text = "缩小";
            this.btnZoomOut.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnZoomOut.UseVisualStyleBackColor = true;
            this.btnZoomOut.Click += new System.EventHandler(this.btnZoomOut_Click);
            // 
            // btnZoomIn
            // 
            this.btnZoomIn.Enabled = false;
            this.btnZoomIn.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnZoomIn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnZoomIn.ImageKey = "zoomIn.png";
            this.btnZoomIn.Location = new System.Drawing.Point(18, 279);
            this.btnZoomIn.Name = "btnZoomIn";
            this.btnZoomIn.Size = new System.Drawing.Size(111, 41);
            this.btnZoomIn.TabIndex = 27;
            this.btnZoomIn.Text = "放大";
            this.btnZoomIn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnZoomIn.UseVisualStyleBackColor = true;
            this.btnZoomIn.Click += new System.EventHandler(this.btnZoomIn_Click);
            // 
            // pictureBoxCenter
            // 
            this.pictureBoxCenter.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxCenter.Image")));
            this.pictureBoxCenter.Location = new System.Drawing.Point(83, 64);
            this.pictureBoxCenter.Name = "pictureBoxCenter";
            this.pictureBoxCenter.Size = new System.Drawing.Size(90, 90);
            this.pictureBoxCenter.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxCenter.TabIndex = 26;
            this.pictureBoxCenter.TabStop = false;
            this.pictureBoxCenter.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBoxCenter_MouseDown);
            this.pictureBoxCenter.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBoxCenter_MouseUp);
            // 
            // pictureBoxRight
            // 
            this.pictureBoxRight.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxRight.Image")));
            this.pictureBoxRight.Location = new System.Drawing.Point(179, 64);
            this.pictureBoxRight.Name = "pictureBoxRight";
            this.pictureBoxRight.Size = new System.Drawing.Size(50, 90);
            this.pictureBoxRight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxRight.TabIndex = 25;
            this.pictureBoxRight.TabStop = false;
            this.pictureBoxRight.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBoxRight_MouseDown);
            this.pictureBoxRight.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBoxRight_MouseUp);
            // 
            // pictureBoxDown
            // 
            this.pictureBoxDown.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxDown.Image")));
            this.pictureBoxDown.Location = new System.Drawing.Point(83, 160);
            this.pictureBoxDown.Name = "pictureBoxDown";
            this.pictureBoxDown.Size = new System.Drawing.Size(90, 50);
            this.pictureBoxDown.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxDown.TabIndex = 24;
            this.pictureBoxDown.TabStop = false;
            this.pictureBoxDown.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBoxDown_MouseDown);
            this.pictureBoxDown.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBoxDown_MouseUp);
            // 
            // pictureBoxLeft
            // 
            this.pictureBoxLeft.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxLeft.Image")));
            this.pictureBoxLeft.Location = new System.Drawing.Point(27, 64);
            this.pictureBoxLeft.Name = "pictureBoxLeft";
            this.pictureBoxLeft.Size = new System.Drawing.Size(50, 90);
            this.pictureBoxLeft.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxLeft.TabIndex = 23;
            this.pictureBoxLeft.TabStop = false;
            this.pictureBoxLeft.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBoxLeft_MouseDown);
            this.pictureBoxLeft.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBoxLeft_MouseUp);
            // 
            // pictureBoxUp
            // 
            this.pictureBoxUp.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxUp.Image")));
            this.pictureBoxUp.Location = new System.Drawing.Point(83, 8);
            this.pictureBoxUp.Name = "pictureBoxUp";
            this.pictureBoxUp.Size = new System.Drawing.Size(90, 50);
            this.pictureBoxUp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxUp.TabIndex = 22;
            this.pictureBoxUp.TabStop = false;
            this.pictureBoxUp.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBoxUp_MouseDown);
            this.pictureBoxUp.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBoxUp_MouseUp);
            // 
            // panelMid
            // 
            this.panelMid.Controls.Add(this.btnHide);
            this.panelMid.Controls.Add(this.btnExit);
            this.panelMid.Controls.Add(this.btnBMP);
            this.panelMid.Controls.Add(this.btnRecord);
            this.panelMid.Controls.Add(this.btnHistory);
            this.panelMid.Controls.Add(this.btnRefresh);
            this.panelMid.Controls.Add(this.btnWindow16);
            this.panelMid.Controls.Add(this.btnWindow9);
            this.panelMid.Controls.Add(this.btnWindow4);
            this.panelMid.Controls.Add(this.btnWindow1);
            this.panelMid.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMid.Location = new System.Drawing.Point(283, 0);
            this.panelMid.Name = "panelMid";
            this.panelMid.Size = new System.Drawing.Size(106, 729);
            this.panelMid.TabIndex = 82;
            // 
            // btnExit
            // 
            this.btnExit.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnExit.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExit.Image = ((System.Drawing.Image)(resources.GetObject("btnExit.Image")));
            this.btnExit.Location = new System.Drawing.Point(0, 639);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(106, 90);
            this.btnExit.TabIndex = 77;
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnBMP
            // 
            this.btnBMP.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnBMP.Image = ((System.Drawing.Image)(resources.GetObject("btnBMP.Image")));
            this.btnBMP.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBMP.Location = new System.Drawing.Point(17, 492);
            this.btnBMP.Name = "btnBMP";
            this.btnBMP.Size = new System.Drawing.Size(72, 56);
            this.btnBMP.TabIndex = 76;
            this.btnBMP.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnBMP.UseVisualStyleBackColor = true;
            this.btnBMP.Click += new System.EventHandler(this.btnBMP_Click);
            // 
            // btnRecord
            // 
            this.btnRecord.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRecord.Image = ((System.Drawing.Image)(resources.GetObject("btnRecord.Image")));
            this.btnRecord.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRecord.Location = new System.Drawing.Point(17, 430);
            this.btnRecord.Name = "btnRecord";
            this.btnRecord.Size = new System.Drawing.Size(72, 56);
            this.btnRecord.TabIndex = 75;
            this.btnRecord.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRecord.UseVisualStyleBackColor = true;
            this.btnRecord.Click += new System.EventHandler(this.btnRecord_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnHistory.Image = ((System.Drawing.Image)(resources.GetObject("btnHistory.Image")));
            this.btnHistory.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHistory.Location = new System.Drawing.Point(17, 368);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(72, 56);
            this.btnHistory.TabIndex = 74;
            this.btnHistory.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnHistory.UseVisualStyleBackColor = true;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRefresh.Image = ((System.Drawing.Image)(resources.GetObject("btnRefresh.Image")));
            this.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRefresh.Location = new System.Drawing.Point(17, 306);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(72, 56);
            this.btnRefresh.TabIndex = 54;
            this.btnRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnWindow16
            // 
            this.btnWindow16.Location = new System.Drawing.Point(17, 230);
            this.btnWindow16.Name = "btnWindow16";
            this.btnWindow16.Size = new System.Drawing.Size(72, 56);
            this.btnWindow16.TabIndex = 3;
            this.btnWindow16.Text = "16分窗口";
            this.btnWindow16.UseVisualStyleBackColor = true;
            this.btnWindow16.Click += new System.EventHandler(this.btnWindow16_Click);
            // 
            // btnWindow9
            // 
            this.btnWindow9.Location = new System.Drawing.Point(17, 154);
            this.btnWindow9.Name = "btnWindow9";
            this.btnWindow9.Size = new System.Drawing.Size(72, 56);
            this.btnWindow9.TabIndex = 2;
            this.btnWindow9.Text = "9分窗口";
            this.btnWindow9.UseVisualStyleBackColor = true;
            this.btnWindow9.Click += new System.EventHandler(this.btnWindow9_Click);
            // 
            // btnWindow4
            // 
            this.btnWindow4.Location = new System.Drawing.Point(17, 83);
            this.btnWindow4.Name = "btnWindow4";
            this.btnWindow4.Size = new System.Drawing.Size(72, 56);
            this.btnWindow4.TabIndex = 1;
            this.btnWindow4.Text = "4分窗口";
            this.btnWindow4.UseVisualStyleBackColor = true;
            this.btnWindow4.Click += new System.EventHandler(this.btnWindow4_Click);
            // 
            // btnWindow1
            // 
            this.btnWindow1.Location = new System.Drawing.Point(17, 12);
            this.btnWindow1.Name = "btnWindow1";
            this.btnWindow1.Size = new System.Drawing.Size(72, 56);
            this.btnWindow1.TabIndex = 0;
            this.btnWindow1.Text = "1分窗口";
            this.btnWindow1.UseVisualStyleBackColor = true;
            this.btnWindow1.Click += new System.EventHandler(this.btnWindow1_Click);
            // 
            // panelVideo
            // 
            this.panelVideo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelVideo.Location = new System.Drawing.Point(389, 0);
            this.panelVideo.Name = "panelVideo";
            this.panelVideo.Size = new System.Drawing.Size(1053, 729);
            this.panelVideo.TabIndex = 83;
            // 
            // btnHide
            // 
            this.btnHide.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnHide.Image = ((System.Drawing.Image)(resources.GetObject("btnHide.Image")));
            this.btnHide.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHide.Location = new System.Drawing.Point(17, 554);
            this.btnHide.Name = "btnHide";
            this.btnHide.Size = new System.Drawing.Size(72, 56);
            this.btnHide.TabIndex = 78;
            this.btnHide.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnHide.UseVisualStyleBackColor = true;
            this.btnHide.Click += new System.EventHandler(this.btnHide_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1442, 729);
            this.Controls.Add(this.panelVideo);
            this.Controls.Add(this.panelMid);
            this.Controls.Add(this.panelLeft);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "视频监控中心";
            this.MaximumSizeChanged += new System.EventHandler(this.MainForm_MaximumSizeChanged);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.SizeChanged += new System.EventHandler(this.MainForm_SizeChanged);
            this.panelLeft.ResumeLayout(false);
            this.panelPTZ.ResumeLayout(false);
            this.panelPTZ.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCenter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxUp)).EndInit();
            this.panelMid.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.ColumnHeader ColumnHeader1;
        private System.Windows.Forms.ColumnHeader ColumnHeader2;
        private System.Windows.Forms.Panel panelPTZ;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.ComboBox comboBoxSpeed;
        private System.Windows.Forms.Button btnZoomOut;
        private System.Windows.Forms.Button btnZoomIn;
        private System.Windows.Forms.PictureBox pictureBoxCenter;
        private System.Windows.Forms.PictureBox pictureBoxRight;
        private System.Windows.Forms.PictureBox pictureBoxDown;
        private System.Windows.Forms.PictureBox pictureBoxLeft;
        private System.Windows.Forms.PictureBox pictureBoxUp;
        private System.Windows.Forms.Panel panelMid;
        private System.Windows.Forms.Panel panelVideo;
        private System.Windows.Forms.Button btnWindow16;
        private System.Windows.Forms.Button btnWindow9;
        private System.Windows.Forms.Button btnWindow4;
        private System.Windows.Forms.Button btnWindow1;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnBMP;
        private System.Windows.Forms.Button btnRecord;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnRefresh;
        public System.Windows.Forms.ListView listViewIPChannel;
        private System.Windows.Forms.Button btnHide;
    }
}