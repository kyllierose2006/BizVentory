using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BizVentory
{
    public partial class Product_Catalog : Form
    {
        public Product_Catalog()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void sideBtn_Click(object sender, EventArgs e)
        {
            sideBarTimer2.Start();
        }
        bool sidebarExpand = true;
        private void sideBarTimer2_Tick(object sender, EventArgs e)
        {
            if (sidebarExpand)
            {
                menu.Width -= 10;
                if (menu.Width <= 62)
                {
                    // Reached the minimum width (62)
                    sideBarTimer2.Stop();
                    sidebarExpand = false; // Set flag to the new state (collapsed)
                }
            }
            else // Currently narrow (collapsed), need to expand
            {
                menu.Width += 10;
                if (menu.Width >= 297)
                {
                    // Reached the maximum width (297)
                    sideBarTimer2.Stop();
                    sidebarExpand = true; // Set flag to the new state (expanded)
                }
            }
        }

        private void dashBtn_Click(object sender, EventArgs e)
        {
            dashBtn.FlatStyle = FlatStyle.Flat;
            dashBtn.FlatAppearance.BorderSize = 0;
            

            Home hme = new Home();
            hme.Show();
            this.Close();
        }

        private void catalogBtn_Click(object sender, EventArgs e)
        {
            catalogBtn.FlatStyle = FlatStyle.Flat;
            catalogBtn.FlatAppearance.BorderSize = 0;
        }

        private void logOutBtn_Click(object sender, EventArgs e)
        {
            logOutBtn.FlatStyle = FlatStyle.Flat;
            logOutBtn.FlatAppearance.BorderSize = 0;

            Form1 logout = new Form1();
            logout.Show();
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void menu_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
