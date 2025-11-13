// ===================================================================================
// UserControl الخاص بلوحة المعلومات (Dashboard) - منظومة المبيعات
// ===================================================================================

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting; // -- مكتبة الرسوم البيانية --
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class UC_Dashboard : UserControl
    {
        public UC_Dashboard()
        {
            InitializeComponent();
            SetupUI();
            LoadDashboardData();
        }

        private void SetupUI()
        {
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.Dock = DockStyle.Fill;
            this.RightToLeft = RightToLeft.Yes;

            // --- لوحة علوية للبطاقات الإحصائية ---
            FlowLayoutPanel pnlStats = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 150,
                Padding = new Padding(20),
                FlowDirection = FlowDirection.RightToLeft
            };
            this.Controls.Add(pnlStats);

            // إضافة البطاقات
            pnlStats.Controls.Add(CreateStatCard("إجمالي المبيعات (اليوم)", "0.00", Color.FromArgb(0, 122, 204), "lblDailySales"));
            pnlStats.Controls.Add(CreateStatCard("عدد المنتجات", "0", Color.FromArgb(214, 48, 49), "lblProductsCount"));
            pnlStats.Controls.Add(CreateStatCard("عدد العملاء", "0", Color.FromArgb(40, 167, 69), "lblCustomersCount"));
            pnlStats.Controls.Add(CreateStatCard("فواتير اليوم", "0", Color.FromArgb(255, 193, 7), "lblInvoicesCount"));

            // --- الرسم البياني ---
            Chart chartSales = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(45, 45, 48),
                Padding = new Padding(10)
            };

            // إعداد منطقة الرسم
            ChartArea chartArea = new ChartArea("SalesArea");
            chartArea.BackColor = Color.FromArgb(63, 63, 70);
            chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(80, 80, 80);
            chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(80, 80, 80);
            chartArea.AxisX.LabelStyle.ForeColor = Color.White;
            chartArea.AxisY.LabelStyle.ForeColor = Color.White;
            chartArea.AxisX.LineColor = Color.White;
            chartArea.AxisY.LineColor = Color.White;
            chartSales.ChartAreas.Add(chartArea);

            // إعداد سلسلة البيانات (شكل الأعمدة)
            Series seriesSales = new Series("Sales")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(0, 122, 204),
                IsValueShownAsLabel = true, // إظهار القيمة فوق العمود
                LabelForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            chartSales.Series.Add(seriesSales);

            // إعداد عنوان الرسم البياني
            Title chartTitle = new Title("المبيعات خلال آخر 7 أيام", Docking.Top, new Font("Segoe UI", 14F, FontStyle.Bold), Color.White);
            chartSales.Titles.Add(chartTitle);

            // إخفاء الـ Legend
            chartSales.Legends.Add(new Legend("DefaultLegend") { Enabled = false });

            this.Controls.Add(chartSales);
            chartSales.BringToFront();
        }

        // دالة لإنشاء بطاقة إحصائية
        private Panel CreateStatCard(string title, string value, Color color, string name)
        {
            Panel pnl = new Panel
            {
                Size = new Size(220, 110),
                BackColor = color,
                Margin = new Padding(15)
            };
            Label lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 40,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Padding = new Padding(10),
                TextAlign = ContentAlignment.TopRight
            };
            Label lblValue = new Label
            {
                Name = name,
                Text = value,
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnl.Controls.Add(lblValue);
            pnl.Controls.Add(lblTitle);
            return pnl;
        }

        // دالة لجلب البيانات من قاعدة البيانات
        private void LoadDashboardData()
        {
            try
            {
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                {
                    connection.Open();

                    // 1. جلب إحصائيات البطاقات
                    string queryStats = @"
                SELECT
                (SELECT ISNULL(SUM(TotalAmount), 0) FROM Orders WHERE InvoiceType = 'Sale' AND CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE)) AS DailySales,
                (SELECT COUNT(*) FROM Products) AS ProductsCount,
                (SELECT COUNT(*) FROM Customers) AS CustomersCount,
                (SELECT COUNT(*) FROM Orders WHERE InvoiceType = 'Sale' AND CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE)) AS InvoicesCount";

                    using (var cmd = new SqlCommand(queryStats, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // --- الطريقة الصحيحة للوصول إلى عناصر التحكم ---
                            var lblDailySales = this.Controls.Find("lblDailySales", true).FirstOrDefault() as Label;
                            var lblProductsCount = this.Controls.Find("lblProductsCount", true).FirstOrDefault() as Label;
                            var lblCustomersCount = this.Controls.Find("lblCustomersCount", true).FirstOrDefault() as Label;
                            var lblInvoicesCount = this.Controls.Find("lblInvoicesCount", true).FirstOrDefault() as Label;

                            if (lblDailySales != null) lblDailySales.Text = Convert.ToDecimal(reader["DailySales"]).ToString("N2");
                            if (lblProductsCount != null) lblProductsCount.Text = reader["ProductsCount"].ToString();
                            if (lblCustomersCount != null) lblCustomersCount.Text = reader["CustomersCount"].ToString();
                            if (lblInvoicesCount != null) lblInvoicesCount.Text = reader["InvoicesCount"].ToString();
                        }
                    }

                    // 2. جلب بيانات الرسم البياني
                    string queryChart = @"
                SELECT CAST(OrderDate AS DATE) AS SaleDate, SUM(TotalAmount) as TotalSales
                FROM Orders WHERE InvoiceType = 'Sale' AND OrderDate >= DATEADD(day, -7, GETDATE())
                GROUP BY CAST(OrderDate AS DATE) ORDER BY SaleDate;";

                    DataTable dtChart = new DataTable();
                    using (var adapter = new SqlDataAdapter(queryChart, connection))
                    {
                        adapter.Fill(dtChart);
                    }

                    var chart = this.Controls.OfType<Chart>().FirstOrDefault();
                    if (chart != null)
                    {
                        var series = chart.Series["Sales"];
                        series.Points.Clear(); // مسح البيانات القديمة قبل إضافة الجديدة
                        series.Points.DataBind(dtChart.AsEnumerable(), "SaleDate", "TotalSales", "Label=TotalSales,ToolTip=TotalSales");

                        foreach (DataPoint point in series.Points)
                        {
                            point.AxisLabel = DateTime.FromOADate(point.XValue).ToString("MMM dd");
                            point.Label = Convert.ToDecimal(point.YValues[0]).ToString("N0"); // تنسيق الرقم بدون فواصل عشرية
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل بيانات لوحة المعلومات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}