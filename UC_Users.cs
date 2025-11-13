// ===================================================================================
// UserControl الخاص بإدارة المستخدمين - الإصدار 1.0 (كامل الوظائف)
// ===================================================================================

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class UC_Users : UserControl
    {
        private DataGridView dgvUsers = null!;
        private Button btnAdd = null!;
        private Button btnEdit = null!;
        private Button btnDelete = null!;

        public UC_Users()
        {
            InitializeComponent();
            SetupUI();
            LoadUsers();
        }

        private void SetupUI()
        {
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.Dock = DockStyle.Fill;
            Panel pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.FromArgb(37, 37, 38), Padding = new Padding(10) };

            dgvUsers = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RightToLeft = RightToLeft.Yes,
                BackgroundColor = Color.Gainsboro,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10F, FontStyle.Bold) },
                DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 9F) }
            };
            dgvUsers.SelectionChanged += (s, e) => UpdateActionButtonsState(dgvUsers.SelectedRows.Count > 0);

            this.Controls.Add(dgvUsers);
            this.Controls.Add(pnlBottom);

            btnAdd = CreateBottomButton("إضافة مستخدم جديد", DockStyle.Left);
            btnAdd.Click += (s, e) => OpenAddEditForm();

            btnEdit = CreateBottomButton("تعديل المستخدم المحدد", DockStyle.Left);
            btnEdit.Click += (s, e) => OpenAddEditForm(GetCurrentUserId());

            btnDelete = CreateBottomButton("حذف المستخدم المحدد", DockStyle.Right);
            btnDelete.BackColor = Color.FromArgb(214, 48, 49);
            btnDelete.Click += BtnDelete_Click;

            pnlBottom.Controls.Add(btnAdd);
            pnlBottom.Controls.Add(btnEdit);
            pnlBottom.Controls.Add(btnDelete);

            UpdateActionButtonsState(false);
        }

        private void LoadUsers()
        {
            try
            {
                string query = "SELECT UserID, Username, FullName, Role FROM Users";
                DataTable dt = new DataTable();
                using (var adapter = new SqlDataAdapter(query, AppSettings.ConnectionString)) { adapter.Fill(dt); }
                dgvUsers.DataSource = dt;
                if (dgvUsers.Columns.Count > 0)
                {
                    dgvUsers.Columns["UserID"].HeaderText = "الرقم";
                    dgvUsers.Columns["Username"].HeaderText = "اسم المستخدم";
                    dgvUsers.Columns["FullName"].HeaderText = "الاسم الكامل";
                    dgvUsers.Columns["Role"].HeaderText = "الدور (الصلاحية)";
                }
            }
            catch (Exception ex) { MessageBox.Show("فشل تحميل المستخدمين: " + ex.Message); }
        }

        private void OpenAddEditForm(int? userId = null)
        {
            using (FrmAddEditUser userForm = new FrmAddEditUser(userId))
            {
                if (userForm.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            int? userId = GetCurrentUserId();
            if (userId == null)
            {
                MessageBox.Show("الرجاء تحديد مستخدم لحذفه.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (userId == 1)
            {
                MessageBox.Show("لا يمكن حذف حساب المدير العام الافتراضي.", "عملية مرفوضة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("هل أنت متأكد من حذف هذا المستخدم؟ سيتم حذف بياناته بشكل دائم.", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No) return;

            try
            {
                using (var conn = new SqlConnection(AppSettings.ConnectionString))
                using (var cmd = new SqlCommand("DELETE FROM Users WHERE UserID = @ID", conn))
                {
                    cmd.Parameters.AddWithValue("@ID", userId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadUsers();
            }
            catch (Exception ex) { MessageBox.Show("فشل حذف المستخدم: " + ex.Message); }
        }

        private int? GetCurrentUserId()
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                return Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserID"].Value);
            }
            return null;
        }

        private void UpdateActionButtonsState(bool isEnabled) { btnEdit.Enabled = isEnabled; btnDelete.Enabled = isEnabled; }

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