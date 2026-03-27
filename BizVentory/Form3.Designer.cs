namespace BizVentory
{
    partial class Home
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            this.bznzName = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.menu = new System.Windows.Forms.FlowLayoutPanel();
            this.sideBarTimer = new System.Windows.Forms.Timer(this.components);
            this.sideBtn = new System.Windows.Forms.Button();
            this.dashBtn = new System.Windows.Forms.Button();
            this.catalogBtn = new System.Windows.Forms.Button();
            this.logOutBtn = new System.Windows.Forms.Button();
            this.header = new System.Windows.Forms.PictureBox();
            this.roundedPanel2 = new BizVentory.RoundedPanel();
            this.stockLbl = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.roundedPanel1 = new BizVentory.RoundedPanel();
            this.reorderLbl = new System.Windows.Forms.Label();
            this.dbLbl = new System.Windows.Forms.Label();
            this.menu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.header)).BeginInit();
            this.roundedPanel2.SuspendLayout();
            this.roundedPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // bznzName
            // 
            this.bznzName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(79)))), ((int)(((byte)(132)))));
            this.bznzName.Font = new System.Drawing.Font("Wide Latin", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bznzName.ForeColor = System.Drawing.SystemColors.Control;
            this.bznzName.Location = new System.Drawing.Point(12, 28);
            this.bznzName.Name = "bznzName";
            this.bznzName.Size = new System.Drawing.Size(309, 46);
            this.bznzName.TabIndex = 1;
            this.bznzName.Text = "BizVentory";
            this.bznzName.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.bznzName.Click += new System.EventHandler(this.bznzName_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(79)))), ((int)(((byte)(132)))));
            this.label1.Font = new System.Drawing.Font("Leelawadee UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(821, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(218, 34);
            this.label1.TabIndex = 2;
            this.label1.Text = "Dashboard Overview";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // menu
            // 
            this.menu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(79)))), ((int)(((byte)(132)))));
            this.menu.Controls.Add(this.dashBtn);
            this.menu.Controls.Add(this.catalogBtn);
            this.menu.Controls.Add(this.logOutBtn);
            this.menu.Location = new System.Drawing.Point(-8, 116);
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(66, 665);
            this.menu.TabIndex = 3;
            // 
            // sideBarTimer
            // 
            this.sideBarTimer.Enabled = true;
            this.sideBarTimer.Interval = 10;
            this.sideBarTimer.Tick += new System.EventHandler(this.sideBarTimer_Tick);
            // 
            // sideBtn
            // 
            this.sideBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(79)))), ((int)(((byte)(132)))));
            this.sideBtn.Cursor = System.Windows.Forms.Cursors.Default;
            this.sideBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sideBtn.Image = ((System.Drawing.Image)(resources.GetObject("sideBtn.Image")));
            this.sideBtn.Location = new System.Drawing.Point(4, 77);
            this.sideBtn.Name = "sideBtn";
            this.sideBtn.Size = new System.Drawing.Size(54, 40);
            this.sideBtn.TabIndex = 4;
            this.sideBtn.UseVisualStyleBackColor = false;
            this.sideBtn.Click += new System.EventHandler(this.sideBtn_Click);
            // 
            // dashBtn
            // 
            this.dashBtn.AutoSize = true;
            this.dashBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.dashBtn.Cursor = System.Windows.Forms.Cursors.Default;
            this.dashBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.dashBtn.Font = new System.Drawing.Font("Leelawadee UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dashBtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dashBtn.Image = ((System.Drawing.Image)(resources.GetObject("dashBtn.Image")));
            this.dashBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.dashBtn.Location = new System.Drawing.Point(3, 3);
            this.dashBtn.Name = "dashBtn";
            this.dashBtn.Padding = new System.Windows.Forms.Padding(10, 0, 0, 15);
            this.dashBtn.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dashBtn.Size = new System.Drawing.Size(288, 53);
            this.dashBtn.TabIndex = 0;
            this.dashBtn.Text = "     Dashboard";
            this.dashBtn.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.dashBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.dashBtn.UseVisualStyleBackColor = true;
            this.dashBtn.Click += new System.EventHandler(this.dashBtn_Click);
            // 
            // catalogBtn
            // 
            this.catalogBtn.AutoSize = true;
            this.catalogBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.catalogBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.catalogBtn.Font = new System.Drawing.Font("Leelawadee UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.catalogBtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.catalogBtn.Image = ((System.Drawing.Image)(resources.GetObject("catalogBtn.Image")));
            this.catalogBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.catalogBtn.Location = new System.Drawing.Point(3, 62);
            this.catalogBtn.Name = "catalogBtn";
            this.catalogBtn.Padding = new System.Windows.Forms.Padding(10, 0, 0, 15);
            this.catalogBtn.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.catalogBtn.Size = new System.Drawing.Size(288, 52);
            this.catalogBtn.TabIndex = 1;
            this.catalogBtn.Text = "     Product Catalog";
            this.catalogBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.catalogBtn.UseVisualStyleBackColor = true;
            this.catalogBtn.Click += new System.EventHandler(this.catalogBtn_Click);
            // 
            // logOutBtn
            // 
            this.logOutBtn.AutoSize = true;
            this.logOutBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.logOutBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logOutBtn.Font = new System.Drawing.Font("Leelawadee UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logOutBtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.logOutBtn.Image = ((System.Drawing.Image)(resources.GetObject("logOutBtn.Image")));
            this.logOutBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.logOutBtn.Location = new System.Drawing.Point(3, 120);
            this.logOutBtn.Name = "logOutBtn";
            this.logOutBtn.Padding = new System.Windows.Forms.Padding(10, 0, 0, 15);
            this.logOutBtn.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.logOutBtn.Size = new System.Drawing.Size(288, 52);
            this.logOutBtn.TabIndex = 2;
            this.logOutBtn.Text = "     Log Out\r\n";
            this.logOutBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.logOutBtn.UseVisualStyleBackColor = true;
            this.logOutBtn.Click += new System.EventHandler(this.logOutBtn_Click);
            // 
            // header
            // 
            this.header.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(79)))), ((int)(((byte)(132)))));
            this.header.Location = new System.Drawing.Point(-8, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(1065, 117);
            this.header.TabIndex = 0;
            this.header.TabStop = false;
            // 
            // roundedPanel2
            // 
            this.roundedPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(227)))), ((int)(((byte)(232)))));
            this.roundedPanel2.Controls.Add(this.stockLbl);
            this.roundedPanel2.Controls.Add(this.label2);
            this.roundedPanel2.CornerRadius = 20;
            this.roundedPanel2.Location = new System.Drawing.Point(611, 139);
            this.roundedPanel2.Name = "roundedPanel2";
            this.roundedPanel2.Size = new System.Drawing.Size(253, 162);
            this.roundedPanel2.TabIndex = 7;
            // 
            // stockLbl
            // 
            this.stockLbl.AutoSize = true;
            this.stockLbl.Font = new System.Drawing.Font("Verdana", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stockLbl.Location = new System.Drawing.Point(32, 75);
            this.stockLbl.Name = "stockLbl";
            this.stockLbl.Size = new System.Drawing.Size(202, 42);
            this.stockLbl.TabIndex = 5;
            this.stockLbl.Text = "1 item(s)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Sans Serif Collection", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Image = global::BizVentory.Properties.Resources.icons8_alert_50__1_;
            this.label2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label2.Location = new System.Drawing.Point(3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(244, 64);
            this.label2.TabIndex = 3;
            this.label2.Text = "            CRITICAL STOCKS";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // roundedPanel1
            // 
            this.roundedPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(227)))), ((int)(((byte)(232)))));
            this.roundedPanel1.Controls.Add(this.reorderLbl);
            this.roundedPanel1.Controls.Add(this.dbLbl);
            this.roundedPanel1.CornerRadius = 20;
            this.roundedPanel1.Location = new System.Drawing.Point(309, 139);
            this.roundedPanel1.Name = "roundedPanel1";
            this.roundedPanel1.Size = new System.Drawing.Size(253, 162);
            this.roundedPanel1.TabIndex = 6;
            this.roundedPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.roundedPanel1_Paint);
            // 
            // reorderLbl
            // 
            this.reorderLbl.AutoSize = true;
            this.reorderLbl.Font = new System.Drawing.Font("Verdana", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reorderLbl.Location = new System.Drawing.Point(33, 75);
            this.reorderLbl.Name = "reorderLbl";
            this.reorderLbl.Size = new System.Drawing.Size(202, 42);
            this.reorderLbl.TabIndex = 4;
            this.reorderLbl.Text = "2 item(s)";
            // 
            // dbLbl
            // 
            this.dbLbl.AutoSize = true;
            this.dbLbl.Font = new System.Drawing.Font("Sans Serif Collection", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dbLbl.Image = global::BizVentory.Properties.Resources.icons8_alert_50;
            this.dbLbl.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.dbLbl.Location = new System.Drawing.Point(3, 0);
            this.dbLbl.Name = "dbLbl";
            this.dbLbl.Size = new System.Drawing.Size(257, 64);
            this.dbLbl.TabIndex = 3;
            this.dbLbl.Text = "          ITEMS TO REORDER";
            this.dbLbl.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1051, 752);
            this.Controls.Add(this.roundedPanel2);
            this.Controls.Add(this.roundedPanel1);
            this.Controls.Add(this.sideBtn);
            this.Controls.Add(this.menu);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bznzName);
            this.Controls.Add(this.header);
            this.Name = "Home";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Home";
            this.menu.ResumeLayout(false);
            this.menu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.header)).EndInit();
            this.roundedPanel2.ResumeLayout(false);
            this.roundedPanel2.PerformLayout();
            this.roundedPanel1.ResumeLayout(false);
            this.roundedPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox header;
        private System.Windows.Forms.Label bznzName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel menu;
        private System.Windows.Forms.Button dashBtn;
        private System.Windows.Forms.Button catalogBtn;
        private System.Windows.Forms.Button logOutBtn;
        private System.Windows.Forms.Timer sideBarTimer;
        private System.Windows.Forms.Button sideBtn;
        private System.Windows.Forms.Label dbLbl;
        private RoundedPanel roundedPanel1;
        private RoundedPanel roundedPanel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label reorderLbl;
        private System.Windows.Forms.Label stockLbl;
    }
}