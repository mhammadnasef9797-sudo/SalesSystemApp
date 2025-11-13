// ===================================================================================
// فورم مخصص لإدارة الأصناف (Categories) - منظومة المبيعات
// ===================================================================================

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmCategories : Form
    {
        private DataGridView dgvCategories = null!;
        private TextBox txtCategoryName = null!;
        private Button btnAdd = null!;
        private Button btnDelete = null!;

        public FrmCategories()
        {
            InitializeComponent();
            SetupUI();
            LoadCategories();
        }

        private void SetupUI()
        {
            this.Text = "إدارة الأصناف";
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(450, 400);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            // --- لوحة الإضافة العلوية ---
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(10) };
            txtCategoryName = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 12F) };
            btnAdd = new Button { Dock = DockStyle.Left, Text = "إضافة", Width = 100, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;
            pnlTop.Controls.Add(txtCategoryName);
            pnlTop.Controls.Add(btnAdd);
            this.Controls.Add(pnlTop);

            // --- جدول عرض الأصناف ---
            dgvCategories = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RightToLeft = RightToLeft.Yes,
                BackgroundColor = Color.FromArgb(45, 45, 48),
                ForeColor = Color.Black,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(63, 63, 70), ForeColor = Color.White },
                DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.Gainsboro, Font = new Font("Segoe UI", 9F), SelectionBackColor = Color.CornflowerBlue },
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false
            };
            this.Controls.Add(dgvCategories);

            // --- زر الحذف السفلي ---
            btnDelete = new Button { Dock = DockStyle.Bottom, Text = "حذف الصنف المحدد", Height = 40, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(214, 48, 49), ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);
        }

        private void LoadCategories()
        {
            try
            {
                string connectionString = AppSettings.ConnectionString;
                string query = "SELECT CategoryID, CategoryName FROM Categories";
                DataTable dt = new DataTable();
                using (var adapter = new SqlDataAdapter(query, connectionString))
                {
                    adapter.Fill(dt);
                }
                dgvCategories.DataSource = dt;
                dgvCategories.Columns["CategoryID"].HeaderText = "الرقم التعريفي";
                dgvCategories.Columns["CategoryName"].HeaderText = "اسم الصنف";
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل الأصناف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم الصنف.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string connectionString = AppSettings.ConnectionString;
                string query = "INSERT INTO Categories (CategoryName) VALUES (@Name)";
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", txtCategoryName.Text.Trim());
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                txtCategoryName.Clear();
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل إضافة الصنف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد صنف لحذفه.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var result = MessageBox.Show("هل أنت متأكد من حذف هذا الصنف؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No) return;

            try
            {
                int categoryId = Convert.ToInt32(dgvCategories.SelectedRows[0].Cells["CategoryID"].Value);
                string connectionString = AppSettings.ConnectionString;
                string query = "DELETE FROM Categories WHERE CategoryID = @ID";
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", categoryId);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                LoadCategories();
            }
            catch (SqlException)
            {
                MessageBox.Show("لا يمكن حذف هذا الصنف لأنه مرتبط بمنتجات موجودة بالفعل.", "عملية مرفوضة", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل حذف الصنف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}