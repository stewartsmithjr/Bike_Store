using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bike_Store
{
    public partial class Main_Menu : Form
    {
        Login_Form login_Form;
        public Main_Menu(Login_Form loginForm)
        {
            login_Form = loginForm;
            InitializeComponent();
        }

        private void Main_Menu_Load(object sender, EventArgs e)
        {

        }

        private void mainMenuLabel_Click(object sender, EventArgs e)
        {

        }

        private void maintencanceToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void productMaintenanceFormBttn_Click(object sender, EventArgs e)
        {
            using (Product_Maintenance form = new Product_Maintenance())
            {
                form.ShowDialog();
            }
        }
        private void customerMaintenanceFormBttn_Click(object sender, EventArgs e)
        {
            using (Customer_Maintenance form = new Customer_Maintenance())
            {
                form.ShowDialog();
            }
        }

        private void salesReportsFormBttn_Click(object sender, EventArgs e)
        {
            using (Sales_Report form = new Sales_Report())
            {
                form.ShowDialog();
            }
        }

        private void errorLogFormBttn_Click(object sender, EventArgs e)
        {
            using (Error_Log form = new Error_Log())
            {
                form.ShowDialog();
            }
        }

        private void logoutBttn_Click(object sender, EventArgs e)
        {
            login_Form.Logout();
            
        }

        private void shoppingCartFormBttn_Click(object sender, EventArgs e)
        {
            using (Shopping_Cart form = new Shopping_Cart())
            {
                form.ShowDialog();
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            login_Form.Logout();
            
        }

        private void newOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Shopping_Cart form = new Shopping_Cart())
            {
                form.ShowDialog();
            }
        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Customer_Maintenance form = new Customer_Maintenance())
            {
                form.ShowDialog();
            }
        }

        private void productsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Product_Maintenance form = new Product_Maintenance())
            {
                form.ShowDialog();
            }
        }

        private void viewErrorLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Error_Log form = new Error_Log())
            {
                form.ShowDialog();
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string aboutMessage = "Bike Store Application\nVersion 1.0\nDeveloped by:Yandro Agulla\r\nKyara Crews\r\nKyara Crews\r\nJoao-Roberto Doering\r\nJoao-Roberto Doering\r\nStewart Smith Jr\r\nStewart Smith Jr ";

            MessageBox.Show(aboutMessage, "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void createUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Create_User form = new Create_User())
            {
                form.ShowDialog();
            }
        }
    }
}