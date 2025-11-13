// ===================================================================================
// فورم فاتورة المشتريات - الإصدار 3.0 (النهائي - مع منطق الحفظ وتحديث المخزون)
// ===================================================================================

using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmPurchaseInvoice : Form
    {
        // --- تعريف مكونات الواجهة ---
        private ComboBox cmbSuppliers = null!;
        private TextBox txtProductSearch = null!;
        private ListBox lstSearchResults = null!;
        private DataGridView dgvInvoiceItems = null!;
        private Button btnSaveInvoice = null!;
        private Label lblTotal = null!;

        private DataTable dtProducts = new DataTable();

        public FrmPurchaseInvoice()
        {
            InitializeComponent();
            SetupUI();
            LoadInitialData();
        }

        private void SetupUI()
        {
            this.Text = "فاتورة مشتريات جديدة";
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 80, Padding = new Padding(10) };
            this.Controls.Add(pnlTop);

            Panel pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.FromArgb(37, 37, 38) };
            btnSaveInvoice = new Button { Text = "حفظ الفاتورة", Dock = DockStyle.Left, Width = 200, Font = new Font("Segoe UI", 12F, FontStyle.Bold), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSaveInvoice.FlatAppearance.BorderSize = 0;
            btnSaveInvoice.Click += BtnSaveInvoice_Click; // -- ربط زر الحفظ --
            lblTotal = new Label { Text = "الإجمالي: 0.00", Dock = DockStyle.Right, Width = 300, Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter };
            pnlBottom.Controls.Add(btnSaveInvoice);
            pnlBottom.Controls.Add(lblTotal);
            this.Controls.Add(pnlBottom);

            dgvInvoiceItems = new DataGridView
            {
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.Yes,
                AllowUserToAddRows = false,
                BackgroundColor = Color.Gainsboro,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10F, FontStyle.Bold) }
            };
            dgvInvoiceItems.Columns.Add("ProductID", "الرقم");
            dgvInvoiceItems.Columns.Add("ProductName", "اسم المنتج");
            dgvInvoiceItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "الكمية" });
            dgvInvoiceItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "PurchasePrice", HeaderText = "سعر الشراء" });
            dgvInvoiceItems.Columns.Add("Total", "الإجمالي الفرعي");
            dgvInvoiceItems.Columns["ProductID"].ReadOnly = true;
            dgvInvoiceItems.Columns["ProductName"].ReadOnly = true;
            dgvInvoiceItems.Columns["Total"].ReadOnly = true;
            dgvInvoiceItems.CellValueChanged += DgvInvoiceItems_CellValueChanged;
            this.Controls.Add(dgvInvoiceItems);
            dgvInvoiceItems.BringToFront();

            Label lblSupplier = new Label { Text = "المورد:", Dock = DockStyle.Right, Width = 80, ForeColor = Color.White, Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleCenter };
            cmbSuppliers = new ComboBox { Dock = DockStyle.Right, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            Label lblSearch = new Label { Text = "ابحث عن منتج:", Dock = DockStyle.Left, Width = 120, ForeColor = Color.White, Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleCenter };
            txtProductSearch = new TextBox { Dock = DockStyle.Left, Width = 300, Font = new Font("Segoe UI", 10F) };
            txtProductSearch.TextChanged += TxtProductSearch_TextChanged;
            txtProductSearch.KeyDown += TxtProductSearch_KeyDown;
            lstSearchResults = new ListBox { Visible = false, Width = 300, Height = 150, Location = new Point(pnlTop.Left + 130, pnlTop.Top + 40) };
            lstSearchResults.DoubleClick += LstSearchResults_DoubleClick;
            lstSearchResults.KeyDown += LstSearchResults_KeyDown;
            pnlTop.Controls.Add(lblSupplier);
            pnlTop.Controls.Add(cmbSuppliers);
            pnlTop.Controls.Add(new Label { Width = 50, Dock = DockStyle.Right });
            pnlTop.Controls.Add(txtProductSearch);
            pnlTop.Controls.Add(lblSearch);
            this.Controls.Add(lstSearchResults);
            lstSearchResults.BringToFront();
        }

        private void LoadInitialData()
        {
            try
            {
                DataTable dtSuppliers = new DataTable();
                using (var adapter = new SqlDataAdapter("SELECT SupplierID, SupplierName FROM Suppliers", AppSettings.ConnectionString)) { adapter.Fill(dtSuppliers); }
                cmbSuppliers.DisplayMember = "SupplierName";
                cmbSuppliers.ValueMember = "SupplierID";
                cmbSuppliers.DataSource = dtSuppliers;
                if (cmbSuppliers.Items.Count > 0) cmbSuppliers.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("فشل تحميل الموردين: " + ex.Message); }

            try
            {
                using (var adapter = new SqlDataAdapter("SELECT ProductID, ProductName FROM Products", AppSettings.ConnectionString)) { adapter.Fill(dtProducts); }
            }
            catch (Exception ex) { MessageBox.Show("فشل تحميل المنتجات: " + ex.Message); }
        }

        private void TxtProductSearch_TextChanged(object? sender, EventArgs e)
        {
            string searchText = txtProductSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText)) { lstSearchResults.Visible = false; return; }
            try
            {
                var searchResults = dtProducts.AsEnumerable().Where(row => row.Field<string>("ProductName")!.Contains(searchText, StringComparison.OrdinalIgnoreCase)).CopyToDataTable();
                if (searchResults.Rows.Count > 0)
                {
                    lstSearchResults.DataSource = searchResults;
                    lstSearchResults.DisplayMember = "ProductName";
                    lstSearchResults.ValueMember = "ProductID";
                    lstSearchResults.Visible = true;
                }
                else { lstSearchResults.Visible = false; }
            }
            catch (InvalidOperationException) { lstSearchResults.Visible = false; }
        }

        private void TxtProductSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && lstSearchResults.Visible)
            {
                lstSearchResults.Focus();
                if (lstSearchResults.Items.Count > 0) lstSearchResults.SelectedIndex = 0;
            }
            else if (e.KeyCode == Keys.Enter && lstSearchResults.Visible && lstSearchResults.SelectedIndex != -1)
            {
                AddSelectedProductToInvoice();
                e.SuppressKeyPress = true;
            }
        }

        private void LstSearchResults_DoubleClick(object? sender, EventArgs e) { AddSelectedProductToInvoice(); }
        private void LstSearchResults_KeyDown(object? sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { AddSelectedProductToInvoice(); } }

        private void AddSelectedProductToInvoice()
        {
            if (lstSearchResults.SelectedValue == null) return;
            int productId = Convert.ToInt32(lstSearchResults.SelectedValue);
            string productName = lstSearchResults.Text;
            foreach (DataGridViewRow row in dgvInvoiceItems.Rows) { if (Convert.ToInt32(row.Cells["ProductID"].Value) == productId) { MessageBox.Show("هذا المنتج مضاف بالفعل إلى الفاتورة.", "منتج مكرر"); return; } }
            dgvInvoiceItems.Rows.Add(productId, productName, 1, "0.00", "0.00");
            lstSearchResults.Visible = false;
            txtProductSearch.Clear();
            txtProductSearch.Focus();
        }

        private void DgvInvoiceItems_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == dgvInvoiceItems.Columns["Quantity"].Index || e.ColumnIndex == dgvInvoiceItems.Columns["PurchasePrice"].Index)
            {
                var row = dgvInvoiceItems.Rows[e.RowIndex];
                bool isQuantityValid = int.TryParse(Convert.ToString(row.Cells["Quantity"].Value), out int quantity);
                bool isPriceValid = decimal.TryParse(Convert.ToString(row.Cells["PurchasePrice"].Value), out decimal price);
                if (isQuantityValid && isPriceValid) { row.Cells["Total"].Value = (quantity * price).ToString("0.00"); CalculateGrandTotal(); }
            }
        }

        private void CalculateGrandTotal()
        {
            decimal grandTotal = 0;
            foreach (DataGridViewRow row in dgvInvoiceItems.Rows) { if (row.Cells["Total"].Value != null) grandTotal += Convert.ToDecimal(row.Cells["Total"].Value); }
            lblTotal.Text = $"الإجمالي: {grandTotal:0.00}";
        }

        // ---== دالة حفظ الفاتورة الكاملة ==---
        private void BtnSaveInvoice_Click(object? sender, EventArgs e)
        {
            if (cmbSuppliers.SelectedValue == null) { MessageBox.Show("الرجاء اختيار مورد لهذه الفاتورة.", "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (dgvInvoiceItems.Rows.Count == 0) { MessageBox.Show("لا يمكن حفظ فاتورة فارغة. الرجاء إضافة منتجات أولاً.", "فاتورة فارغة", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            using (var connection = new SqlConnection(AppSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    string queryOrder = "INSERT INTO Orders (OrderDate, TotalAmount, SupplierID, InvoiceType) OUTPUT INSERTED.OrderID VALUES (GETDATE(), @Total, @SupplierID, 'Purchase');";
                    int newOrderId;
                    using (var command = new SqlCommand(queryOrder, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@Total", Convert.ToDecimal(lblTotal.Text.Split(':')[1]));
                        command.Parameters.AddWithValue("@SupplierID", cmbSuppliers.SelectedValue);
                        newOrderId = (int)command.ExecuteScalar();
                    }

                    foreach (DataGridViewRow row in dgvInvoiceItems.Rows)
                    {
                        int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                        int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                        decimal purchasePrice = Convert.ToDecimal(row.Cells["PurchasePrice"].Value);

                        string queryDetails = "INSERT INTO Order_Details (OrderID, ProductID, Quantity, UnitPrice) VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice);";
                        using (var commandDetails = new SqlCommand(queryDetails, connection, transaction))
                        {
                            commandDetails.Parameters.AddWithValue("@OrderID", newOrderId);
                            commandDetails.Parameters.AddWithValue("@ProductID", productId);
                            commandDetails.Parameters.AddWithValue("@Quantity", quantity);
                            commandDetails.Parameters.AddWithValue("@UnitPrice", purchasePrice);
                            commandDetails.ExecuteNonQuery();
                        }

                        string queryUpdateStock = "UPDATE Products SET QuantityInStock = QuantityInStock + @Quantity, PurchasePrice = @PurchasePrice WHERE ProductID = @ProductID;";
                        using (var commandUpdate = new SqlCommand(queryUpdateStock, connection, transaction))
                        {
                            commandUpdate.Parameters.AddWithValue("@Quantity", quantity);
                            commandUpdate.Parameters.AddWithValue("@PurchasePrice", purchasePrice);
                            commandUpdate.Parameters.AddWithValue("@ProductID", productId);
                            commandUpdate.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    MessageBox.Show("تم حفظ فاتورة المشتريات وتحديث المخزون بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("حدث خطأ فادح أثناء حفظ الفاتورة. لم يتم حفظ أي بيانات.\n" + ex.Message, "فشل الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}