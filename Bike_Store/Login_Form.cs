using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;

namespace Bike_Store
{
    public partial class Login_Form : Form
    {
       

        string connectionString;

        Main_Menu mainMenuForm;
        Login GetLogin;
        public Login_Form()
        {
            InitializeComponent();

           connectionString = ConfigurationManager.ConnectionStrings["Bike_Store_DB"].ConnectionString;

            mainMenuForm = new Main_Menu();
            
            
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void exitBttn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void loginBttn_Click(object sender, EventArgs e)
        {
             string username = usernameTextBox.Text;
            string  password = passwordMaskedTextBox.Text;

            GetLogin = new Login(username, password);

            bool validLogin = GetLogin.ValidateLogin();

            if(validLogin)
            {
                this.Hide();
                mainMenuForm.ShowDialog();
                this.Close();
            }
           
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void usernameTextBox_TextChanged(object sender, EventArgs e)
        {

        }


       

        void Logout()
        {

        }

        private void createUserBttn_Click(object sender, EventArgs e)
        {
            string username = usernameTextBox.Text;
            string password = passwordMaskedTextBox.Text;

            GetLogin = new Login(username, password);

            bool validLogin = GetLogin.CreateUser();

            if (!validLogin)
            {
                MessageBox.Show("This user has already been created");
            }
        }
    }
}
