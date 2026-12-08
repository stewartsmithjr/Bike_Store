
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Bike_Store
{
    public partial class Shopping_Cart : Form
    {
        private ShoppingCartData data;
        private List<CartItem> cart = new List<CartItem>();

        private const decimal TAX_RATE = 0.07m;

        public Shopping_Cart()
        {
            InitializeComponent();

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            cboCustomer.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboProduct.DropDownStyle =
                ComboBoxStyle.DropDownList;

            dgvShoppingCart.ReadOnly = true;
            dgvShoppingCart.AllowUserToAddRows = false;
            dgvShoppingCart.MultiSelect = false;
            dgvShoppingCart.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            Load += Shopping_Cart_Load;

            btnSearch.Click += Search_Click;
            btnAddToCart.Click += AddToCart_Click;
            btnUpdateQty.Click += UpdateQty_Click;
            btnRemoveSelected.Click += RemoveSelected_Click;
            btnCompleteOrder.Click += CompleteOrder_Click;

            dgvShoppingCart.CellClick += Cart_CellClick;
        }

        private void Shopping_Cart_Load(
            object sender, EventArgs e)
        {
            try
            {
                data = new ShoppingCartData();

                cboCustomer.DisplayMember = "CustomerName";
                cboCustomer.ValueMember = "CustomerID";
                cboCustomer.DataSource = data.GetCustomers();

                cboCustomer.SelectedIndex = -1;

                LoadProducts("");

                txtQuantity.Text = "1";

                RefreshCart();
            }
            catch (Exception ex)
            {
                ErrorLog.Handle(ex, "Unable to load customers and products.", "|| Database Error ||");
            }
        }

        private void LoadProducts(string search)
        {
            cboProduct.DisplayMember = "Name";
            cboProduct.ValueMember = "ProductID";

            cboProduct.DataSource =
                data.SearchProducts(search);

            cboProduct.SelectedIndex = -1;
        }

        private void Search_Click(
            object sender, EventArgs e)
        {
            try
            {
                LoadProducts(txtProductSearch.Text.Trim());

                if (cboProduct.Items.Count == 0)
                {
                    MessageBox.Show(
                        "No matching products found.");
                }
                else
                {
                    cboProduct.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Handle(ex, "Product search failed.", "|| Database Error ||");
            }
        }

        private bool ValidateQuantity(out int quantity)
        {
            if (!int.TryParse(txtQuantity.Text, out quantity)
                || quantity <= 0 || quantity > 32767)
            {
                MessageBox.Show(
                    "Enter a quantity between 1 and 32767.");

                txtQuantity.Focus();
                return false;
            }

            return true;
        }

        private void AddToCart_Click(
            object sender, EventArgs e)
        {
            if (cboCustomer.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            DataRowView product =
                cboProduct.SelectedItem as DataRowView;

            if (product == null)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            int quantity;

            if (!ValidateQuantity(out quantity))
                return;

            int productID =
                Convert.ToInt32(product["ProductID"]);

            CartItem existing = cart.FirstOrDefault(
                item => item.ProductID == productID);

            if (existing != null)
            {
                if (existing.Quantity + quantity > 32767)
                {
                    MessageBox.Show(
                        "Maximum quantity exceeded.");
                    return;
                }

                existing.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductID = productID,
                    ProductNumber =
                        product["ProductNumber"].ToString(),

                    ProductName =
                        product["Name"].ToString(),

                    Quantity = quantity,

                    UnitPrice =
                        Convert.ToDecimal(product["ListPrice"])
                });
            }

            RefreshCart();

            txtQuantity.Text = "1";
        }

        private int SelectedCartIndex()
        {
            if (dgvShoppingCart.SelectedRows.Count == 0)
                return -1;

            DataGridViewRow row =
                dgvShoppingCart.SelectedRows[0];

            CartItem item = row.Tag as CartItem;

            return item == null ? -1 : cart.IndexOf(item);
        }

        private void UpdateQty_Click(
            object sender, EventArgs e)
        {
            int index = SelectedCartIndex();

            if (index < 0 || index >= cart.Count)
            {
                MessageBox.Show(
                    "Please select an item to update.");
                return;
            }

            int quantity;

            if (!ValidateQuantity(out quantity))
                return;

            cart[index].Quantity = quantity;

            RefreshCart();
        }

        private void RemoveSelected_Click(
            object sender, EventArgs e)
        {
            int index = SelectedCartIndex();

            if (index < 0 || index >= cart.Count)
            {
                MessageBox.Show(
                    "Please select an item to remove.");
                return;
            }

            cart.RemoveAt(index);

            RefreshCart();
        }

        private void Cart_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            CartItem item =
                dgvShoppingCart.Rows[e.RowIndex].Tag
                as CartItem;

            if (item != null)
                txtQuantity.Text = item.Quantity.ToString();
        }

        private void RefreshCart()
        {
            dgvShoppingCart.Rows.Clear();

            foreach (CartItem item in cart)
            {
                int index = dgvShoppingCart.Rows.Add(
                    item.ProductNumber,
                    item.ProductName,
                    item.Quantity,
                    item.UnitPrice.ToString("C2"),
                    item.LineTotal.ToString("C2"));

                dgvShoppingCart.Rows[index].Tag = item;
            }

            decimal subtotal =
                cart.Sum(item => item.LineTotal);

            decimal tax = Math.Round(
                subtotal * TAX_RATE, 2,
                MidpointRounding.AwayFromZero);

            decimal total = subtotal + tax;

            lblSubtotal.Text = subtotal.ToString("C2");
            lblTax.Text = tax.ToString("C2");
            lblTotal.Text = total.ToString("C2");

            dgvShoppingCart.ClearSelection();
        }

        private void CompleteOrder_Click(
            object sender, EventArgs e)
        {
            if (cboCustomer.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            if (cart.Count == 0)
            {
                MessageBox.Show("The shopping cart is empty.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to complete this order?",
                "Confirm Order",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            int completedOrderID;

            try
            {
                int customerID =
                    Convert.ToInt32(cboCustomer.SelectedValue);

                decimal subtotal =
                    cart.Sum(item => item.LineTotal);

                decimal tax = Math.Round(
                    subtotal * TAX_RATE, 2,
                    MidpointRounding.AwayFromZero);

                completedOrderID =
                    data.SaveOrder(customerID, cart, tax);
            }
            catch (Exception ex)
            {
                ErrorLog.Handle(ex, "Unable to complete order.", "|| Database Error ||");
                return;
            }

            cart.Clear();
            RefreshCart();

            cboCustomer.SelectedIndex = -1;
            cboProduct.SelectedIndex = -1;
            txtProductSearch.Clear();
            txtQuantity.Text = "1";

            MessageBox.Show(
                "Order completed successfully!\nOrder ID: "
                + completedOrderID);

            using (Invoice invoice = new Invoice(completedOrderID))
            {
                invoice.ShowDialog();
            }
        }

        private void textBox1_TextChanged(
            object sender, EventArgs e)
        {
        }
    }
}
