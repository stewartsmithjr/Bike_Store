
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Bike_Store
{
    public partial class Product_Maintenance : Form
    {
        private ProductData data;
        private DataTable products;
        private TextBox txtStandardCost;

        public Product_Maintenance()
        {
            InitializeComponent();

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboModel.DropDownStyle = ComboBoxStyle.DropDownList;

            // Connect button events.
            Load += Product_Maintenance_Load;
            btnSearch.Click += btnSearch_Click;
            btnAddProduct.Click += btnAddProduct_Click;
            btnUpdateProduct.Click += btnUpdateProduct_Click;
            btnClear.Click += btnClear_Click;
            dgvProducts.CellClick += dgvProducts_CellClick;

            // Add the required standard cost input.
            Label lblCost = new Label();
            lblCost.Text = "Standard Cost:";
            lblCost.AutoSize = true;
            lblCost.Location = new Point(20, ClientSize.Height + 10);

            txtStandardCost = new TextBox();
            txtStandardCost.Location =
                new Point(130, ClientSize.Height + 7);
            txtStandardCost.Width = 140;

            ClientSize = new Size(
                ClientSize.Width, ClientSize.Height + 45);

            Controls.Add(lblCost);
            Controls.Add(txtStandardCost);
        }

        private void Product_Maintenance_Load(
            object sender, EventArgs e)
        {
            try
            {
                data = new ProductData();

                cboCategory.DisplayMember = "Name";
                cboCategory.ValueMember = "ProductCategoryID";
                cboCategory.DataSource = data.GetCategories();

                cboModel.DisplayMember = "Name";
                cboModel.ValueMember = "ProductModelID";
                cboModel.DataSource = data.GetModels();

                dgvProducts.AutoGenerateColumns = false;

                colProductID.DataPropertyName = "ProductID";
                colProductNumber.DataPropertyName = "ProductNumber";
                colProductName.DataPropertyName = "Name";
                colListPrice.DataPropertyName = "ListPrice";

                dgvProducts.ReadOnly = true;
                dgvProducts.AllowUserToAddRows = false;
                dgvProducts.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                LoadProducts();
                ClearFields();
            }
            catch (Exception ex)
            {
                ErrorLog.Handle(ex, "Unable to load products.", "|| Database Error ||");
            }
        }

        private void LoadProducts()
        {
            products = data.GetProducts();
            dgvProducts.DataSource = products;
        }

        private bool ValidateProduct()
        {
            if (string.IsNullOrWhiteSpace(txtProductNumber.Text))
            {
                MessageBox.Show("Please enter a product number.");
                txtProductNumber.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Please enter a product name.");
                txtProductName.Focus();
                return false;
            }

            decimal price;

            if (!decimal.TryParse(txtListPrice.Text, out price)
                || price < 0)
            {
                MessageBox.Show("Please enter a valid list price.");
                txtListPrice.Focus();
                return false;
            }

            if (cboCategory.SelectedIndex < 0 ||
                cboModel.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Please select a category and model.");
                return false;
            }

            return true;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                LoadProducts();

                string number = txtProductNumber.Text
                    .Trim().Replace("'", "''")
                    .Replace("[", "[[]")
                    .Replace("%", "[%]")
                    .Replace("*", "[*]");

                string name = txtProductName.Text
                    .Trim().Replace("'", "''")
                    .Replace("[", "[[]")
                    .Replace("%", "[%]")
                    .Replace("*", "[*]");

                products.DefaultView.RowFilter =
                    "ProductNumber LIKE '%" + number +
                    "%' AND Name LIKE '%" + name + "%'";

                if (dgvProducts.Rows.Count == 0)
                    MessageBox.Show("No matching products found.");
            }
            catch (Exception ex)
            {
                ErrorLog.Handle(ex, "Unable to search products.", "|| Database Error ||");
            }
        }

        private void btnAddProduct_Click(
            object sender, EventArgs e)
        {
            if (!ValidateProduct())
                return;

            decimal cost;

            if (!decimal.TryParse(txtStandardCost.Text, out cost)
                || cost < 0)
            {
                MessageBox.Show(
                    "Please enter a valid standard cost.");
                txtStandardCost.Focus();
                return;
            }

            try
            {
                data.AddProduct(
                    txtProductNumber.Text.Trim(),
                    txtProductName.Text.Trim(),
                    decimal.Parse(txtListPrice.Text),
                    cost,
                    Convert.ToInt32(cboCategory.SelectedValue),
                    Convert.ToInt32(cboModel.SelectedValue));

                MessageBox.Show("Product added successfully!");

                LoadProducts();
                ClearFields();
            }
            catch (Exception ex)
            {
                ErrorLog.Handle(ex, "Unable to add product.", "|| Database Error ||");
            }
        }

        private void btnUpdateProduct_Click(
            object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(txtProductID.Text, out id))
            {
                MessageBox.Show(
                    "Select an existing product first.");
                return;
            }

            if (!ValidateProduct())
                return;

            try
            {
                data.UpdateProduct(
                    id,
                    txtProductNumber.Text.Trim(),
                    txtProductName.Text.Trim(),
                    decimal.Parse(txtListPrice.Text),
                    Convert.ToInt32(cboCategory.SelectedValue),
                    Convert.ToInt32(cboModel.SelectedValue));

                MessageBox.Show("Product updated successfully!");

                LoadProducts();
                ClearFields();
            }
            catch (Exception ex)
            {
                ErrorLog.Handle(ex, "Unable to update product.", "|| Database Error ||");
            }
        }

        private void dgvProducts_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataRowView row =
                dgvProducts.Rows[e.RowIndex]
                .DataBoundItem as DataRowView;

            if (row == null)
                return;

            txtProductID.Text = row["ProductID"].ToString();
            txtProductNumber.Text =
                row["ProductNumber"].ToString();
            txtProductName.Text = row["Name"].ToString();

            txtListPrice.Text =
                Convert.ToDecimal(row["ListPrice"])
                .ToString("0.00");

            if (row["ProductCategoryID"] != DBNull.Value)
                cboCategory.SelectedValue =
                    row["ProductCategoryID"];
            else
                cboCategory.SelectedIndex = -1;

            if (row["ProductModelID"] != DBNull.Value)
                cboModel.SelectedValue =
                    row["ProductModelID"];
            else
                cboModel.SelectedIndex = -1;

            txtStandardCost.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();

            if (products != null)
                products.DefaultView.RowFilter = "";
        }

        private void ClearFields()
        {
            txtProductID.Clear();
            txtProductNumber.Clear();
            txtProductName.Clear();
            txtListPrice.Clear();
            txtStandardCost.Clear();

            cboCategory.SelectedIndex = -1;
            cboModel.SelectedIndex = -1;

            dgvProducts.ClearSelection();
            txtProductNumber.Focus();
        }
    }
}
