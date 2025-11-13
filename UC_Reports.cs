// ===================================================================================
// UserControl الخاص بالتقارير - منظومة المبيعات
// ===================================================================================

using System;
using System.Drawing;
using System.Windows.Forms;

namespace SalesSystemApp
{
    public partial class UC_Reports : UserControl
    {
        public UC_Reports()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.Dock = DockStyle.Fill;

            // استخدام FlowLayoutPanel لترتيب الأزرار تلقائيًا
            FlowLayoutPanel pnlButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                FlowDirection = FlowDirection.RightToLeft, // يبدأ الترتيب من اليمين
                RightToLeft = RightToLeft.Yes
            };
            this.Controls.Add(pnlButtons);

            // إضافة أزرار التقارير
            Button btnSalesReport = CreateReportButton("تقرير المبيعات والأرباح");
            btnSalesReport.Click += (s, e) => {
                using (FrmSalesReport reportForm = new FrmSalesReport())
                {
                    reportForm.ShowDialog();
                }
            };
            pnlButtons.Controls.Add(btnSalesReport);

            Button btnCustomerStatement = CreateReportButton("كشف حساب عميل");
            btnCustomerStatement.Click += (s, e) => {
                using (FrmCustomerStatement reportForm = new FrmCustomerStatement())
                {
                    reportForm.ShowDialog();
                }
            };
            pnlButtons.Controls.Add(btnCustomerStatement);

            Button btnInventoryReport = CreateReportButton("تقرير المخزون");
            btnInventoryReport.Click += (s, e) => {
                using (FrmInventoryReport reportForm = new FrmInventoryReport())
                {
                    reportForm.ShowDialog();
                }
            };
            pnlButtons.Controls.Add(btnInventoryReport);
        }

        private Button CreateReportButton(string text)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(250, 120),
                Margin = new Padding(15),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(63, 63, 70),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}