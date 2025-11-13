// ===================================================================================
// ملف الكود الكامل للشاشة الرئيسية - الإصدار النهائي 3.0 (مع لوحة المعلومات والصلاحيات)
// ===================================================================================

using System;
using System.Drawing;
using System.Windows.Forms;

namespace SalesSystemApp
{
    public partial class FrmMainDashboard : Form
    {
        // --- تعريف متغيرات الواجهة ---
        private Panel pnlSideMenu, pnlHeader, pnlMainContent;
        private Label lblAppName, lblWelcomeUser;
        private Button btnProducts, btnCategories, btnSales, btnSalesReturn, btnPurchases, btnPurchaseReturn, btnCustomers, btnSuppliers, btnReports, btnUsers, btnBackup, btnLogout;

        // --- متغيرات لتخزين بيانات المستخدم الحالي ---
        private readonly int _currentUserId;
        private readonly string _currentUserFullName;
        private readonly string _currentUserRole;

        // --- المُنشئ الجديد: يستقبل بيانات المستخدم من شاشة الدخول ---
        public FrmMainDashboard(int userId, string fullName, string role)
        {
            InitializeComponent();

            // تخزين بيانات المستخدم الحالي
            _currentUserId = userId;
            _currentUserFullName = fullName;
            _currentUserRole = role;

            SetupDashboardUI();
            ShowDashboard(); // عرض لوحة المعلومات افتراضيًا
            ApplyPermissions(); // تطبيق الصلاحيات وإخفاء الأزرار
        }

        private void SetupDashboardUI()
        {
            this.Text = "الشاشة الرئيسية - منظومة المبيعات";
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1024, 600);
            this.WindowState = FormWindowState.Maximized;

            pnlMainContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(45, 45, 48) };
            this.Controls.Add(pnlMainContent);

            pnlHeader = new Panel { Dock = DockStyle.Top, BackColor = Color.FromArgb(63, 63, 70), Height = 60 };
            this.Controls.Add(pnlHeader);

            pnlSideMenu = new Panel { Dock = DockStyle.Right, BackColor = Color.FromArgb(37, 37, 38), Width = 220 };
            this.Controls.Add(pnlSideMenu);

