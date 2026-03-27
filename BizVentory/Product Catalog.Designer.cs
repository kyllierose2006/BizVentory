namespace BizVentory
{
    partial class Product_Catalog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Product_Catalog));
            this.menu = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.bznzName = new System.Windows.Forms.Label();
            this.sideBarTimer2 = new System.Windows.Forms.Timer(this.components);
            this.dashBtn = new System.Windows.Forms.Button();
            this.catalogBtn = new System.Windows.Forms.Button();
            this.logOutBtn = new System.Windows.Forms.Button();
            this.sideBtn = new System.Windows.Forms.Button();
            this.header = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.menu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.header)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // menu
            // 
            this.menu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(79)))), ((int)(((byte)(132)))));
            this.menu.Controls.Add(this.dashBtn);
            this.menu.Controls.Add(this.catalogBtn);
            this.menu.Controls.Add(this.logOutBtn);
            this.menu.Location = new System.Drawing.Point(-5, 128);
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(62, 650);
            this.menu.TabIndex = 11;
            this.menu.Paint += new System.Windows.Forms.PaintEventHandler(this.menu_Paint);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(79)))), ((int)(((byte)(132)))));
            this.label1.Font = new System.Drawing.Font("Leelawadee UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(868, -49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(218, 34);
            this.label1.TabIndex = 10;
            this.label1.Text = "Dashboard Overview";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // bznzName
            // 
            this.bznzName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(79)))), ((int)(((byte)(132)))));
            this.bznzName.Font = new System.Drawing.Font("Wide Latin", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bznzName.ForeColor = System.Drawing.SystemColors.Control;
            this.bznzName.Location = new System.Drawing.Point(59, -61);
            this.bznzName.Name = "bznzName";
            this.bznzName.Size = new System.Drawing.Size(309, 46);
            this.bznzName.TabIndex = 9;
            this.bznzName.Text = "BizVentory";
            this.bznzName.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // sideBarTimer2
            // 
            this.sideBarTimer2.Enabled = true;
            this.sideBarTimer2.Interval = 10;
            this.sideBarTimer2.Tick += new System.EventHandler(this.sideBarTimer2_Tick);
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
            // sideBtn
            // 
            this.sideBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(79)))), ((int)(((byte)(132)))));
            this.sideBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sideBtn.Image = ((System.Drawing.Image)(resources.GetObject("sideBtn.Image")));
            this.sideBtn.Location = new System.Drawing.Point(-2, 91);
            this.sideBtn.Name = "sideBtn";
            this.sideBtn.Size = new System.Drawing.Size(59, 40);
            this.sideBtn.TabIndex = 12;
            this.sideBtn.UseVisualStyleBackColor = false;
            this.sideBtn.Click += new System.EventHandler(this.sideBtn_Click);
            // 
            // header
            // 
            this.header.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(79)))), ((int)(((byte)(132)))));
            this.header.Location = new System.Drawing.Point(-5, -7);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(1176, 138);
            this.header.TabIndex = 8;
            this.header.TabStop = false;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(79)))), ((int)(((byte)(132)))));
            this.label2.Font = new System.Drawing.Font("Leelawadee UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(926, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(218, 34);
            this.label2.TabIndex = 14;
            this.label2.Text = "Product Catalog";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(79)))), ((int)(((byte)(132)))));
            this.label3.Font = new System.Drawing.Font("Wide Latin", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(45, 34);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(339, 46);
            this.label3.TabIndex = 13;
            this.label3.Text = "BizVentory";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.GridColor = System.Drawing.Color.White;
            this.dataGridView1.Location = new System.Drawing.Point(477, 137);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(681, 567);
            this.dataGridView1.TabIndex = 15;
            // 
            // Product_Catalog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1170, 716);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.menu);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bznzName);
            this.Controls.Add(this.sideBtn);
            this.Controls.Add(this.header);
            this.Name = "Product_Catalog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Product_Catalog";
            this.menu.ResumeLayout(false);
            this.menu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.header)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel menu;
        private System.Windows.Forms.Button dashBtn;
        private System.Windows.Forms.Button catalogBtn;
        private System.Windows.Forms.Button logOutBtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label bznzName;
        private System.Windows.Forms.Timer sideBarTimer2;
        private System.Windows.Forms.Button sideBtn;
        private System.Windows.Forms.PictureBox header;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}