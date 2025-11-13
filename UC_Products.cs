// ===================================================================================
// UserControl الخاص بإدارة المنتجات - الإصدار 4.2 (كامل الوظائف: عرض، إضافة، تعديل، حذف)
// ===================================================================================

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public class UC_Products : UserControl
    {
        private Button btnAdd = null!;
        private Button btnEdit = null!;
        private Button btnDelete = null!;
        private DataGridView dgvProducts = null!;

        public UC_Products()
        {
            SetupUI();
            LoadProducts();
        }

        private void SetupUI()
        {
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.Dock = DockStyle.Fill;

            Panel pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.FromArgb(37, 37, 38), Padding = new Padding(10) };

            dgvProducts = new DataGridView
            {
                Dock = DockStyle.Fill,
                ScrollBars = ScrollBars.Vertical,
                BackgroundColor = Color.FromArgb(45, 45, 48),
                ForeColor = Color.Black,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RightToLeft = RightToLeft.Yes,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(63, 63, 70), ForeColor = Color.White },
                DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.Gainsboro, Font = new Font("Segoe UI", 9F), SelectionBackColor = Color.CornflowerBlue },
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false
            };
            dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;

            this.Controls.Add(dgvProducts);
            this.Controls.Add(pnlBottom);

            btnAdd = CreateBottomButton("إضافة منتج جديد", DockStyle.Left);
            btnAdd.Click += BtnAdd_Click;
            pnlBottom.Controls.Add(btnAdd);

            btnEdit = CreateBottomButton("تعديل المنتج المحدد", DockStyle.Left);
            btnEdit.Click += BtnEdit_Click; // ربط زر التعديل بالحدث
            pnlBottom.Controls.Add(btnEdit);

            btnDelete = CreateBottomButton("حذف المنتج المحدد", DockStyle.Right);
            btnDelete.BackColor = Color.FromArgb(214, 48, 49);
            btnDelete.Click += BtnDelete_Click; // ربط زر الحذف بالحدث
            pnlBottom.Controls.Add(btnDelete);

            UpdateActionButtonsState(false);
        }

        private void DgvProducts_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0) UpdateActionButtonsState(true); else UpdateActionButtonsState(false);
        }

        private void UpdateActionButtonsState(bool isEnabled)
        {
            btnEdit.Enabled = isEnabled;
            btnDelete.Enabled = isEnabled;
        }

        private void LoadProducts()
        {
            string query = @"SELECT p.ProductID, p.ProductName, c.CategoryName, p.PurchasePrice, p.SalePrice, p.QuantityInStock, p.CategoryID 
                     FROM Products p 
                     LEFT JOIN Categories c ON p.CategoryID = c.CategoryID";
            try
            {
                DataTable dataTable = new DataTable();
                using (var adapter = new SqlDataAdapter(query, AppSettings.ConnectionString))
                {
                    adapter.Fill(dataTable);
                }
                dgvProducts.DataSource = dataTable;

                if (dgvProducts.Columns.Count > 0)
                {
                    dgvProducts.Columns["ProductID"].HeaderText = "الرقم التعريفي";
                    dgvProducts.Columns["ProductName"].HeaderText = "اسم المنتج";
                    dgvProducts.Columns["CategoryName"].HeaderText = "الصنف";
                    dgvProducts.Columns["PurchasePrice"].HeaderText = "سعر الشراء";
                    dgvProducts.Columns["SalePrice"].HeaderText = "سعر البيع";
                    dgvProducts.Columns["QuantityInStock"].HeaderText = "الكمية";
                    dgvProducts.Columns["CategoryID"].Visible = false; // إخفاء عمود الرقم التعريفي للصنف
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل البيانات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using (FrmAddEditProduct addForm = new FrmAddEditProduct())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0) return;

            var row = dgvProducts.SelectedRows[0];
            int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
            string name = Convert.ToString(row.Cells["ProductName"].Value)!;
            decimal price = Convert.ToDecimal(row.Cells["SalePrice"].Value);
            // التعامل مع سعر الشراء الذي قد يكون فارغًا (NULL)
            decimal? purchasePrice = row.Cells["PurchasePrice"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["PurchasePrice"].Value) : (decimal?)null;
            int quantity = Convert.ToInt32(row.Cells["QuantityInStock"].Value);
            object categoryId = row.Cells["CategoryID"].Value;

            using (FrmAddEditProduct editForm = new FrmAddEditProduct(productId, name, price, purchasePrice, quantity, categoryId))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد المنتج الذي تريد حذفه أولاً.", "لم يتم تحديد منتج", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dgvProducts.SelectedRows[0];
            int productIdToDelete = Convert.ToInt32(selectedRow.Cells["ProductID"].Value);
            string productName = Convert.ToString(selectedRow.Cells["ProductName"].Value) ?? "المنتج المحدد";

            string confirmationMessage = $"هل أنت متأكد أنك تريد حذف المنتج التالي؟\n\nالاسم: {productName}";
            var result = MessageBox.Show(confirmationMessage, "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.No) return;

            try
            {
                string connectionString = AppSettings.ConnectionString;
                string query = "DELETE FROM Products WHERE ProductID = @ProductID";
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductID", productIdToDelete);
                    connection.Open();
                    command.ExecuteNonQuery();
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حذف المنتج. \n" + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Button CreateBottomButton(string text, DockStyle dock)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = dock,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(0, 122, 204),
                Width = 180,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}