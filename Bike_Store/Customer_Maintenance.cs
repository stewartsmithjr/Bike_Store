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
    public partial class Customer_Maintenance : Form
    {
        public Customer_Maintenance()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtCustomerID_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            if (!Validation_Helper.Required(txtFirstName, "First Name"))
                return;

            if (!Validation_Helper.Required(txtLastName, "Last Name"))
                return;

            if (!Validation_Helper.ValidEmail(txtEmail))
                return;

            bool hasPhone = maskedtxtPhone.MaskedTextProvider.AssignedEditPositionCount > 0;

            if (hasPhone && !maskedtxtPhone.MaskCompleted)
            {
                MessageBox.Show("|| Please enter a complete phone number ||");
                maskedtxtPhone.Focus();
                return;
            }

            try
            {
                Customer customer = new Customer
                {
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    EmailAddress = txtEmail.Text.Trim(),
                    Phone = hasPhone ? maskedtxtPhone.Text.Trim() : ""
                };

                int newCustomerID = customer.AddCustomer();

                txtCustomerID.Text = newCustomerID.ToString();

                MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dgvCustomers.DataSource = Customer.SearchCustomers("", "", "");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Validation_Helper.ClearControls(this);
            dgvCustomers.DataSource = null;
            txtFirstName.Focus();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            txtCustomerID.Clear();
            try
            {
                dgvCustomers.Columns.Clear();
                dgvCustomers.AutoGenerateColumns = true;

                dgvCustomers.DataSource = Customer.SearchCustomers(txtFirstName.Text.Trim(),
                    txtLastName.Text.Trim(),
                    txtEmail.Text.Trim());

                if (dgvCustomers.Rows.Count == 0)
                {
                    MessageBox.Show("No customers found...");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message,
                    "|| Database Error ||",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnUpdateCustomer_Click(object sender, EventArgs e)
        {
            int customerID;

            if (!int.TryParse(txtCustomerID.Text, out customerID))
            {
                MessageBox.Show("|| Please select a customer to update ||");
                return;
            }

            if (!Validation_Helper.Required(txtFirstName, "First Name"))
                return;

            if (!Validation_Helper.Required(txtLastName, "Last Name"))
                return;

            if (!Validation_Helper.ValidEmail(txtEmail))
                return;

            bool hasPhone = maskedtxtPhone.MaskedTextProvider.AssignedEditPositionCount > 0;

            if (hasPhone && !maskedtxtPhone.MaskCompleted)
            {
                MessageBox.Show("|| Please enter a complete phone number ||");
                maskedtxtPhone.Focus();
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to update the selected customer?", "|| Confirm Update ||",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                Customer customer = new Customer
                {
                    CustomerID = customerID,
                    FirstName = txtFirstName.Text.Trim(), LastName = txtLastName.Text.Trim(),
                    EmailAddress = txtEmail.Text.Trim(), Phone = hasPhone ? maskedtxtPhone.Text.Trim() : ""
                };

                if (customer.UpdateCustomer())
                {
                    MessageBox.Show(
                        "Customer information updated successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    dgvCustomers.DataSource = Customer.SearchCustomers("", "", "");
                }
                else
                {
                    MessageBox.Show("Customer could not be found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message, "|| Database Error ||", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void grpCustomerMaintenance_Enter(object sender, EventArgs e)
        {

        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];

            txtCustomerID.Text = Convert.ToString(row.Cells["CustomerID"].Value);
            txtFirstName.Text = Convert.ToString(row.Cells["FirstName"].Value);
            txtLastName.Text = Convert.ToString(row.Cells["LastName"].Value);
            txtEmail.Text = Convert.ToString(row.Cells["EmailAddress"].Value);

            maskedtxtPhone.Text = Convert.ToString(row.Cells["Phone"].Value);
        }
    }
    
}
