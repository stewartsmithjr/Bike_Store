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
                Session.Username = username;
                this.Hide();

                mainMenuForm = new Main_Menu(this);
                mainMenuForm.ShowDialog();
                
            }
           
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void usernameTextBox_TextChanged(object sender, EventArgs e)
        {

        }


       

        public void Logout()
        {
            Session.Username = null;
            mainMenuForm.Close();
            this.Show();
            usernameTextBox.Text = "";
            passwordMaskedTextBox.Text = "";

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

        private void Login_Form_Load(object sender, EventArgs e)
        {
            usernameTextBox.Text = "";
            passwordMaskedTextBox.Text = "";
        }
    }
}
