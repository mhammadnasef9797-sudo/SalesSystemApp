// ===================================================================================
// فورم كشف حساب عميل - منظومة المبيعات
// ===================================================================================

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmCustomerStatement : Form
    {
        private ComboBox cmbCustomers = null!;
        private Button btnSearch = null!;
        private DataGridView dgvInvoices = null!;
        private Label lblTotalDue = null!;

        public FrmCustomerStatement()
        {
            InitializeComponent();
            SetupUI();
            LoadCustomers();
        }

        private void SetupUI()
        {
            this.Text = "كشف حساب عميل";
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(800, 500);

            // --- لوحة التحكم العلوية ---
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(10), RightToLeft = RightToLeft.Yes };
            Label lblCustomer = new Label { Text = "اختر العميل:", AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 10F) };
            cmbCustomers = new ComboBox { Width = 300, Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };
            btnSearch = new Button { Text = "عرض الكشف", Width = 120, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += BtnSearch_Click;

            pnlTop.Controls.Add(btnSearch);
            pnlTop.Controls.Add(new Label { Width = 20 });
            pnlTop.Controls.Add(cmbCustomers);
            pnlTop.Controls.Add(lblCustomer);
            this.Controls.Add(pnlTop);

            // --- لوحة الإجمالي السفلي ---
            Panel pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 50, BackColor = Color.FromArgb(37, 37, 38) };
            lblTotalDue = new Label { Text = "إجمالي الديون: 0.00", Dock = DockStyle.Fill, ForeColor = Color.OrangeRed, Font = new Font("Segoe UI", 16F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
            pnlBottom.Controls.Add(lblTotalDue);
            this.Controls.Add(pnlBottom);

            // --- جدول عرض الفواتير ---
            dgvInvoices = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.Gainsboro,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RightToLeft = RightToLeft.Yes,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10F, FontStyle.Bold) }
            };
            this.Controls.Add(dgvInvoices);
            dgvInvoices.BringToFront();
        }

        private void LoadCustomers()
        {
            try
            {
                DataTable dt = new DataTable();
                using (var adapter = new SqlDataAdapter("SELECT CustomerID, CustomerName FROM Customers ORDER BY CustomerName", AppSettings.ConnectionString))
                {
                    adapter.Fill(dt);
                }
                cmbCustomers.DisplayMember = "CustomerName";
                cmbCustomers.ValueMember = "CustomerID";
                cmbCustomers.DataSource = dt;
                if (cmbCustomers.Items.Count > 0) cmbCustomers.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("فشل تحميل العملاء: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            if (cmbCustomers.SelectedValue == null)
            {
                MessageBox.Show("الرجاء اختيار عميل أولاً.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int customerId = Convert.ToInt32(cmbCustomers.SelectedValue);

                // -- استعلام لجلب كل فواتير المبيعات الخاصة بعميل معين --
                string query = @"
                    SELECT 
                        OrderID, 
                        OrderDate, 
                        TotalAmount
                    FROM Orders
                    WHERE InvoiceType = 'Sale' AND CustomerID = @CustomerID
                    ORDER BY OrderDate DESC";

                DataTable dt = new DataTable();
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerID", customerId);
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
                dgvInvoices.DataSource = dt;

                // تعديل أسماء الأعمدة
                if (dgvInvoices.Columns.Count > 0)
                {
                    dgvInvoices.Columns["OrderID"].HeaderText = "رقم الفاتورة";
                    dgvInvoices.Columns["OrderDate"].HeaderText = "تاريخ الفاتورة";
                    dgvInvoices.Columns["TotalAmount"].HeaderText = "قيمة الفاتورة";
                }

                // حساب إجمالي الديون
                decimal totalDue = dt.AsEnumerable().Sum(row => row.Field<decimal>("TotalAmount"));
                lblTotalDue.Text = $"إجمالي الديون: {totalDue:N2}";

            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل كشف الحساب: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}