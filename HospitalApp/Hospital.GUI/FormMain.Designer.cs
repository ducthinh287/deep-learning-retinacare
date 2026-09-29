namespace Hospital.GUI
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitContainerMain;
        
        // Left Panel (Patients)
        private System.Windows.Forms.Panel pnlLeftTop;
        private System.Windows.Forms.Label lblTitlePatients;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvPatients;

        // Right Panel (AI Exam)
        private System.Windows.Forms.Panel pnlRightTop;
        private System.Windows.Forms.Label lblTitleExam;
        private System.Windows.Forms.Label lblPatientInfo;
        
        private System.Windows.Forms.Panel pnlRightMiddle;
        private System.Windows.Forms.PictureBox picEye;
        private System.Windows.Forms.Button btnChooseImage;
        private System.Windows.Forms.Button btnAnalyze;
        
        private System.Windows.Forms.Panel pnlResultDetails;
        private System.Windows.Forms.Label lblResultHeader;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblConfidence;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtDoctorNotes;
        private System.Windows.Forms.Button btnSave;

        private System.Windows.Forms.Panel pnlRightBottom;
        private System.Windows.Forms.Label lblHistoryTitle;
        private System.Windows.Forms.DataGridView dgvHistory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.pnlLeftTop = new System.Windows.Forms.Panel();
            this.lblTitlePatients = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvPatients = new System.Windows.Forms.DataGridView();
            
            this.pnlRightTop = new System.Windows.Forms.Panel();
            this.lblTitleExam = new System.Windows.Forms.Label();
            this.lblPatientInfo = new System.Windows.Forms.Label();

            this.pnlRightMiddle = new System.Windows.Forms.Panel();
            this.picEye = new System.Windows.Forms.PictureBox();
            this.btnChooseImage = new System.Windows.Forms.Button();
            this.btnAnalyze = new System.Windows.Forms.Button();
            
            this.pnlResultDetails = new System.Windows.Forms.Panel();
            this.lblResultHeader = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblConfidence = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtDoctorNotes = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();

            this.pnlRightBottom = new System.Windows.Forms.Panel();
            this.lblHistoryTitle = new System.Windows.Forms.Label();
            this.dgvHistory = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            this.pnlLeftTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).BeginInit();
            this.pnlRightTop.SuspendLayout();
            this.pnlRightMiddle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picEye)).BeginInit();
            this.pnlResultDetails.SuspendLayout();
            this.pnlRightBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();

            // 
            // splitContainerMain
            // 
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(0, 0);
            this.splitContainerMain.Name = "splitContainerMain";
            this.splitContainerMain.SplitterDistance = 450;
            this.splitContainerMain.SplitterWidth = 6;
            this.splitContainerMain.TabIndex = 0;

            // 
            // Panel 1 (Left: Patients)
            // 
            this.splitContainerMain.Panel1.Controls.Add(this.dgvPatients);
            this.splitContainerMain.Panel1.Controls.Add(this.pnlLeftTop);
            this.splitContainerMain.Panel1.Padding = new System.Windows.Forms.Padding(12);

            // pnlLeftTop
            this.pnlLeftTop.Controls.Add(this.btnRefresh);
            this.pnlLeftTop.Controls.Add(this.lblTitlePatients);
            this.pnlLeftTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLeftTop.Location = new System.Drawing.Point(12, 12);
            this.pnlLeftTop.Name = "pnlLeftTop";
            this.pnlLeftTop.Size = new System.Drawing.Size(426, 45);
            this.pnlLeftTop.TabIndex = 0;

            // lblTitlePatients
            this.lblTitlePatients.AutoSize = true;
            this.lblTitlePatients.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitlePatients.Location = new System.Drawing.Point(4, 10);
            this.lblTitlePatients.Name = "lblTitlePatients";
            this.lblTitlePatients.Text = "DANH SACH BENH NHAN";

            // btnRefresh
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Location = new System.Drawing.Point(326, 6);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(96, 32);
            this.btnRefresh.Text = "Lam moi";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // dgvPatients
            this.dgvPatients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPatients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPatients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPatients.Location = new System.Drawing.Point(12, 57);
            this.dgvPatients.MultiSelect = false;
            this.dgvPatients.Name = "dgvPatients";
            this.dgvPatients.ReadOnly = true;
            this.dgvPatients.RowTemplate.Height = 26;
            this.dgvPatients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPatients.Size = new System.Drawing.Size(426, 651);
            this.dgvPatients.TabIndex = 1;
            this.dgvPatients.SelectionChanged += new System.EventHandler(this.dgvPatients_SelectionChanged);

            // 
            // Panel 2 (Right: AI Exam)
            // 
            this.splitContainerMain.Panel2.Controls.Add(this.pnlRightBottom);
            this.splitContainerMain.Panel2.Controls.Add(this.pnlRightMiddle);
            this.splitContainerMain.Panel2.Controls.Add(this.pnlRightTop);
            this.splitContainerMain.Panel2.Padding = new System.Windows.Forms.Padding(12);

            // pnlRightTop
            this.pnlRightTop.Controls.Add(this.lblTitleExam);
            this.pnlRightTop.Controls.Add(this.lblPatientInfo);
            this.pnlRightTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRightTop.Location = new System.Drawing.Point(12, 12);
            this.pnlRightTop.Name = "pnlRightTop";
            this.pnlRightTop.Size = new System.Drawing.Size(696, 65);
            this.pnlRightTop.TabIndex = 0;

            // lblTitleExam
            this.lblTitleExam.AutoSize = true;
            this.lblTitleExam.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitleExam.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTitleExam.Location = new System.Drawing.Point(4, 5);
            this.lblTitleExam.Name = "lblTitleExam";
            this.lblTitleExam.Text = "HO TRO CHAN DOAN VONG MAC TIEU DUONG (AI CDSS)";

            // lblPatientInfo
            this.lblPatientInfo.AutoSize = true;
            this.lblPatientInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblPatientInfo.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblPatientInfo.Location = new System.Drawing.Point(5, 34);
            this.lblPatientInfo.Name = "lblPatientInfo";
            this.lblPatientInfo.Text = "Vui long chon mot benh nhan de bat dau";

            // pnlRightMiddle
            this.pnlRightMiddle.Controls.Add(this.picEye);
            this.pnlRightMiddle.Controls.Add(this.btnChooseImage);
            this.pnlRightMiddle.Controls.Add(this.btnAnalyze);
            this.pnlRightMiddle.Controls.Add(this.pnlResultDetails);
            this.pnlRightMiddle.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRightMiddle.Location = new System.Drawing.Point(12, 77);
            this.pnlRightMiddle.Name = "pnlRightMiddle";
            this.pnlRightMiddle.Size = new System.Drawing.Size(696, 320);
            this.pnlRightMiddle.TabIndex = 1;

            // picEye
            this.picEye.BackColor = System.Drawing.Color.Black;
            this.picEye.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picEye.Location = new System.Drawing.Point(8, 8);
            this.picEye.Name = "picEye";
            this.picEye.Size = new System.Drawing.Size(260, 250);
            this.picEye.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // btnChooseImage
            this.btnChooseImage.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnChooseImage.Location = new System.Drawing.Point(8, 266);
            this.btnChooseImage.Name = "btnChooseImage";
            this.btnChooseImage.Size = new System.Drawing.Size(125, 38);
            this.btnChooseImage.Text = "Chon anh...";
            this.btnChooseImage.UseVisualStyleBackColor = true;
            this.btnChooseImage.Click += new System.EventHandler(this.btnChooseImage_Click);

            // btnAnalyze
            this.btnAnalyze.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnAnalyze.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAnalyze.ForeColor = System.Drawing.Color.White;
            this.btnAnalyze.Location = new System.Drawing.Point(140, 266);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new System.Drawing.Size(128, 38);
            this.btnAnalyze.Text = "Phan tich AI";
            this.btnAnalyze.UseVisualStyleBackColor = false;
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);

            // pnlResultDetails
            this.pnlResultDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlResultDetails.Controls.Add(this.lblResultHeader);
            this.pnlResultDetails.Controls.Add(this.lblResult);
            this.pnlResultDetails.Controls.Add(this.lblConfidence);
            this.pnlResultDetails.Controls.Add(this.lblNotes);
            this.pnlResultDetails.Controls.Add(this.txtDoctorNotes);
            this.pnlResultDetails.Controls.Add(this.btnSave);
            this.pnlResultDetails.Location = new System.Drawing.Point(280, 8);
            this.pnlResultDetails.Name = "pnlResultDetails";
            this.pnlResultDetails.Size = new System.Drawing.Size(410, 300);

            // lblResultHeader
            this.lblResultHeader.AutoSize = true;
            this.lblResultHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblResultHeader.ForeColor = System.Drawing.Color.DimGray;
            this.lblResultHeader.Location = new System.Drawing.Point(5, 5);
            this.lblResultHeader.Name = "lblResultHeader";
            this.lblResultHeader.Text = "Ket qua chan doan tu Model:";

            // lblResult
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblResult.ForeColor = System.Drawing.Color.Gray;
            this.lblResult.Location = new System.Drawing.Point(5, 28);
            this.lblResult.Name = "lblResult";
            this.lblResult.Text = "Chua phan tich";

            // lblConfidence
            this.lblConfidence.AutoSize = true;
            this.lblConfidence.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblConfidence.ForeColor = System.Drawing.Color.DimGray;
            this.lblConfidence.Location = new System.Drawing.Point(5, 60);
            this.lblConfidence.Name = "lblConfidence";
            this.lblConfidence.Text = "Chon anh va bam 'Phan tich AI'";

            // lblNotes
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNotes.Location = new System.Drawing.Point(5, 95);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Text = "Ghi chu / Ket luan cua Bac si:";

            // txtDoctorNotes
            this.txtDoctorNotes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDoctorNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDoctorNotes.Location = new System.Drawing.Point(8, 120);
            this.txtDoctorNotes.Multiline = true;
            this.txtDoctorNotes.Name = "txtDoctorNotes";
            this.txtDoctorNotes.Size = new System.Drawing.Size(395, 110);

            // btnSave
            this.btnSave.BackColor = System.Drawing.Color.SeaGreen;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(8, 240);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(180, 40);
            this.btnSave.Text = "Luu ho so kham";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // pnlRightBottom
            this.pnlRightBottom.Controls.Add(this.dgvHistory);
            this.pnlRightBottom.Controls.Add(this.lblHistoryTitle);
            this.pnlRightBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightBottom.Location = new System.Drawing.Point(12, 397);
            this.pnlRightBottom.Name = "pnlRightBottom";
            this.pnlRightBottom.Size = new System.Drawing.Size(696, 311);
            this.pnlRightBottom.TabIndex = 2;

            // lblHistoryTitle
            this.lblHistoryTitle.AutoSize = true;
            this.lblHistoryTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHistoryTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblHistoryTitle.Location = new System.Drawing.Point(0, 0);
            this.lblHistoryTitle.Name = "lblHistoryTitle";
            this.lblHistoryTitle.Padding = new System.Windows.Forms.Padding(0, 10, 0, 8);
            this.lblHistoryTitle.Text = "LICH SU CAC LAN KHAM CUA BENH NHAN";

            // dgvHistory
            this.dgvHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistory.Location = new System.Drawing.Point(0, 37);
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowTemplate.Height = 26;
            this.dgvHistory.Size = new System.Drawing.Size(696, 274);
            this.dgvHistory.TabIndex = 1;

            // FormMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Controls.Add(this.splitContainerMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "He thong Ho tro Chan doan Vong mac Tieu duong - Hospital Eye Care (AI CDSS)";
            this.Load += new System.EventHandler(this.FormMain_Load);

            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            this.pnlLeftTop.ResumeLayout(false);
            this.pnlLeftTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).EndInit();
            this.pnlRightTop.ResumeLayout(false);
            this.pnlRightTop.PerformLayout();
            this.pnlRightMiddle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picEye)).EndInit();
            this.pnlResultDetails.ResumeLayout(false);
            this.pnlResultDetails.PerformLayout();
            this.pnlRightBottom.ResumeLayout(false);
            this.pnlRightBottom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
