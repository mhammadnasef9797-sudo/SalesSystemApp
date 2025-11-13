// ===================================================================================
// فورم مخصص لإضافة وتعديل الموردين - منظومة المبيعات
// ===================================================================================

using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmAddEditSupplier : Form
    {
        private Label lblTitle = null!;
        private Label lblName, lblPhone, lblEmail, lblAddress;
        private TextBox txtName = null!;
        private TextBox txtPhone = null!;
        private TextBox txtEmail = null!;
        private TextBox txtAddress = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        private bool isEditMode = false;
        private int supplierToEditId = 0;

        // المُنشئ الأول: يُستخدم في حالة "الإضافة"
        public FrmAddEditSupplier()
        {
            InitializeComponent();
            SetupUI("إضافة مورد جديد");
        }

        // المُنشئ الثاني: يُستخدم في حالة "التعديل"
        public FrmAddEditSupplier(int id, string name, string phone, string email, string address)
        {
            InitializeComponent();
            this.isEditMode = true;
            this.supplierToEditId = id;
            SetupUI("تعديل بيانات المورد");
            btnSave.Text = "حفظ التعديلات";

            txtName.Text = name;
            txtPhone.Text = phone;
            txtEmail.Text = email;
            txtAddress.Text = address;
        }

        private void SetupUI(string title)
        {
            this.Text = title;
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(400, 380);
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.RightToLeft = RightToLeft.Yes; this.RightToLeftLayout = true;

            lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(0, 15), Size = new Size(400, 30), TextAlign = ContentAlignment.MiddleCenter };
            this.Controls.Add(lblTitle);

            lblName = CreateLabel("اسم المورد:", 60);
            txtName = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(30, 85), Size = new Size(340, 25) };
            this.Controls.Add(lblName); this.Controls.Add(txtName);

            lblPhone = CreateLabel("رقم الهاتف:", 120);
            txtPhone = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(30, 145), Size = new Size(340, 25) };
            this.Controls.Add(lblPhone); this.Controls.Add(txtPhone);

            lblEmail = CreateLabel("البريد الإلكتروني:", 180);
            txtEmail = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(30, 205), Size = new Size(340, 25) };
            this.Controls.Add(lblEmail); this.Controls.Add(txtEmail);

            lblAddress = CreateLabel("العنوان:", 240);
            txtAddress = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(30, 265), Size = new Size(340, 25) };
            this.Controls.Add(lblAddress); this.Controls.Add(txtAddress);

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
                MessageBox.Show("الرجاء إدخال اسم المورد على الأقل.", "بيانات غير مكتملة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query;
            if (isEditMode)
            {
                query = "UPDATE Suppliers SET SupplierName = @Name, Phone = @Phone, Email = @Email, Address = @Address WHERE SupplierID = @ID";
            }
            else
            {
                query = "INSERT INTO Suppliers (SupplierName, Phone, Email, Address) VALUES (@Name, @Phone, @Email, @Address)";
            }

            try
            {
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", txtName.Text);
                    command.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text);
                    command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text);
                    command.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text);

                    if (isEditMode)
                    {
                        command.Parameters.AddWithValue("@ID", this.supplierToEditId);
                    }

                    connection.Open();
                    command.ExecuteNonQuery();

                    string message = isEditMode ? "تم تحديث بيانات المورد بنجاح!" : "تمت إضافة المورد بنجاح!";
                    MessageBox.Show(message, "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ بيانات المورد. \n" + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}