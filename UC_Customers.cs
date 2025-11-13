// ===================================================================================
// UserControl الخاص بإدارة العملاء (Customers) - منظومة المبيعات
// ===================================================================================

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class UC_Customers : UserControl
    {
        private DataGridView dgvCustomers = null!;
        private Button btnAdd = null!;
        private Button btnEdit = null!;
        private Button btnDelete = null!;

        public UC_Customers()
        {
            SetupUI();
            LoadCustomers();
        }

        private void SetupUI()
        {
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.Dock = DockStyle.Fill;

            // --- الشريط السفلي ---
            Panel pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.FromArgb(37, 37, 38), Padding = new Padding(10) };

            // --- جدول عرض العملاء ---
            dgvCustomers = new DataGridView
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
            dgvCustomers.SelectionChanged += (s, e) => UpdateActionButtonsState(dgvCustomers.SelectedRows.Count > 0);

            // --- إضافة العناصر للواجهة ---
            this.Controls.Add(dgvCustomers);
            this.Controls.Add(pnlBottom);

            // --- إضافة الأزرار للشريط السفلي ---
            btnAdd = CreateBottomButton("إضافة عميل جديد", DockStyle.Left);
            btnAdd.Click += BtnAdd_Click;
            pnlBottom.Controls.Add(btnAdd);

            btnEdit = CreateBottomButton("تعديل العميل المحدد", DockStyle.Left);
            pnlBottom.Controls.Add(btnEdit);

            btnDelete = CreateBottomButton("حذف العميل المحدد", DockStyle.Right);
            btnDelete.BackColor = Color.FromArgb(214, 48, 49);
            pnlBottom.Controls.Add(btnDelete);

            UpdateActionButtonsState(false);
        }

        private void UpdateActionButtonsState(bool isEnabled)
        {
            btnEdit.Enabled = isEnabled;
            btnDelete.Enabled = isEnabled;
        }

        private void LoadCustomers()
        {
            try
            {
                string query = "SELECT CustomerID, CustomerName, Phone, Email, Address FROM Customers";
                DataTable dt = new DataTable();
                using (var adapter = new SqlDataAdapter(query, AppSettings.ConnectionString))
                {
                    adapter.Fill(dt);
                }
                dgvCustomers.DataSource = dt;

                if (dgvCustomers.Columns.Count > 0)
                {
                    dgvCustomers.Columns["CustomerID"].HeaderText = "الرقم التعريفي";
                    dgvCustomers.Columns["CustomerName"].HeaderText = "اسم العميل";
                    dgvCustomers.Columns["Phone"].HeaderText = "رقم الهاتف";
                    dgvCustomers.Columns["Email"].HeaderText = "البريد الإلكتروني";
                    dgvCustomers.Columns["Address"].HeaderText = "العنوان";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل بيانات العملاء: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            // نفتح فورم إضافة العميل
            using (FrmAddEditCustomer addForm = new FrmAddEditCustomer())
            {
                // إذا أغلق المستخدم الفورم بالضغط على "حفظ"، نقوم بتحديث الجدول
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadCustomers();
                }
            }
        }
    }
}