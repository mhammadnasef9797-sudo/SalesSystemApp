// ===================================================================================
// شاشة تسجيل الدخول الجديدة - FrmAuth - الإصدار النهائي
// ===================================================================================
using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmAuth : Guna.UI2.WinForms.Guna2ShadowForm
    {
        private Guna2TextBox txtUsername = null!;
        private Guna2TextBox txtPassword = null!;
        private Guna2Button btnLogin = null!;
        private Label lblTitle = null!;

        public FrmAuth()
        {
            InitializeComponent();
            SetupModernUI();
        }

        private void SetupModernUI()
        {
            this.Controls.Clear();
            this.Text = "تسجيل الدخول";
            this.BackColor = Color.FromArgb(30, 30, 46);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.ClientSize = new Size(400, 450);
            this.ShadowColor = Color.FromArgb(0, 122, 204);
            this.BorderRadius = 12;

            var controlBox = new Guna2ControlBox { Anchor = AnchorStyles.Top | AnchorStyles.Right, FillColor = Color.Transparent, IconColor = Color.White, Location = new Point(350, 10) };
            this.Controls.Add(controlBox);

            lblTitle = new Label { Text = "أهلاً بك مجدداً", Font = new Font("Segoe UI", 20F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(0, 60), Size = new Size(400, 40), TextAlign = ContentAlignment.MiddleCenter };
            this.Controls.Add(lblTitle);

            txtUsername = new Guna2TextBox { PlaceholderText = "اسم المستخدم", Font = new Font("Segoe UI", 12F), Location = new Point(50, 150), Size = new Size(300, 40), BorderRadius = 8, FillColor = Color.FromArgb(37, 37, 55), BorderColor = Color.FromArgb(60, 60, 80), ForeColor = Color.White };
            this.Controls.Add(txtUsername);

            txtPassword = new Guna2TextBox { PlaceholderText = "كلمة المرور", Font = new Font("Segoe UI", 12F), Location = new Point(50, 210), Size = new Size(300, 40), BorderRadius = 8, FillColor = Color.FromArgb(37, 37, 55), BorderColor = Color.FromArgb(60, 60, 80), ForeColor = Color.White, PasswordChar = '●' };
            this.Controls.Add(txtPassword);

            btnLogin = new Guna2Button { Text = "تسجيل الدخول", Font = new Font("Segoe UI", 12F, FontStyle.Bold), Location = new Point(50, 300), Size = new Size(300, 50), BorderRadius = 10, FillColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, Cursor = Cursors.Hand };
            btnLogin.Click += BtnLogin_Click;
            this.Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text)) { MessageBox.Show("الرجاء إدخال اسم المستخدم وكلمة المرور."); return; }
            string query = "SELECT UserID, FullName, Role FROM Users WHERE Username=@username AND PasswordHash=@password";
            try
            {
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                    command.Parameters.AddWithValue("@password", txtPassword.Text);
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int userId = Convert.ToInt32(reader["UserID"]);
                            string fullName = Convert.ToString(reader["FullName"]) ?? "مستخدم";
                            string role = Convert.ToString(reader["Role"])!;
                            FrmMainDashboard mainDashboard = new FrmMainDashboard(userId, fullName, role);
                            mainDashboard.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيح.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الاتصال بقاعدة البيانات. \n" + ex.Message);
            }
        }
    }
}