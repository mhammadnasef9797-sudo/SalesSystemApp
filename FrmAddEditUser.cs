// ===================================================================================
// فورم لإضافة وتعديل المستخدمين - الإصدار 1.0 (كامل الوظائف)
// ===================================================================================

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmAddEditUser : Form
    {
        private TextBox txtUsername, txtFullName, txtPassword;
        private ComboBox cmbRole;
        private Button btnSave;
        private Button btnCancel;

        private readonly int? _userId;

        public FrmAddEditUser(int? userId = null)
        {
            InitializeComponent();
            _userId = userId;
            SetupUI();

            if (_userId != null)
            {
                this.Text = "تعديل مستخدم";
                LoadUserData();
            }
            else
            {
                this.Text = "إضافة مستخدم جديد";
            }
        }

        private void SetupUI()
        {
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(400, 360);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            this.Controls.Add(CreateLabel("اسم المستخدم:", 20));
            txtUsername = new TextBox { Location = new Point(50, 45), Width = 300, Font = new Font("Segoe UI", 10F) };
            this.Controls.Add(txtUsername);

            this.Controls.Add(CreateLabel("كلمة المرور (اتركها فارغة لعدم التغيير في وضع التعديل):", 80));
            txtPassword = new TextBox { Location = new Point(50, 105), Width = 300, Font = new Font("Segoe UI", 10F), PasswordChar = '*' };
            this.Controls.Add(txtPassword);

            this.Controls.Add(CreateLabel("الاسم الكامل:", 140));
            txtFullName = new TextBox { Location = new Point(50, 165), Width = 300, Font = new Font("Segoe UI", 10F) };
            this.Controls.Add(txtFullName);

            this.Controls.Add(CreateLabel("الدور (الصلاحية):", 200));
            cmbRole = new ComboBox { Location = new Point(50, 225), Width = 300, Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Salesperson");
            this.Controls.Add(cmbRole);
            if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;

            btnSave = new Button { Text = "حفظ", Location = new Point(160, 290), Size = new Size(120, 35), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button { Text = "إلغاء", Location = new Point(30, 290), Size = new Size(120, 35), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(63, 63, 70), ForeColor = Color.White, Font = new Font("Segoe UI", 10F) };
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);
        }

        private void LoadUserData()
        {
            try
            {
                using (var conn = new SqlConnection(AppSettings.ConnectionString))
                using (var cmd = new SqlCommand("SELECT Username, FullName, Role FROM Users WHERE UserID = @ID", conn))
                {
                    cmd.Parameters.AddWithValue("@ID", _userId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtUsername.Text = reader["Username"].ToString();
                            txtFullName.Text = reader["FullName"].ToString();
                            cmbRole.SelectedItem = reader["Role"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("فشل تحميل بيانات المستخدم: " + ex.Message); }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || cmbRole.SelectedItem == null)
            {
                MessageBox.Show("الرجاء إدخال اسم المستخدم واختيار الدور على الأقل.", "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_userId == null && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("الرجاء إدخال كلمة مرور للمستخدم الجديد.", "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query;
            bool isPasswordChanged = !string.IsNullOrEmpty(txtPassword.Text);

            if (_userId != null) // وضع التعديل
            {
                if (isPasswordChanged)
                    query = "UPDATE Users SET Username = @Username, PasswordHash = @Password, FullName = @FullName, Role = @Role WHERE UserID = @ID";
                else
                    query = "UPDATE Users SET Username = @Username, FullName = @FullName, Role = @Role WHERE UserID = @ID";
            }
            else // وضع الإضافة
            {
                query = "INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES (@Username, @Password, @FullName, @Role)";
            }

            try
            {
                using (var conn = new SqlConnection(AppSettings.ConnectionString))
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Role", cmbRole.SelectedItem.ToString());

                    if (isPasswordChanged)
                    {
                        // ملاحظة: في نظام حقيقي، يجب تشفير كلمة المرور هنا (Hashing)
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
                    }
                    if (_userId != null)
                    {
                        cmd.Parameters.AddWithValue("@ID", _userId);
                    }

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqlException ex) when (ex.Number == 2627) // خطأ تكرار اسم المستخدم
            {
                MessageBox.Show("اسم المستخدم هذا موجود بالفعل. الرجاء اختيار اسم آخر.", "اسم مستخدم مكرر", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل حفظ بيانات المستخدم: " + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Label CreateLabel(string text, int top)
        {
            return new Label { Text = text, Font = new Font("Segoe UI", 10F), ForeColor = Color.White, Location = new Point(0, top), Size = new Size(400, 20), TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 50, 0) };
        }
    }
}