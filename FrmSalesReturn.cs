// ===================================================================================
// فورم إرجاع المبيعات - منظومة المبيعات
// ===================================================================================

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmSalesReturn : Form
    {
        private TextBox txtInvoiceId = null!;
        private Button btnFindInvoice = null!;
        private DataGridView dgvInvoiceItems = null!;
        private Button btnReturnSelected = null!;

        public FrmSalesReturn()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "إرجاع المبيعات";
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(800, 500);

            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(10), RightToLeft = RightToLeft.Yes };
            Label lblInvoiceId = new Label { Text = "أدخل رقم فاتورة المبيعات:", AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 10F) };
            txtInvoiceId = new TextBox { Width = 200, Font = new Font("Segoe UI", 10F) };
            btnFindInvoice = new Button { Text = "بحث", Width = 100, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnFindInvoice.Click += BtnFindInvoice_Click;

            pnlTop.Controls.Add(btnFindInvoice);
            pnlTop.Controls.Add(txtInvoiceId);
            pnlTop.Controls.Add(lblInvoiceId);
            this.Controls.Add(pnlTop);

            btnReturnSelected = new Button { Dock = DockStyle.Bottom, Text = "تنفيذ إرجاع الأصناف المحددة", Height = 50, BackColor = Color.FromArgb(214, 48, 49), ForeColor = Color.White, Font = new Font("Segoe UI", 12F, FontStyle.Bold), Enabled = false };
            btnReturnSelected.Click += BtnReturnSelected_Click;
            this.Controls.Add(btnReturnSelected);

            dgvInvoiceItems = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                BackgroundColor = Color.Gainsboro,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RightToLeft = RightToLeft.Yes,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10F, FontStyle.Bold) }
            };
            this.Controls.Add(dgvInvoiceItems);
            dgvInvoiceItems.BringToFront();
        }

        private void BtnFindInvoice_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtInvoiceId.Text, out int orderId))
            {
                MessageBox.Show("الرجاء إدخال رقم فاتورة صحيح.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = @"
                    SELECT 
                        od.ProductID,
                        p.ProductName,
                        od.Quantity,
                        od.UnitPrice
                    FROM Order_Details od
                    JOIN Products p ON od.ProductID = p.ProductID
                    JOIN Orders o ON od.OrderID = o.OrderID
                    WHERE od.OrderID = @OrderID AND o.InvoiceType = 'Sale'";

                DataTable dt = new DataTable();
                using (var adapter = new SqlDataAdapter(query, AppSettings.ConnectionString))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@OrderID", orderId);
                    adapter.Fill(dt);
                }

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("لم يتم العثور على فاتورة مبيعات بهذا الرقم.", "غير موجود", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    btnReturnSelected.Enabled = false;
                    dgvInvoiceItems.DataSource = null;
                }
                else
                {
                    dgvInvoiceItems.DataSource = dt;
                    btnReturnSelected.Enabled = true;
                    // تعديل أسماء الأعمدة
                    dgvInvoiceItems.Columns["ProductID"].HeaderText = "رقم المنتج";
                    dgvInvoiceItems.Columns["ProductName"].HeaderText = "اسم المنتج";
                    dgvInvoiceItems.Columns["Quantity"].HeaderText = "الكمية المباعة";
                    dgvInvoiceItems.Columns["UnitPrice"].HeaderText = "سعر البيع";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل البحث عن الفاتورة: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReturnSelected_Click(object? sender, EventArgs e)
        {
            if (dgvInvoiceItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد منتج واحد على الأقل لإرجاعه.", "لم يتم التحديد", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("هل أنت متأكد من إرجاع المنتجات المحددة إلى المخزون؟", "تأكيد الإرجاع", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.No) return;

            int orderId = int.Parse(txtInvoiceId.Text);

            using (var connection = new SqlConnection(AppSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    foreach (DataGridViewRow row in dgvInvoiceItems.SelectedRows)
                    {
                        int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                        int quantityToReturn = Convert.ToInt32(row.Cells["Quantity"].Value);

                        // 1. إضافة سجل في جدول المرتجعات
                        string queryReturn = "INSERT INTO Returns (OriginalOrderID, ProductID, Quantity) VALUES (@OrderID, @ProductID, @Quantity)";
                        using (var cmdReturn = new SqlCommand(queryReturn, connection, transaction))
                        {
                            cmdReturn.Parameters.AddWithValue("@OrderID", orderId);
                            cmdReturn.Parameters.AddWithValue("@ProductID", productId);
                            cmdReturn.Parameters.AddWithValue("@Quantity", quantityToReturn);
                            cmdReturn.ExecuteNonQuery();
                        }

                        // 2. تحديث المخزون (إعادة الكمية)
                        string queryStock = "UPDATE Products SET QuantityInStock = QuantityInStock + @Quantity WHERE ProductID = @ProductID";
                        using (var cmdStock = new SqlCommand(queryStock, connection, transaction))
                        {
                            cmdStock.Parameters.AddWithValue("@Quantity", quantityToReturn);
                            cmdStock.Parameters.AddWithValue("@ProductID", productId);
                            cmdStock.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    MessageBox.Show("تمت عملية الإرجاع وتحديث المخزون بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("فشل تنفيذ عملية الإرجاع: " + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}