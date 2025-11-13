// ===================================================================================
// فورم مخصص لإضافة وتعديل العملاء - منظومة المبيعات
// ===================================================================================

using Microsoft.Data.SqlClient;
using SalesSystemApp;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SalesSystemApp
{
    public partial class FrmAddEditCustomer : Form
    {
        // --- تعريف مكونات الواجهة ---
        private Label lblTitle = null!;
        private Label lblName, lblPhone, lblEmail, lblAddress;
        private TextBox txtName = null!;
        private TextBox txtPhone = null!;
        private TextBox txtEmail = null!;
        private TextBox txtAddress = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        // --- متغيرات لتحديد وضع الفورم ---
        private bool isEditMode = false;
        private int customerToEditId = 0;

        // --- المُنشئ الأول: يُستخدم في حالة "الإضافة" ---
        public FrmAddEditCustomer()
        {
            InitializeComponent();
            SetupUI("إضافة عميل جديد");
        }

        // --- المُنشئ الثاني: يُستخدم في حالة "التعديل" ---
        // (سنقوم ببرمجته لاحقًا)

        // دالة بناء الواجهة
        private void SetupUI(string title)
        {
            this.Text = title;
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(400, 380);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(0, 15), Size = new Size(400, 30), TextAlign = ContentAlignment.MiddleCenter };
            this.Controls.Add(lblTitle);

            // اسم العميل (حقل إجباري)
            lblName = CreateLabel("اسم العميل:", 60);
            txtName = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(30, 85), Size = new Size(340, 25) };
            this.Controls.Add(lblName);
            this.Controls.Add(txtName);

            // رقم الهاتف
            lblPhone = CreateLabel("رقم الهاتف:", 120);
            txtPhone = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(30, 145), Size = new Size(340, 25) };
            this.Controls.Add(lblPhone);
            this.Controls.Add(txtPhone);

            // البريد الإلكتروني
            lblEmail = CreateLabel("البريد الإلكتروني:", 180);
            txtEmail = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(30, 205), Size = new Size(340, 25) };
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);

            // العنوان
            lblAddress = CreateLabel("العنوان:", 240);
            txtAddress = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(30, 265), Size = new Size(340, 25) };
            this.Controls.Add(lblAddress);
            this.Controls.Add(txtAddress);

            // أزرار التحكم
            btnSave = new Button { Text = "حفظ", BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(160, 325), Size = new Size(120, 35), FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button { Text = "إلغاء", BackColor = Color.FromArgb(63, 63, 70), ForeColor = Color.White, Font = new Font("Segoe UI", 10F), Location = new Point(30, 325), Size = new Size(120, 35), FlatStyle = FlatStyle.Flat };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnCancel);
        }

        private Label CreateLabel(string text, int top) => new Label { Text = text, Font = new Font("Segoe UI", 10F), ForeColor = Color.White, Location = new Point(0, top), Size = new Size(400, 20), TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 30, 0) };

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم العميل على الأقل.", "بيانات غير مكتملة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = AppSettings.ConnectionString;
            // حاليًا سندعم الإضافة فقط، لاحقًا سنضيف منطق التعديل
            string query = "INSERT INTO Customers (CustomerName, Phone, Email, Address) VALUES (@Name, @Phone, @Email, @Address)";

            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", txtName.Text);
                    // استخدام DBNull.Value إذا كانت الحقول النصية الأخرى فارغة
                    command.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text);
                    command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text);
                    command.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text);

                    connection.Open();
                    command.ExecuteNonQuery();

                    MessageBox.Show("تمت إضافة العميل بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ بيانات العميل. \n" + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmAddEditCustomer_Load(object sender, EventArgs e)
        {
            //  الدالة فارغة
        }
    }
}