            // استخدام اسم المستخدم الحقيقي في رسالة الترحيب
            lblWelcomeUser = new Label { Text = $"مرحباً بك، {_currentUserFullName}", ForeColor = Color.White, Font = new Font("Segoe UI", 12F), Dock = DockStyle.Right, TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 20, 0), Width = 300 };
            pnlHeader.Controls.Add(lblWelcomeUser);

            lblAppName = new Label { Text = "منظومة المبيعات", ForeColor = Color.White, Font = new Font("Segoe UI", 14F, FontStyle.Bold), Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter, Height = 60, Cursor = Cursors.Hand };
            lblAppName.Click += (s, e) => ShowDashboard();
            pnlSideMenu.Controls.Add(lblAppName);

            // --- الترتيب الكامل لأزرار التنقل ---
            btnProducts = CreateNavButton("إدارة المنتجات", 60, BtnProducts_Click);
            pnlSideMenu.Controls.Add(btnProducts);
            btnCategories = CreateNavButton("إدارة الأصناف", 110, BtnCategories_Click);
            pnlSideMenu.Controls.Add(btnCategories);
            btnSales = CreateNavButton("نقطة البيع", 160, BtnSales_Click);
            pnlSideMenu.Controls.Add(btnSales);
            btnSalesReturn = CreateNavButton("إرجاع مبيعات", 210, (s, e) => { using (var form = new FrmSalesReturn()) { form.ShowDialog(); } });
            pnlSideMenu.Controls.Add(btnSalesReturn);
            btnPurchases = CreateNavButton("المشتريات", 260, BtnPurchases_Click);
            pnlSideMenu.Controls.Add(btnPurchases);
            btnPurchaseReturn = CreateNavButton("إرجاع مشتريات", 310, (s, e) => { using (var form = new FrmPurchaseReturn()) { form.ShowDialog(); } });
            pnlSideMenu.Controls.Add(btnPurchaseReturn);
            btnCustomers = CreateNavButton("إدارة العملاء", 360, BtnCustomers_Click);
            pnlSideMenu.Controls.Add(btnCustomers);
            btnSuppliers = CreateNavButton("إدارة الموردين", 410, BtnSuppliers_Click);
            pnlSideMenu.Controls.Add(btnSuppliers);
            btnReports = CreateNavButton("التقارير", 460, BtnReports_Click);
            pnlSideMenu.Controls.Add(btnReports);

            // --- أزرار الأسفل ---
            btnLogout = new Button { Text = "تسجيل الخروج", Dock = DockStyle.Bottom, Height = 50, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(214, 48, 49), ForeColor = Color.White, Font = new Font("Segoe UI", 11F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += BtnLogout_Click;
            pnlSideMenu.Controls.Add(btnLogout);

            btnBackup = new Button { Text = "النسخ الاحتياطي", Dock = DockStyle.Bottom, Height = 40, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(83, 83, 83), ForeColor = Color.White, Font = new Font("Segoe UI", 10F), Cursor = Cursors.Hand };
            btnBackup.FlatAppearance.BorderSize = 0;
            btnBackup.Click += (s, e) => { using (var form = new FrmBackupRestore()) { form.ShowDialog(); } };
            pnlSideMenu.Controls.Add(btnBackup);

            btnUsers = new Button { Text = "إدارة المستخدمين", Dock = DockStyle.Bottom, Height = 40, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(83, 83, 83), ForeColor = Color.White, Font = new Font("Segoe UI", 10F), Cursor = Cursors.Hand };
            btnUsers.FlatAppearance.BorderSize = 0;
            btnUsers.Click += BtnUsers_Click;
            pnlSideMenu.Controls.Add(btnUsers);
        }

        // --- دالة تطبيق الصلاحيات ---
        private void ApplyPermissions()
        {
            if (_currentUserRole != "Admin")
            {
                btnPurchases.Visible = false;
                btnPurchaseReturn.Visible = false;
                btnSuppliers.Visible = false;
                btnReports.Visible = false;
                btnUsers.Visible = false;
                btnBackup.Visible = false;
            }
        }

        // --- دوال فتح الواجهات المختلفة ---
        private void ShowDashboard() { pnlMainContent.Controls.Clear(); pnlMainContent.Controls.Add(new UC_Dashboard()); }
        private void BtnProducts_Click(object? sender, EventArgs e) { pnlMainContent.Controls.Clear(); pnlMainContent.Controls.Add(new UC_Products()); }
        private void BtnCategories_Click(object? sender, EventArgs e) { using (var form = new FrmCategories()) { form.ShowDialog(); } }
        private void BtnSales_Click(object? sender, EventArgs e) { pnlMainContent.Controls.Clear(); pnlMainContent.Controls.Add(new UC_POS()); }
        private void BtnPurchases_Click(object? sender, EventArgs e) { using (var form = new FrmPurchaseInvoice()) { form.ShowDialog(); } }
        private void BtnCustomers_Click(object? sender, EventArgs e) { pnlMainContent.Controls.Clear(); pnlMainContent.Controls.Add(new UC_Customers()); }
        private void BtnSuppliers_Click(object? sender, EventArgs e) { pnlMainContent.Controls.Clear(); pnlMainContent.Controls.Add(new UC_Suppliers()); }
        private void BtnReports_Click(object? sender, EventArgs e) { pnlMainContent.Controls.Clear(); pnlMainContent.Controls.Add(new UC_Reports()); }
        private void BtnUsers_Click(object? sender, EventArgs e) { pnlMainContent.Controls.Clear(); pnlMainContent.Controls.Add(new UC_Users()); }

        private Button CreateNavButton(string text, int topPosition, EventHandler clickEvent)
        {
            Button btn = new Button
            {
                Text = text,
                Top = topPosition,
                Left = 10,
                Width = 200,
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 37, 38),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F),
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 15, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += clickEvent;
            return btn;
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show("هل أنت متأكد أنك تريد تسجيل الخروج؟", "تأكيد الخروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes) { Application.Restart(); }
        }
    }
}