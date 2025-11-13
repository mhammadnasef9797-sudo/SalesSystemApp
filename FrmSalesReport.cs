// ===================================================================================
// فورم تقرير المبيعات والأرباح - منظومة المبيعات
// ===================================================================================

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmSalesReport : Form
    {
        private DateTimePicker dtpFrom = null!;
        private DateTimePicker dtpTo = null!;
        private Button btnSearch = null!;
        private DataGridView dgvSales = null!;
        private Label lblTotalSales = null!;
        private Label lblTotalCost = null!;
        private Label lblTotalProfit = null!;

        public FrmSalesReport()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "تقرير المبيعات والأرباح";
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(900, 600);

            // --- لوحة التحكم العلوية (فلاتر التاريخ والبحث) ---
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(10), RightToLeft = RightToLeft.Yes };
            Label lblFrom = new Label { Text = "من تاريخ:", AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 10F) };
            dtpFrom = new DateTimePicker { Font = new Font("Segoe UI", 10F), Format = DateTimePickerFormat.Short, Value = DateTime.Now.Date.AddDays(-7) }; // افتراضيًا: آخر 7 أيام
            Label lblTo = new Label { Text = "إلى تاريخ:", AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 10F) };
            dtpTo = new DateTimePicker { Font = new Font("Segoe UI", 10F), Format = DateTimePickerFormat.Short, Value = DateTime.Now.Date };
            btnSearch = new Button { Text = "بحث", Width = 100, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += BtnSearch_Click;

            // إضافة العناصر إلى لوحة التحكم مع فواصل
            pnlTop.Controls.Add(btnSearch);
            pnlTop.Controls.Add(new Label { Width = 20 });
            pnlTop.Controls.Add(dtpTo);
            pnlTop.Controls.Add(lblTo);
            pnlTop.Controls.Add(new Label { Width = 20 });
            pnlTop.Controls.Add(dtpFrom);
            pnlTop.Controls.Add(lblFrom);
            this.Controls.Add(pnlTop);

            // --- لوحة الإجماليات السفلية ---
            Panel pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.FromArgb(37, 37, 38), RightToLeft = RightToLeft.Yes };
            lblTotalSales = CreateTotalLabel("إجمالي المبيعات: 0.00", DockStyle.Right, Color.LightGreen);
            lblTotalCost = CreateTotalLabel("إجمالي التكلفة: 0.00", DockStyle.Right, Color.Orange);
            lblTotalProfit = CreateTotalLabel("صافي الربح: 0.00", DockStyle.Right, Color.Cyan);
            pnlBottom.Controls.Add(lblTotalProfit);
            pnlBottom.Controls.Add(lblTotalCost);
            pnlBottom.Controls.Add(lblTotalSales);
            this.Controls.Add(pnlBottom);

            // --- جدول عرض الفواتير ---
            dgvSales = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.Gainsboro,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RightToLeft = RightToLeft.Yes,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10F, FontStyle.Bold) }
            };
            this.Controls.Add(dgvSales);
            dgvSales.BringToFront();
        }

        private Label CreateTotalLabel(string text, DockStyle dock, Color color) => new Label
        {
            Text = text,
            Dock = dock,
            Width = 250,
            ForeColor = color,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            try
            {
                // -- الاستعلام الرئيسي لجلب تفاصيل المبيعات والأرباح --
                // هذا الاستعلام يربط 3 جداول معًا: الفواتير، تفاصيل الفواتير، والمنتجات
                string query = @"
                    SELECT 
                        o.OrderID, 
                        o.OrderDate, 
                        ISNULL(c.CustomerName, 'عميل نقدي') AS CustomerName,
                        p.ProductName, 
                        od.Quantity, 
                        od.UnitPrice, 
                        (od.Quantity * od.UnitPrice) AS SaleTotal,
                        (od.Quantity * ISNULL(p.PurchasePrice, 0)) AS CostTotal
                    FROM Orders o
                    JOIN Order_Details od ON o.OrderID = od.OrderID
                    JOIN Products p ON od.ProductID = p.ProductID
                    LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                    WHERE o.InvoiceType = 'Sale' 
                      AND o.OrderDate BETWEEN @FromDate AND @ToDate
                    ORDER BY o.OrderDate DESC";

                DataTable dt = new DataTable();
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    // إضافة باراميترات التاريخ لتجنب الحقن البرمجي
                    command.Parameters.AddWithValue("@FromDate", dtpFrom.Value.Date);
                    // نضيف يومًا واحدًا لتاريخ "إلى" ليشمل كل ساعات اليوم الأخير
                    command.Parameters.AddWithValue("@ToDate", dtpTo.Value.Date.AddDays(1));

                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
                dgvSales.DataSource = dt;

                // تعديل أسماء الأعمدة
                if (dgvSales.Columns.Count > 0)
                {
                    dgvSales.Columns["OrderID"].HeaderText = "رقم الفاتورة";
                    dgvSales.Columns["OrderDate"].HeaderText = "تاريخ الفاتورة";
                    dgvSales.Columns["CustomerName"].HeaderText = "اسم العميل";
                    dgvSales.Columns["ProductName"].HeaderText = "المنتج";
                    dgvSales.Columns["Quantity"].HeaderText = "الكمية";
                    dgvSales.Columns["UnitPrice"].HeaderText = "سعر البيع";
                    dgvSales.Columns["SaleTotal"].HeaderText = "إجمالي البيع";
                    dgvSales.Columns["CostTotal"].HeaderText = "إجمالي التكلفة";
                }

                // حساب الإجماليات
                decimal totalSales = dt.AsEnumerable().Sum(row => row.Field<decimal>("SaleTotal"));
                decimal totalCost = dt.AsEnumerable().Sum(row => row.Field<decimal>("CostTotal"));
                decimal totalProfit = totalSales - totalCost;

                lblTotalSales.Text = $"إجمالي المبيعات: {totalSales:N2}";
                lblTotalCost.Text = $"إجمالي التكلفة: {totalCost:N2}";
                lblTotalProfit.Text = $"صافي الربح: {totalProfit:N2}";

            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل التقرير: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}