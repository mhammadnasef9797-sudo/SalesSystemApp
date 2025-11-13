// ===================================================================================
// UserControl الخاص بإدارة الموردين - الإصدار 2.0 (كامل الوظائف)
// ===================================================================================

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class UC_Suppliers : UserControl
    {
        private DataGridView dgvSuppliers = null!;
        private Button btnAdd = null!;
        private Button btnEdit = null!;
        private Button btnDelete = null!;

        public UC_Suppliers()
        {
            InitializeComponent();
            SetupUI();
            LoadSuppliers();
        }

        private void SetupUI()
        {
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.Dock = DockStyle.Fill;
            Panel pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.FromArgb(37, 37, 38), Padding = new Padding(10) };

            dgvSuppliers = new DataGridView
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
            dgvSuppliers.SelectionChanged += (s, e) => UpdateActionButtonsState(dgvSuppliers.SelectedRows.Count > 0);

            this.Controls.Add(dgvSuppliers);
            this.Controls.Add(pnlBottom);

            btnAdd = CreateBottomButton("إضافة مورد جديد", DockStyle.Left);
            btnAdd.Click += BtnAdd_Click; // --== الربط هنا ==--
            pnlBottom.Controls.Add(btnAdd);

            btnEdit = CreateBottomButton("تعديل المورد المحدد", DockStyle.Left);
            btnEdit.Click += BtnEdit_Click; // --== الربط هنا ==--
            pnlBottom.Controls.Add(btnEdit);

            btnDelete = CreateBottomButton("حذف المورد المحدد", DockStyle.Right);
            btnDelete.BackColor = Color.FromArgb(214, 48, 49);
            btnDelete.Click += BtnDelete_Click; // --== الربط هنا ==--
            pnlBottom.Controls.Add(btnDelete);

            UpdateActionButtonsState(false);
        }

        private void UpdateActionButtonsState(bool isEnabled) { btnEdit.Enabled = isEnabled; btnDelete.Enabled = isEnabled; }

        private void LoadSuppliers()
        {
            try
            {
                string query = "SELECT SupplierID, SupplierName, Phone, Email, Address FROM Suppliers";
                DataTable dt = new DataTable();
                using (var adapter = new SqlDataAdapter(query, AppSettings.ConnectionString)) { adapter.Fill(dt); }
                dgvSuppliers.DataSource = dt;
                if (dgvSuppliers.Columns.Count > 0)
                {
                    dgvSuppliers.Columns["SupplierID"].HeaderText = "الرقم التعريفي";
                    dgvSuppliers.Columns["SupplierName"].HeaderText = "اسم المورد";
                    dgvSuppliers.Columns["Phone"].HeaderText = "رقم الهاتف";
                    dgvSuppliers.Columns["Email"].HeaderText = "البريد الإلكتروني";
                    dgvSuppliers.Columns["Address"].HeaderText = "العنوان";
                }
            }
            catch (Exception ex) { MessageBox.Show("فشل تحميل بيانات الموردين: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using (FrmAddEditSupplier addForm = new FrmAddEditSupplier())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadSuppliers();
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count == 0) return;

            var row = dgvSuppliers.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["SupplierID"].Value);
            string name = Convert.ToString(row.Cells["SupplierName"].Value) ?? "";
            string phone = Convert.ToString(row.Cells["Phone"].Value) ?? "";
            string email = Convert.ToString(row.Cells["Email"].Value) ?? "";
            string address = Convert.ToString(row.Cells["Address"].Value) ?? "";

            using (FrmAddEditSupplier editForm = new FrmAddEditSupplier(id, name, phone, email, address))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadSuppliers();
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count == 0) return;

            var row = dgvSuppliers.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["SupplierID"].Value);
            string name = Convert.ToString(row.Cells["SupplierName"].Value) ?? "المورد المحدد";

            var result = MessageBox.Show($"هل أنت متأكد من حذف المورد التالي؟\n\nالاسم: {name}", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No) return;

            try
            {
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                using (var command = new SqlCommand("DELETE FROM Suppliers WHERE SupplierID = @ID", connection))
                {
                    command.Parameters.AddWithValue("@ID", id);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                LoadSuppliers();
            }
            catch (Exception ex) { MessageBox.Show("فشل حذف المورد: " + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error); }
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