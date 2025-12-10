namespace CCTV_Project_Final
{
    partial class LogForm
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
            dgvLogs = new DataGridView();
            picLog = new PictureBox();
            dtpStart = new DateTimePicker();
            dtpEnd = new DateTimePicker();
            label1 = new Label();
            btnSearch = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLogs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLog).BeginInit();
            SuspendLayout();
            // 
            // dgvLogs
            // 
            dgvLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLogs.Location = new Point(38, 41);
            dgvLogs.Name = "dgvLogs";
            dgvLogs.RowTemplate.Height = 25;
            dgvLogs.Size = new Size(296, 360);
            dgvLogs.TabIndex = 0;
            dgvLogs.CellClick += DgvLogs_CellClick;
            // 
            // picLog
            // 
            picLog.Location = new Point(352, 41);
            picLog.Name = "picLog";
            picLog.Size = new Size(243, 360);
            picLog.TabIndex = 1;
            picLog.TabStop = false;
            // 
            // dtpStart
            // 
            dtpStart.Location = new Point(66, 12);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(200, 23);
            dtpStart.TabIndex = 2;
            // 
            // dtpEnd
            // 
            dtpEnd.Location = new Point(337, 12);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(200, 23);
            dtpEnd.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(281, 18);
            label1.Name = "label1";
            label1.Size = new Size(15, 15);
            label1.TabIndex = 4;
            label1.Text = "~";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(614, 18);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "조회";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(648, 252);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 23);
            btnClose.TabIndex = 6;
            btnClose.Text = "창닫기";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // LogForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClose);
            Controls.Add(btnSearch);
            Controls.Add(label1);
            Controls.Add(dtpEnd);
            Controls.Add(dtpStart);
            Controls.Add(picLog);
            Controls.Add(dgvLogs);
            Name = "LogForm";
            Text = "LogForm";
            ((System.ComponentModel.ISupportInitialize)dgvLogs).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLog).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvLogs;
        private PictureBox picLog;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private Label label1;
        private Button btnSearch;
        private Button btnClose;
    }
}