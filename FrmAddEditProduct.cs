// ===================================================================================
// فورم مخصص لإضافة وتعديل المنتجات - الإصدار 2.0 (يدعم وضعي الإضافة والتعديل)
// ===================================================================================

using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SalesSystemApp
{
    public partial class FrmAddEditProduct : Form
    {
        // --- تعريف مكونات الواجهة ---
        private Label lblTitle = null!;
        private Label lblName, lblPrice, lblPurchasePrice, lblQuantity, lblCategory;
        private TextBox txtName = null!;
        private NumericUpDown numSalePrice = null!;
        private NumericUpDown numPurchasePrice = null!;
        private NumericUpDown numQuantity = null!;
        private ComboBox cmbCategory = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        private bool isEditMode = false;
        private int productToEditId = 0;

        // المُنشئ الأول: يُستخدم في حالة "الإضافة"
        public FrmAddEditProduct()
        {
            InitializeComponent();
            SetupUI("إضافة منتج جديد");
            LoadCategories();
        }

        // المُنشئ الثاني: يُستخدم في حالة "التعديل"
        public FrmAddEditProduct(int productId, string name, decimal price, decimal? purchasePrice, int quantity, object categoryId)
        {
            InitializeComponent();
            this.isEditMode = true;
            this.productToEditId = productId;
            SetupUI("تعديل بيانات المنتج");
            btnSave.Text = "حفظ التعديلات";

            txtName.Text = name;
            numSalePrice.Value = price;
            numPurchasePrice.Value = purchasePrice ?? 0;
            numQuantity.Value = quantity;

            LoadCategories();
            if (categoryId != null && categoryId != DBNull.Value)
            {
                cmbCategory.SelectedValue = categoryId;
            }
        }

        private void SetupUI(string title)
        {
            this.Text = title;
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(0, 15), Size = new Size(400, 30), TextAlign = ContentAlignment.MiddleCenter };
            this.Controls.Add(lblTitle);

            // اسم المنتج
            lblName = CreateLabel("اسم المنتج:", 60);
            txtName = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(30, 85), Size = new Size(340, 25) };
            this.Controls.Add(lblName);
            this.Controls.Add(txtName);

            // سعر البيع
            lblPrice = CreateLabel("سعر البيع:", 120);
            numSalePrice = new NumericUpDown { Font = new Font("Segoe UI", 10F), Location = new Point(30, 145), Size = new Size(340, 25), Maximum = 1000000, DecimalPlaces = 2 };
            this.Controls.Add(lblPrice);
            this.Controls.Add(numSalePrice);

            // ---== الجزء المضاف ==---
            // سعر الشراء
            lblPurchasePrice = CreateLabel("سعر الشراء (اختياري):", 180);
            numPurchasePrice = new NumericUpDown { Font = new Font("Segoe UI", 10F), Location = new Point(30, 205), Size = new Size(340, 25), Maximum = 1000000, DecimalPlaces = 2 };
            this.Controls.Add(lblPurchasePrice);
            this.Controls.Add(numPurchasePrice);

            // ---== تحديث مواقع الحقول التالية ==---
            lblQuantity = CreateLabel("الكمية:", 240);
            numQuantity = new NumericUpDown { Font = new Font("Segoe UI", 10F), Location = new Point(30, 265), Size = new Size(340, 25), Maximum = 100000 };
            this.Controls.Add(lblQuantity);
            this.Controls.Add(numQuantity);

            lblCategory = CreateLabel("الصنف:", 300);
            cmbCategory = new ComboBox { Font = new Font("Segoe UI", 10F), Location = new Point(30, 325), Size = new Size(340, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(lblCategory);
            this.Controls.Add(cmbCategory);

            // ---== تحديث حجم الفورم ومواقع الأزرار ==---
            this.ClientSize = new Size(400, 420);

            btnSave = new Button { Text = "حفظ", BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(160, 370), Size = new Size(120, 35), FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button { Text = "إلغاء", BackColor = Color.FromArgb(63, 63, 70), ForeColor = Color.White, Font = new Font("Segoe UI", 10F), Location = new Point(30, 370), Size = new Size(120, 35), FlatStyle = FlatStyle.Flat };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnCancel);
        }

        private Label CreateLabel(string text, int top) => new Label { Text = text, Font = new Font("Segoe UI", 10F), ForeColor = Color.White, Location = new Point(0, top), Size = new Size(400, 20), TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 30, 0) };

        private void LoadCategories()
        {
            try
            {
                DataTable dt = new DataTable();
                using (var adapter = new SqlDataAdapter("SELECT CategoryID, CategoryName FROM Categories", AppSettings.ConnectionString))
                {
                    adapter.Fill(dt);
                }
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";
                cmbCategory.DataSource = dt;

                if (!isEditMode && cmbCategory.Items.Count > 0)
                {
                    cmbCategory.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل قائمة الأصناف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || numSalePrice.Value <= 0 || cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("الرجاء إدخال اسم المنتج وسعر بيع صحيح واختيار صنف.", "بيانات غير مكتملة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query;
            if (isEditMode)
            {
                query = "UPDATE Products SET ProductName = @Name, SalePrice = @Price, PurchasePrice = @PurchasePrice, QuantityInStock = @Quantity, CategoryID = @CatID WHERE ProductID = @ProductID";
            }
            else
            {
                query = "INSERT INTO Products (ProductName, SalePrice, PurchasePrice, QuantityInStock, CategoryID) VALUES (@Name, @Price, @PurchasePrice, @Quantity, @CatID)";
            }

            try
            {
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", txtName.Text);
                    command.Parameters.AddWithValue("@Price", numSalePrice.Value);
                    command.Parameters.AddWithValue("@PurchasePrice", numPurchasePrice.Value > 0 ? numPurchasePrice.Value : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Quantity", numQuantity.Value);
                    command.Parameters.AddWithValue("@CatID", cmbCategory.SelectedValue);

                    if (isEditMode)
                    {
                        command.Parameters.AddWithValue("@ProductID", this.productToEditId);
                    }

                    connection.Open();
                    command.ExecuteNonQuery();

                    string message = isEditMode ? "تم تحديث المنتج بنجاح!" : "تمت إضافة المنتج بنجاح!";
                    MessageBox.Show(message, "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ بيانات المنتج. \n" + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}