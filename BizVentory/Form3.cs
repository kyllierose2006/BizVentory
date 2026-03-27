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
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void bznzName_Click(object sender, EventArgs e)
        { 
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dashBtn_Click(object sender, EventArgs e)
        {
            dashBtn.FlatStyle = FlatStyle.Flat;
            dashBtn.FlatAppearance.BorderSize = 0;
        }

        

        private void sideBar_Click(object sender, EventArgs e)
        {
            sideBarTimer.Start();
        }

        private void catalogBtn_Click(object sender, EventArgs e)
        {

            catalogBtn.FlatStyle = FlatStyle.Flat;
            catalogBtn.FlatAppearance.BorderSize = 0;

            Product_Catalog prod = new Product_Catalog();
            prod.Show();
            this.Close();
        }

        private void logOutBtn_Click(object sender, EventArgs e)
        {

            logOutBtn.FlatStyle = FlatStyle.Flat;
            logOutBtn.FlatAppearance.BorderSize = 0;

            Form1 logout = new Form1();
            logout.Show();
            this.Close();

        }

        private void sideBtn_Click(object sender, EventArgs e)
        {
            sideBtn.FlatStyle = FlatStyle.Flat;
            sideBtn.FlatAppearance.BorderSize = 0;  

            sideBarTimer.Start();
        }

        bool sidebarExpand = true;

        private void sideBarTimer_Tick(object sender, EventArgs e)
        {
            if (sidebarExpand)
            {
                menu.Width -= 10;
                if (menu.Width <= 66)
                {
                    // Reached the minimum width (66)
                    sideBarTimer.Stop();
                    sidebarExpand = false; // Set flag to the new state (collapsed)
                }
            }
            else // Currently narrow (collapsed), need to expand
            {
                menu.Width += 10;
                if (menu.Width >= 297)
                {
                    // Reached the maximum width (296)
                    sideBarTimer.Stop();
                    sidebarExpand = true; // Set flag to the new state (expanded)
                }
            }
        }

        private void roundedPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
