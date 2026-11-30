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
    public partial class Create_User : Form
    {
        Login login;
        string username;
        string password;
        public Create_User()
        {
            InitializeComponent();
            
            
        }

        private void createBttn_Click(object sender, EventArgs e)
        {
            
            username= usernameTextBox.Text;
            password= passwordMaskedTextBox.Text;

            string confirmedPassword = confirmPasswordMaskedTextBox.Text;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmedPassword))
            {
                MessageBox.Show("Please enter a valid username and password.");
                return;
            }
            if (password != confirmedPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }
            login = new Login(username, password);

            login.CreateUser();

            MessageBox.Show("User created successfully.");
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
