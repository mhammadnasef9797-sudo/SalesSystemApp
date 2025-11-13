// ===================================================================================
// فورم النسخ الاحتياطي والاستعادة - منظومة المبيعات
// ===================================================================================

using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;

namespace SalesSystemApp
{
    public partial class FrmBackupRestore : Form
    {
        private Button btnBackup = null!;
        private Button btnRestore = null!;
        private Label lblInfo = null!;

        public FrmBackupRestore()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "النسخ الاحتياطي والاستعادة";
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(500, 250);
            this.MaximizeBox = false; this.MinimizeBox = false;

            lblInfo = new Label
            {
                Text = "قم بإنشاء نسخة احتياطية لحماية بياناتك، أو قم باستعادة آخر نسخة محفوظة في حالة حدوث مشاكل.",
                Dock = DockStyle.Top,
                Height = 60,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                Padding = new Padding(10),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblInfo);

            btnBackup = new Button
            {
                Text = "إنشاء نسخة احتياطية الآن",
                Size = new Size(200, 80),
                Location = new Point(270, 100),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBackup.FlatAppearance.BorderSize = 0;
            btnBackup.Click += BtnBackup_Click;
            this.Controls.Add(btnBackup);

            btnRestore = new Button
            {
                Text = "استعادة نسخة احتياطية",
                Size = new Size(200, 80),
                Location = new Point(30, 100),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(214, 48, 49),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRestore.FlatAppearance.BorderSize = 0;
            btnRestore.Click += BtnRestore_Click;
            this.Controls.Add(btnRestore);
        }

        private void BtnBackup_Click(object? sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Backup File|*.bak";
                sfd.FileName = $"SalesSystemDB_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
                sfd.Title = "اختر مكان حفظ النسخة الاحتياطية";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        this.Cursor = Cursors.WaitCursor;
                        // استخلاص معلومات الاتصال
                        SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(AppSettings.ConnectionString);
                        string serverName = builder.DataSource;
                        string dbName = builder.InitialCatalog;

                        // استخدام SMO لتنفيذ النسخ الاحتياطي
                        Server srv = new Server(new ServerConnection(serverName));
                        Backup bkp = new Backup();
                        bkp.Action = BackupActionType.Database;
                        bkp.Database = dbName;
                        bkp.Devices.AddDevice(sfd.FileName, DeviceType.File);
                        bkp.BackupSetName = "Full Backup of " + dbName;
                        bkp.BackupSetDescription = "Backup created on " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                        bkp.Initialize = true;
                        bkp.SqlBackup(srv);

                        this.Cursor = Cursors.Default;
                        MessageBox.Show("تم إنشاء النسخة الاحتياطية بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("فشل إنشاء النسخة الاحتياطية:\n" + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnRestore_Click(object? sender, EventArgs e)
        {
            var confirmResult = MessageBox.Show(
                "تحذير خطير!\n\nسيتم حذف جميع البيانات الحالية واستبدالها بالبيانات الموجودة في النسخة الاحتياطية.\n\nهل أنت متأكد أنك تريد المتابعة؟",
                "تأكيد عملية الاستعادة", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmResult == DialogResult.No) return;

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Backup File|*.bak";
                ofd.Title = "اختر ملف النسخة الاحتياطية للاستعادة";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        this.Cursor = Cursors.WaitCursor;
                        SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(AppSettings.ConnectionString);
                        string serverName = builder.DataSource;
                        string dbName = builder.InitialCatalog;

                        Server srv = new Server(new ServerConnection(serverName));
                        Restore res = new Restore();
                        res.Database = dbName;
                        res.Action = RestoreActionType.Database;
                        res.Devices.AddDevice(ofd.FileName, DeviceType.File);

                        // -- أهم خطوة: إغلاق كل الاتصالات الحالية بقاعدة البيانات --
                        srv.KillAllProcesses(dbName);

                        res.ReplaceDatabase = true;
                        res.SqlRestore(srv);

                        this.Cursor = Cursors.Default;
                        MessageBox.Show("تم استعادة قاعدة البيانات بنجاح!\nسيتم إعادة تشغيل البرنامج الآن لتطبيق التغييرات.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Application.Restart();
                    }
                    catch (Exception ex)
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("فشل استعادة قاعدة البيانات:\n" + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}