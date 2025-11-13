// ===================================================================================
// UserControl الخاص بنقطة البيع (POS) - منظومة المبيعات
// الإصدار 3.0 (النهائي - مع منطق الحفظ وتحديث المخزون)
// ===================================================================================

using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class UC_POS : UserControl
    {
        private DataGridView dgvInvoiceItems = null!;
        private TextBox txtProductSearch = null!;
        private ComboBox cmbCustomers = null!;
        private Label lblTotal = null!;
        private Label lblItemsCount = null!;
        private Button btnPay = null!;

        private DataTable dtProducts = new DataTable();

        public UC_POS()
        {
            InitializeComponent();
            SetupUI();
            LoadInitialData();
        }

        private void SetupUI()
        {
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.Dock = DockStyle.Fill;

            Panel pnlLeft = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            Panel pnlRight = new Panel { Dock = DockStyle.Right, Width = 350, Padding = new Padding(10), BackColor = Color.FromArgb(37, 37, 38) };
            this.Controls.Add(pnlLeft);
            this.Controls.Add(pnlRight);

            Label lblCustomer = new Label { Text = "العميل:", Dock = DockStyle.Top, ForeColor = Color.White, Font = new Font("Segoe UI", 12F, FontStyle.Bold), Height = 30 };
            cmbCustomers = new ComboBox { Dock = DockStyle.Top, Font = new Font("Segoe UI", 12F), DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 0, 0, 20) };
            Label lblSearch = new Label { Text = "بحث بالاسم أو الباركود:", Dock = DockStyle.Top, ForeColor = Color.White, Font = new Font("Segoe UI", 12F, FontStyle.Bold), Height = 30 };
            txtProductSearch = new TextBox { Dock = DockStyle.Top, Font = new Font("Segoe UI", 14F) };
            txtProductSearch.KeyDown += TxtProductSearch_KeyDown;

            btnPay = new Button { Text = "دفـــع (F5)", Dock = DockStyle.Bottom, Height = 60, Font = new Font("Segoe UI", 16F, FontStyle.Bold), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnPay.FlatAppearance.BorderSize = 0;
            btnPay.Click += BtnPay_Click;

            pnlRight.Controls.Add(btnPay);
            pnlRight.Controls.Add(txtProductSearch);
            pnlRight.Controls.Add(lblSearch);
            pnlRight.Controls.Add(cmbCustomers);
            pnlRight.Controls.Add(lblCustomer);

            Panel pnlTotals = new Panel { Dock = DockStyle.Bottom, Height = 80 };
            lblItemsCount = new Label { Text = "عدد الأصناف: 0", Dock = DockStyle.Left, Font = new Font("Segoe UI", 12F), ForeColor = Color.White, AutoSize = true };
            lblTotal = new Label { Text = "0.00", Dock = DockStyle.Right, Font = new Font("Segoe UI", 36F, FontStyle.Bold), ForeColor = Color.LightGreen, AutoSize = true };
            pnlTotals.Controls.Add(lblItemsCount);
            pnlTotals.Controls.Add(lblTotal);

            dgvInvoiceItems = new DataGridView
            {
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.Yes,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 12F, FontStyle.Bold), BackColor = Color.FromArgb(63, 63, 70), ForeColor = Color.White, Alignment = DataGridViewContentAlignment.MiddleCenter },
                RowTemplate = { Height = 40 },
                DefaultCellStyle = { Font = new Font("Segoe UI", 14F), Alignment = DataGridViewContentAlignment.MiddleCenter }
            };
            dgvInvoiceItems.Columns.Add("ProductID", "ID");
            dgvInvoiceItems.Columns["ProductID"].Visible = false;
            dgvInvoiceItems.Columns.Add("ProductName", "اسم المنتج");
            dgvInvoiceItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "الكمية" });
            dgvInvoiceItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "SalePrice", HeaderText = "السعر" });
            dgvInvoiceItems.Columns.Add("Total", "الإجمالي");
            dgvInvoiceItems.Columns["Total"].ReadOnly = true;
            dgvInvoiceItems.Columns["ProductName"].FillWeight = 40;
            dgvInvoiceItems.Columns["Quantity"].FillWeight = 15;
            dgvInvoiceItems.Columns["SalePrice"].FillWeight = 20;
            dgvInvoiceItems.Columns["Total"].FillWeight = 25;
            dgvInvoiceItems.CellValueChanged += DgvInvoiceItems_CellValueChanged;
            dgvInvoiceItems.RowsRemoved += (s, e) => CalculateTotals();
            dgvInvoiceItems.KeyDown += DgvInvoiceItems_KeyDown;

            pnlLeft.Controls.Add(dgvInvoiceItems);
            pnlLeft.Controls.Add(pnlTotals);
        }

        private void LoadInitialData()
        {
            try
            {
                DataTable dtCustomers = new DataTable();
                using (var adapter = new SqlDataAdapter("SELECT CustomerID, CustomerName FROM Customers ORDER BY CustomerName", AppSettings.ConnectionString)) { adapter.Fill(dtCustomers); }
                DataRow cashCustomerRow = dtCustomers.NewRow();
                cashCustomerRow["CustomerID"] = 0;
                cashCustomerRow["CustomerName"] = "عميل نقدي";
                dtCustomers.Rows.InsertAt(cashCustomerRow, 0);
                cmbCustomers.DisplayMember = "CustomerName";
                cmbCustomers.ValueMember = "CustomerID";
                cmbCustomers.DataSource = dtCustomers;
            }
            catch (Exception ex) { MessageBox.Show("فشل تحميل العملاء: " + ex.Message); }

            UpdateProductsCache();
        }

        private void UpdateProductsCache()
        {
            dtProducts.Clear();
            try
            {
                using (var adapter = new SqlDataAdapter("SELECT ProductID, ProductName, SalePrice, QuantityInStock FROM Products", AppSettings.ConnectionString)) { adapter.Fill(dtProducts); }
            }
            catch (Exception ex) { MessageBox.Show("فشل تحديث قائمة المنتجات: " + ex.Message); }
        }

        private void TxtProductSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            string searchText = txtProductSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText)) return;
            try
            {
                var productRow = dtProducts.AsEnumerable()
                    .FirstOrDefault(row =>
                        row.Field<string>("ProductName")!.Equals(searchText, StringComparison.OrdinalIgnoreCase) ||
                        row.Field<int>("ProductID").ToString() == searchText
                    );
                if (productRow != null) { AddProductToInvoice(productRow); }
                else { MessageBox.Show("لم يتم العثور على المنتج.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            catch (Exception ex) { MessageBox.Show("حدث خطأ أثناء البحث: " + ex.Message); }
            finally
            {
                txtProductSearch.Clear();
                txtProductSearch.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void AddProductToInvoice(DataRow productRow)
        {
            int productId = productRow.Field<int>("ProductID");
            string productName = productRow.Field<string>("ProductName")!;
            decimal salePrice = productRow.Field<decimal>("SalePrice");
            int stockQuantity = productRow.Field<int>("QuantityInStock");

            if (stockQuantity <= 0) { MessageBox.Show("كمية هذا المنتج في المخزن هي صفر.", "نفاد الكمية", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            foreach (DataGridViewRow row in dgvInvoiceItems.Rows)
            {
                if (Convert.ToInt32(row.Cells["ProductID"].Value) == productId)
                {
                    int currentQuantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                    if (currentQuantity + 1 > stockQuantity) { MessageBox.Show($"الكمية المطلوبة ({currentQuantity + 1}) أكبر من المتاحة ({stockQuantity}).", "كمية غير كافية"); return; }
                    row.Cells["Quantity"].Value = currentQuantity + 1;
                    return;
                }
            }
            dgvInvoiceItems.Rows.Add(productId, productName, 1, salePrice.ToString("0.00"), salePrice.ToString("0.00"));
        }

        private void DgvInvoiceItems_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == dgvInvoiceItems.Columns["Quantity"].Index || e.ColumnIndex == dgvInvoiceItems.Columns["SalePrice"].Index)
            {
                var row = dgvInvoiceItems.Rows[e.RowIndex];
                bool isQuantityValid = int.TryParse(Convert.ToString(row.Cells["Quantity"].Value), out int quantity);
                bool isPriceValid = decimal.TryParse(Convert.ToString(row.Cells["SalePrice"].Value), out decimal price);

                if (isQuantityValid)
                {
                    int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                    var productRow = dtProducts.AsEnumerable().First(r => r.Field<int>("ProductID") == productId);
                    int stockQuantity = productRow.Field<int>("QuantityInStock");
                    if (quantity > stockQuantity)
                    {
                        MessageBox.Show($"الكمية المطلوبة ({quantity}) أكبر من المتاحة ({stockQuantity}).", "كمية غير كافية");
                        row.Cells["Quantity"].Value = stockQuantity;
                        quantity = stockQuantity;
                    }
                }
                if (isQuantityValid && isPriceValid) { row.Cells["Total"].Value = (quantity * price).ToString("0.00"); CalculateTotals(); }
            }
        }

        private void CalculateTotals()
        {
            decimal grandTotal = 0;
            foreach (DataGridViewRow row in dgvInvoiceItems.Rows) { if (row.Cells["Total"].Value != null) grandTotal += Convert.ToDecimal(row.Cells["Total"].Value); }
            lblTotal.Text = grandTotal.ToString("N2");
            lblItemsCount.Text = $"عدد الأصناف: {dgvInvoiceItems.Rows.Count}";
        }

        private void DgvInvoiceItems_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dgvInvoiceItems.SelectedRows.Count > 0) { dgvInvoiceItems.Rows.Remove(dgvInvoiceItems.SelectedRows[0]); }
        }

        private void BtnPay_Click(object? sender, EventArgs e)
        {
            if (dgvInvoiceItems.Rows.Count == 0) { MessageBox.Show("لا يمكن حفظ فاتورة فارغة.", "فاتورة فارغة", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (cmbCustomers.SelectedValue == null) { MessageBox.Show("الرجاء تحديد العميل.", "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var confirmResult = MessageBox.Show($"الإجمالي المطلوب: {lblTotal.Text}\nهل تريد إتمام عملية البيع؟", "تأكيد الدفع", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.No) return;

            using (var connection = new SqlConnection(AppSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    string queryOrder = "INSERT INTO Orders (OrderDate, TotalAmount, CustomerID, InvoiceType) OUTPUT INSERTED.OrderID VALUES (GETDATE(), @Total, @CustomerID, 'Sale');";
                    int newOrderId;
                    using (var command = new SqlCommand(queryOrder, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@Total", Convert.ToDecimal(lblTotal.Text));
                        int customerId = Convert.ToInt32(cmbCustomers.SelectedValue);
                        if (customerId == 0) command.Parameters.AddWithValue("@CustomerID", DBNull.Value);
                        else command.Parameters.AddWithValue("@CustomerID", customerId);
                        newOrderId = (int)command.ExecuteScalar();
                    }

                    foreach (DataGridViewRow row in dgvInvoiceItems.Rows)
                    {
                        int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                        int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                        decimal salePrice = Convert.ToDecimal(row.Cells["SalePrice"].Value);

                        string queryDetails = "INSERT INTO Order_Details (OrderID, ProductID, Quantity, UnitPrice) VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice);";
                        using (var commandDetails = new SqlCommand(queryDetails, connection, transaction))
                        {
                            commandDetails.Parameters.AddWithValue("@OrderID", newOrderId);
                            commandDetails.Parameters.AddWithValue("@ProductID", productId);
                            commandDetails.Parameters.AddWithValue("@Quantity", quantity);
                            commandDetails.Parameters.AddWithValue("@UnitPrice", salePrice);
                            commandDetails.ExecuteNonQuery();
                        }

                        string queryUpdateStock = "UPDATE Products SET QuantityInStock = QuantityInStock - @Quantity WHERE ProductID = @ProductID;";
                        using (var commandUpdate = new SqlCommand(queryUpdateStock, connection, transaction))
                        {
                            commandUpdate.Parameters.AddWithValue("@Quantity", quantity);
                            commandUpdate.Parameters.AddWithValue("@ProductID", productId);
                            commandUpdate.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                    MessageBox.Show($"تم حفظ الفاتورة بنجاح!\nرقم الفاتورة: {newOrderId}", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetPOS();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("حدث خطأ فادح أثناء حفظ الفاتورة. تم التراجع عن العملية.\n" + ex.Message, "فشل الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ResetPOS()
        {
            dgvInvoiceItems.Rows.Clear();
            CalculateTotals();
            cmbCustomers.SelectedValue = 0;
            UpdateProductsCache();
            txtProductSearch.Focus();
        }
    }
}