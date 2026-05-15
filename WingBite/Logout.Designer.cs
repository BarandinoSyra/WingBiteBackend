namespace WingBite
{
    partial class Logout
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
            this.lblUserLogout = new System.Windows.Forms.Label();
            this.picboxUser = new System.Windows.Forms.PictureBox();
            this.lblConfirmationLogout = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblCurrentUserName = new System.Windows.Forms.Label();
            this.lblLoginTime = new System.Windows.Forms.Label();
            this.lblLoggedinSince = new System.Windows.Forms.Label();
            this.lblCurrentUser = new System.Windows.Forms.Label();
            this.lblEndSession = new System.Windows.Forms.Label();
            this.lblSignInAgain = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picboxUser)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUserLogout
            // 
            this.lblUserLogout.AutoSize = true;
            this.lblUserLogout.Font = new System.Drawing.Font("Stencil", 19F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(79)))));
            this.lblUserLogout.Location = new System.Drawing.Point(285, 38);
            this.lblUserLogout.Name = "lblUserLogout";
            this.lblUserLogout.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblUserLogout.Size = new System.Drawing.Size(182, 31);
            this.lblUserLogout.TabIndex = 21;
            this.lblUserLogout.Text = "USER LOGOUT";
            // 
            // picboxUser
            // 
            this.picboxUser.Image = global::WingBite.Properties.Resources.user__1_1;
            this.picboxUser.Location = new System.Drawing.Point(319, 81);
            this.picboxUser.Name = "picboxUser";
            this.picboxUser.Size = new System.Drawing.Size(120, 106);
            this.picboxUser.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picboxUser.TabIndex = 22;
            this.picboxUser.TabStop = false;
            // 
            // lblConfirmationLogout
            // 
            this.lblConfirmationLogout.AutoSize = true;
            this.lblConfirmationLogout.Font = new System.Drawing.Font("Book Antiqua", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmationLogout.ForeColor = System.Drawing.Color.Red;
            this.lblConfirmationLogout.Location = new System.Drawing.Point(265, 224);
            this.lblConfirmationLogout.Name = "lblConfirmationLogout";
            this.lblConfirmationLogout.Size = new System.Drawing.Size(237, 19);
            this.lblConfirmationLogout.TabIndex = 28;
            this.lblConfirmationLogout.Text = "Are you sure you want to logout?";
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Maroon;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.Black;
            this.btnLogout.Location = new System.Drawing.Point(532, 436);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(96, 35);
            this.btnLogout.TabIndex = 29;
            this.btnLogout.Text = "Yes, Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.Location = new System.Drawing.Point(164, 427);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(96, 35);
            this.btnCancel.TabIndex = 30;
            this.btnCancel.Text = "No, cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblCurrentUserName
            // 
            this.lblCurrentUserName.AutoSize = true;
            this.lblCurrentUserName.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentUserName.Location = new System.Drawing.Point(379, 267);
            this.lblCurrentUserName.Name = "lblCurrentUserName";
            this.lblCurrentUserName.Size = new System.Drawing.Size(119, 18);
            this.lblCurrentUserName.TabIndex = 31;
            this.lblCurrentUserName.Text = "CurrentUserName";
            // 
            // lblLoginTime
            // 
            this.lblLoginTime.AutoSize = true;
            this.lblLoginTime.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoginTime.Location = new System.Drawing.Point(379, 289);
            this.lblLoginTime.Name = "lblLoginTime";
            this.lblLoginTime.Size = new System.Drawing.Size(74, 18);
            this.lblLoginTime.TabIndex = 32;
            this.lblLoginTime.Text = "LoginTime";
            // 
            // lblLoggedinSince
            // 
            this.lblLoggedinSince.AutoSize = true;
            this.lblLoggedinSince.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoggedinSince.Location = new System.Drawing.Point(262, 289);
            this.lblLoggedinSince.Name = "lblLoggedinSince";
            this.lblLoggedinSince.Size = new System.Drawing.Size(104, 18);
            this.lblLoggedinSince.TabIndex = 33;
            this.lblLoggedinSince.Text = "Logged in since:";
            // 
            // lblCurrentUser
            // 
            this.lblCurrentUser.AutoSize = true;
            this.lblCurrentUser.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentUser.Location = new System.Drawing.Point(262, 267);
            this.lblCurrentUser.Name = "lblCurrentUser";
            this.lblCurrentUser.Size = new System.Drawing.Size(88, 18);
            this.lblCurrentUser.TabIndex = 34;
            this.lblCurrentUser.Text = "Current User:";
            // 
            // lblEndSession
            // 
            this.lblEndSession.AutoSize = true;
            this.lblEndSession.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndSession.Location = new System.Drawing.Point(225, 330);
            this.lblEndSession.Name = "lblEndSession";
            this.lblEndSession.Size = new System.Drawing.Size(213, 18);
            this.lblEndSession.TabIndex = 35;
            this.lblEndSession.Text = "This will end your current session.";
            // 
            // lblSignInAgain
            // 
            this.lblSignInAgain.AutoSize = true;
            this.lblSignInAgain.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSignInAgain.Location = new System.Drawing.Point(225, 359);
            this.lblSignInAgain.Name = "lblSignInAgain";
            this.lblSignInAgain.Size = new System.Drawing.Size(349, 18);
            this.lblSignInAgain.TabIndex = 36;
            this.lblSignInAgain.Text = "You will need to login again to continue using the system.";
            // 
            // Logout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(237)))), ((int)(((byte)(221)))));
            this.ClientSize = new System.Drawing.Size(800, 550);
            this.Controls.Add(this.lblSignInAgain);
            this.Controls.Add(this.lblEndSession);
            this.Controls.Add(this.lblCurrentUser);
            this.Controls.Add(this.lblLoggedinSince);
            this.Controls.Add(this.lblLoginTime);
            this.Controls.Add(this.lblCurrentUserName);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblConfirmationLogout);
            this.Controls.Add(this.picboxUser);
            this.Controls.Add(this.lblUserLogout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Logout";
            this.Text = "Logout";
            ((System.ComponentModel.ISupportInitialize)(this.picboxUser)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picboxUser;
        private System.Windows.Forms.Label lblUserLogout;
        private System.Windows.Forms.Label lblConfirmationLogout;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblCurrentUserName;
        private System.Windows.Forms.Label lblLoginTime;
        private System.Windows.Forms.Label lblLoggedinSince;
        private System.Windows.Forms.Label lblCurrentUser;
        private System.Windows.Forms.Label lblEndSession;
        private System.Windows.Forms.Label lblSignInAgain;
    }
}