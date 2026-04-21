namespace KickBlast_Judo
{
    partial class frmMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenu));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.athleteRegistrationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.competitionRegistrationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.athleteCompetitionAssignmentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.operationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mothlyPaymentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.monthlyPaymentSummeryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.systemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnAthleReg = new System.Windows.Forms.PictureBox();
            this.btnLogout = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAthleReg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLogout)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.operationToolStripMenuItem,
            this.systemToolStripMenuItem,
            this.reportToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1363, 36);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.athleteRegistrationToolStripMenuItem,
            this.competitionRegistrationToolStripMenuItem,
            this.athleteCompetitionAssignmentToolStripMenuItem});
            this.fileToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(129, 32);
            this.fileToolStripMenuItem.Text = "Registration";
            // 
            // athleteRegistrationToolStripMenuItem
            // 
            this.athleteRegistrationToolStripMenuItem.Name = "athleteRegistrationToolStripMenuItem";
            this.athleteRegistrationToolStripMenuItem.Size = new System.Drawing.Size(375, 32);
            this.athleteRegistrationToolStripMenuItem.Text = "Athlete Registration";
            this.athleteRegistrationToolStripMenuItem.Click += new System.EventHandler(this.athleteRegistrationToolStripMenuItem_Click);
            // 
            // competitionRegistrationToolStripMenuItem
            // 
            this.competitionRegistrationToolStripMenuItem.Name = "competitionRegistrationToolStripMenuItem";
            this.competitionRegistrationToolStripMenuItem.Size = new System.Drawing.Size(375, 32);
            this.competitionRegistrationToolStripMenuItem.Text = "Competition Registration";
            this.competitionRegistrationToolStripMenuItem.Click += new System.EventHandler(this.competitionRegistrationToolStripMenuItem_Click);
            // 
            // athleteCompetitionAssignmentToolStripMenuItem
            // 
            this.athleteCompetitionAssignmentToolStripMenuItem.Name = "athleteCompetitionAssignmentToolStripMenuItem";
            this.athleteCompetitionAssignmentToolStripMenuItem.Size = new System.Drawing.Size(375, 32);
            this.athleteCompetitionAssignmentToolStripMenuItem.Text = "Athlete Competition Assignment";
            this.athleteCompetitionAssignmentToolStripMenuItem.Click += new System.EventHandler(this.athleteCompetitionAssignmentToolStripMenuItem_Click);
            // 
            // operationToolStripMenuItem
            // 
            this.operationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mothlyPaymentToolStripMenuItem,
            this.monthlyPaymentSummeryToolStripMenuItem});
            this.operationToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.operationToolStripMenuItem.Name = "operationToolStripMenuItem";
            this.operationToolStripMenuItem.Size = new System.Drawing.Size(113, 32);
            this.operationToolStripMenuItem.Text = "Operation";
            // 
            // mothlyPaymentToolStripMenuItem
            // 
            this.mothlyPaymentToolStripMenuItem.Name = "mothlyPaymentToolStripMenuItem";
            this.mothlyPaymentToolStripMenuItem.Size = new System.Drawing.Size(340, 32);
            this.mothlyPaymentToolStripMenuItem.Text = " Mothly Payment Calculation";
            this.mothlyPaymentToolStripMenuItem.Click += new System.EventHandler(this.mothlyPaymentToolStripMenuItem_Click);
            // 
            // monthlyPaymentSummeryToolStripMenuItem
            // 
            this.monthlyPaymentSummeryToolStripMenuItem.Name = "monthlyPaymentSummeryToolStripMenuItem";
            this.monthlyPaymentSummeryToolStripMenuItem.Size = new System.Drawing.Size(340, 32);
            this.monthlyPaymentSummeryToolStripMenuItem.Text = "Monthly Payment Summery";
            this.monthlyPaymentSummeryToolStripMenuItem.Click += new System.EventHandler(this.monthlyPaymentSummeryToolStripMenuItem_Click);
            // 
            // systemToolStripMenuItem
            // 
            this.systemToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.logoutToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.systemToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.systemToolStripMenuItem.Name = "systemToolStripMenuItem";
            this.systemToolStripMenuItem.Size = new System.Drawing.Size(86, 32);
            this.systemToolStripMenuItem.Text = "System";
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(153, 32);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(153, 32);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // reportToolStripMenuItem
            // 
            this.reportToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reportToolStripMenuItem.Name = "reportToolStripMenuItem";
            this.reportToolStripMenuItem.Size = new System.Drawing.Size(83, 32);
            this.reportToolStripMenuItem.Text = "Report";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(394, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(562, 35);
            this.label1.TabIndex = 1;
            this.label1.Text = "Welcome to KickBlast Judo System, Admin";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::KickBlast_Judo.Properties.Resources.Hopstarter_Rounded_Square_Button_Delete_256;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(1325, 35);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(40, 34);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // btnAthleReg
            // 
            this.btnAthleReg.BackColor = System.Drawing.Color.Transparent;
            this.btnAthleReg.BackgroundImage = global::KickBlast_Judo.Properties.Resources.Custom_Icon_Design_Flatastic_4_Male_user_add_512;
            this.btnAthleReg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAthleReg.Location = new System.Drawing.Point(1281, 202);
            this.btnAthleReg.Name = "btnAthleReg";
            this.btnAthleReg.Size = new System.Drawing.Size(70, 75);
            this.btnAthleReg.TabIndex = 3;
            this.btnAthleReg.TabStop = false;
            this.btnAthleReg.Click += new System.EventHandler(this.btnAthleReg_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Transparent;
            this.btnLogout.BackgroundImage = global::KickBlast_Judo.Properties.Resources.Custom_Icon_Design_Pretty_Office_11_Logout_512;
            this.btnLogout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLogout.Location = new System.Drawing.Point(1264, 38);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(44, 31);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.TabStop = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::KickBlast_Judo.Properties.Resources.bg;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1363, 732);
            this.ControlBox = false;
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnAthleReg);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAthleReg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLogout)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem athleteRegistrationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem competitionRegistrationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem athleteCompetitionAssignmentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem operationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mothlyPaymentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem systemToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox btnAthleReg;
        private System.Windows.Forms.PictureBox btnLogout;
        private System.Windows.Forms.ToolStripMenuItem monthlyPaymentSummeryToolStripMenuItem;
    }
}