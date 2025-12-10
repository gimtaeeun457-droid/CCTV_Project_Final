namespace CCTV_Project_Final
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlLogin = new Panel();
            label3 = new Label();
            txtPW = new TextBox();
            txtID = new TextBox();
            label2 = new Label();
            label1 = new Label();
            btnLogin = new Button();
            pnlCCTV = new Panel();
            lblLoggedInUser = new Label();
            btnLogout = new Button();
            btnShowLogs = new Button();
            panel2 = new Panel();
            pictureBox2 = new PictureBox();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            pnlLogin.SuspendLayout();
            pnlCCTV.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnlLogin
            // 
            pnlLogin.BackColor = SystemColors.ControlDark;
            pnlLogin.Controls.Add(label3);
            pnlLogin.Controls.Add(txtPW);
            pnlLogin.Controls.Add(txtID);
            pnlLogin.Controls.Add(label2);
            pnlLogin.Controls.Add(label1);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Dock = DockStyle.Fill;
            pnlLogin.Location = new Point(0, 0);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(760, 399);
            pnlLogin.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(316, 49);
            label3.Name = "label3";
            label3.Size = new Size(77, 15);
            label3.TabIndex = 5;
            label3.Text = "CCTV 로그인";
            // 
            // txtPW
            // 
            txtPW.Location = new Point(349, 154);
            txtPW.Name = "txtPW";
            txtPW.PasswordChar = '＊';
            txtPW.Size = new Size(100, 23);
            txtPW.TabIndex = 4;
            // 
            // txtID
            // 
            txtID.Location = new Point(349, 109);
            txtID.Name = "txtID";
            txtID.Size = new Size(100, 23);
            txtID.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(268, 154);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 2;
            label2.Text = "비밀번호";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(268, 109);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 1;
            label1.Text = "아이디";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(316, 258);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(75, 23);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "로그인";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // pnlCCTV
            // 
            pnlCCTV.Controls.Add(lblLoggedInUser);
            pnlCCTV.Controls.Add(btnLogout);
            pnlCCTV.Controls.Add(btnShowLogs);
            pnlCCTV.Controls.Add(panel2);
            pnlCCTV.Controls.Add(panel1);
            pnlCCTV.Dock = DockStyle.Fill;
            pnlCCTV.Location = new Point(0, 0);
            pnlCCTV.Name = "pnlCCTV";
            pnlCCTV.Size = new Size(760, 399);
            pnlCCTV.TabIndex = 6;
            // 
            // lblLoggedInUser
            // 
            lblLoggedInUser.AutoSize = true;
            lblLoggedInUser.Location = new Point(32, 19);
            lblLoggedInUser.Name = "lblLoggedInUser";
            lblLoggedInUser.Size = new Size(12, 15);
            lblLoggedInUser.TabIndex = 4;
            lblLoggedInUser.Text = "-";
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(657, 354);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(75, 23);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "로그아웃";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnShowLogs
            // 
            btnShowLogs.Location = new Point(657, 45);
            btnShowLogs.Name = "btnShowLogs";
            btnShowLogs.Size = new Size(75, 23);
            btnShowLogs.TabIndex = 2;
            btnShowLogs.Text = "로그 조회";
            btnShowLogs.UseVisualStyleBackColor = true;
            btnShowLogs.Click += btnShowLogs_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightGreen;
            panel2.Controls.Add(pictureBox2);
            panel2.Location = new Point(349, 46);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(5);
            panel2.Size = new Size(302, 328);
            panel2.TabIndex = 1;
            // 
            // pictureBox2
            // 
            pictureBox2.Dock = DockStyle.Fill;
            pictureBox2.Location = new Point(5, 5);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(292, 318);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGreen;
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(27, 46);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5);
            panel1.Size = new Size(302, 328);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(5, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(292, 318);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 399);
            Controls.Add(pnlCCTV);
            Controls.Add(pnlLogin);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            pnlCCTV.ResumeLayout(false);
            pnlCCTV.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLogin;
        private Label label2;
        private Label label1;
        private Button btnLogin;
        private Label label3;
        private TextBox txtPW;
        private TextBox txtID;
        private Panel pnlCCTV;
        private Panel panel2;
        private Panel panel1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Button btnLogout;
        private Button btnShowLogs;
        private Label lblLoggedInUser;
    }
}
