// ===================================================================================
// فورم تقرير المخزون المتقدم - منظومة المبيعات
// ===================================================================================

using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmInventoryReport : Form
    {
        private DataGridView dgvInventory = null!;
        private Label lblTotalPurchaseValue = null!;
        private Label lblTotalSaleValue = null!;

        public FrmInventoryReport()
        {
            InitializeComponent();
            SetupUI();
            LoadInventoryData();
        }

        private void SetupUI()
        {
            this.Text = "تقرير المخزون وقيمته";
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(900, 600);

            // --- لوحة الإجماليات السفلية ---
            Panel pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.FromArgb(37, 37, 38), RightToLeft = RightToLeft.Yes };
            lblTotalPurchaseValue = CreateTotalLabel("إجمالي قيمة المخزون (شراء): 0.00", DockStyle.Right, Color.Orange);
            lblTotalSaleValue = CreateTotalLabel("إجمالي قيمة المخزون (بيع): 0.00", DockStyle.Right, Color.LightGreen);
            pnlBottom.Controls.Add(lblTotalSaleValue);
            pnlBottom.Controls.Add(lblTotalPurchaseValue);
            this.Controls.Add(pnlBottom);

            // --- جدول عرض المخزون ---
            dgvInventory = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.Gainsboro,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RightToLeft = RightToLeft.Yes,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10F, FontStyle.Bold) }
            };
            this.Controls.Add(dgvInventory);
        }

        private void LoadInventoryData()
        {
            try
            {
                // -- استعلام لجلب بيانات المخزون مع حساب القيم --
                string query = @"
                    SELECT 
                        p.ProductID,
                        p.ProductName,
                        c.CategoryName,
                        p.QuantityInStock,
                        p.PurchasePrice,
                        p.SalePrice,
                        (p.QuantityInStock * ISNULL(p.PurchasePrice, 0)) AS TotalPurchaseValue,
                        (p.QuantityInStock * p.SalePrice) AS TotalSaleValue
                    FROM Products p
                    LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                    ORDER BY p.ProductName";

                DataTable dt = new DataTable();
                using (var adapter = new SqlDataAdapter(query, AppSettings.ConnectionString))
                {
                    adapter.Fill(dt);
                }
                dgvInventory.DataSource = dt;

                // تعديل أسماء الأعمدة
                if (dgvInventory.Columns.Count > 0)
                {
                    dgvInventory.Columns["ProductID"].HeaderText = "الرقم";
                    dgvInventory.Columns["ProductName"].HeaderText = "اسم المنتج";
                    dgvInventory.Columns["CategoryName"].HeaderText = "الصنف";
                    dgvInventory.Columns["QuantityInStock"].HeaderText = "الكمية الحالية";
                    dgvInventory.Columns["PurchasePrice"].HeaderText = "سعر الشراء";
                    dgvInventory.Columns["SalePrice"].HeaderText = "سعر البيع";
                    dgvInventory.Columns["TotalPurchaseValue"].HeaderText = "القيمة (شراء)";
                    dgvInventory.Columns["TotalSaleValue"].HeaderText = "القيمة (بيع)";
                }

                // حساب الإجماليات النهائية
                decimal totalPurchase = dt.AsEnumerable().Sum(row => row.Field<decimal>("TotalPurchaseValue"));
                decimal totalSale = dt.AsEnumerable().Sum(row => row.Field<decimal>("TotalSaleValue"));

                lblTotalPurchaseValue.Text = $"إجمالي قيمة المخزون (شراء): {totalPurchase:N2}";
                lblTotalSaleValue.Text = $"إجمالي قيمة المخزون (بيع): {totalSale:N2}";

            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل تقرير المخزون: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Label CreateTotalLabel(string text, DockStyle dock, Color color) => new Label
        {
            Text = text,
            Dock = dock,
            Width = 350,
            ForeColor = color,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };
    }
}