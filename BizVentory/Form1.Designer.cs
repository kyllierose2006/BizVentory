namespace BizVentory
{
    partial class Form1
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
            this.Username = new System.Windows.Forms.Label();
            this.Password = new System.Windows.Forms.Label();
            this.UNtxt = new System.Windows.Forms.TextBox();
            this.PWtxt = new System.Windows.Forms.TextBox();
            this.loginTxt = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.registerBtn = new System.Windows.Forms.Button();
            this.Logo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.Logo)).BeginInit();
            this.SuspendLayout();
            // 
            // Username
            // 
            this.Username.AutoSize = true;
            this.Username.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Username.Location = new System.Drawing.Point(221, 282);
            this.Username.Name = "Username";
            this.Username.Size = new System.Drawing.Size(99, 20);
            this.Username.TabIndex = 1;
            this.Username.Text = "Username";
            // 
            // Password
            // 
            this.Password.AutoSize = true;
            this.Password.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Password.Location = new System.Drawing.Point(221, 312);
            this.Password.Name = "Password";
            this.Password.Size = new System.Drawing.Size(94, 20);
            this.Password.TabIndex = 2;
            this.Password.Text = "Password";
            // 
            // UNtxt
            // 
            this.UNtxt.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.UNtxt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.UNtxt.Location = new System.Drawing.Point(327, 281);
            this.UNtxt.Name = "UNtxt";
            this.UNtxt.Size = new System.Drawing.Size(221, 20);
            this.UNtxt.TabIndex = 3;
            this.UNtxt.Text = "Enter a Username";
            this.UNtxt.TextChanged += new System.EventHandler(this.UNtxt_TextChanged);
            // 
            // PWtxt
            // 
            this.PWtxt.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.PWtxt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PWtxt.Location = new System.Drawing.Point(327, 314);
            this.PWtxt.Name = "PWtxt";
            this.PWtxt.Size = new System.Drawing.Size(221, 20);
            this.PWtxt.TabIndex = 4;
            this.PWtxt.Text = "Enter your password";
            // 
            // loginTxt
            // 
            this.loginTxt.AutoSize = true;
            this.loginTxt.Location = new System.Drawing.Point(238, 350);
            this.loginTxt.Name = "loginTxt";
            this.loginTxt.Size = new System.Drawing.Size(77, 26);
            this.loginTxt.TabIndex = 5;
            this.loginTxt.Text = "Don\'t have an \r\naccount yet?";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(88)))), ((int)(((byte)(134)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(54)))), ((int)(((byte)(56)))));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(466, 350);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(82, 29);
            this.button1.TabIndex = 6;
            this.button1.Text = "Log In";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // registerBtn
            // 
            this.registerBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(88)))), ((int)(((byte)(134)))));
            this.registerBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.registerBtn.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.registerBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(54)))), ((int)(((byte)(56)))));
            this.registerBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.registerBtn.Location = new System.Drawing.Point(340, 350);
            this.registerBtn.Name = "registerBtn";
            this.registerBtn.Size = new System.Drawing.Size(102, 29);
            this.registerBtn.TabIndex = 7;
            this.registerBtn.Text = "Register";
            this.registerBtn.UseVisualStyleBackColor = false;
            this.registerBtn.Click += new System.EventHandler(this.registerBtn_Click);
            // 
            // Logo
            // 
            this.Logo.BackColor = System.Drawing.Color.White;
            this.Logo.Image = global::BizVentory.Properties.Resources.logo1;
            this.Logo.Location = new System.Drawing.Point(272, 12);
            this.Logo.Name = "Logo";
            this.Logo.Size = new System.Drawing.Size(246, 223);
            this.Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Logo.TabIndex = 0;
            this.Logo.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.registerBtn);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.loginTxt);
            this.Controls.Add(this.PWtxt);
            this.Controls.Add(this.UNtxt);
            this.Controls.Add(this.Password);
            this.Controls.Add(this.Username);
            this.Controls.Add(this.Logo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LogIn Page";
            ((System.ComponentModel.ISupportInitialize)(this.Logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Logo;
        private System.Windows.Forms.Label Username;
        private System.Windows.Forms.Label Password;
        private System.Windows.Forms.TextBox UNtxt;
        private System.Windows.Forms.TextBox PWtxt;
        private System.Windows.Forms.Label loginTxt;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button registerBtn;
    }
}

