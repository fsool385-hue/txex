using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.IO;
using ClosedXML.Excel; // For Excel export

namespace LocalAppDb
{
    public partial class MainWindow : Window
    {
        private DatabaseManager _dbManager;

        public MainWindow()
        {
            InitializeComponent();
            InitializeApp();
        }

        private void InitializeApp()
        {
            try
            {
                _dbManager = new DatabaseManager();
                LoadData();
                ShowStatus("✓ تم تحميل البيانات بنجاح", "success");
            }
            catch (Exception ex)
            {
                ShowStatus($"❌ خطأ: {ex.Message}", "error");
            }
        }

        /// <summary>
        /// تحميل جميع البيانات في DataGrid
        /// </summary>
        private void LoadData()
        {
            DataTable dt = _dbManager.GetAllEmployees();
            DataGridEmployees.ItemsSource = dt.DefaultView;
            TxtStatus.Text = $"✓ عدد الموظفين: {dt.Rows.Count}";
        }

        /// <summary>
        /// إضافة موظف جديد
        /// </summary>
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = TxtName.Text?.Trim();
                string email = TxtEmail.Text?.Trim();
                string salaryStr = TxtSalary.Text?.Trim();

                // التحقق من المدخلات
                if (string.IsNullOrWhiteSpace(name) || name.Length < 2)
                {
                    ShowStatus("❌ الاسم يجب أن يكون 2 أحرف على الأقل", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                {
                    ShowStatus("❌ البريد الإلكتروني غير صحيح", "error");
                    return;
                }

                if (!decimal.TryParse(salaryStr, out decimal salary) || salary <= 0)
                {
                    ShowStatus("❌ الراتب يجب أن يكون رقماً موجباً", "error");
                    return;
                }

                // إضافة الموظف
                if (_dbManager.AddEmployee(name, email, salary))
                {
                    ShowStatus("✓ تم إضافة الموظف بنجاح", "success");
                    ClearAddFields();
                    LoadData();
                }
                else
                {
                    ShowStatus("❌ فشل إضافة الموظف (قد يكون الاسم موجود)", "error");
                }
            }
            catch (Exception ex)
            {
                ShowStatus($"❌ خطأ: {ex.Message}", "error");
            }
        }

        /// <summary>
        /// تحديث موظف
        /// </summary>
        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(TxtUpdateId.Text, out int id))
                {
                    ShowStatus("❌ أدخل معرّف صحيح", "error");
                    return;
                }

                string name = TxtUpdateName.Text?.Trim();
                string email = TxtUpdateEmail.Text?.Trim();
                string salaryStr = TxtUpdateSalary.Text?.Trim();

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(salaryStr))
                {
                    ShowStatus("❌ جميع الحقول مطلوبة", "error");
                    return;
                }

                if (!decimal.TryParse(salaryStr, out decimal salary) || salary <= 0)
                {
                    ShowStatus("❌ الراتب يجب أن يكون رقماً موجباً", "error");
                    return;
                }

                if (_dbManager.UpdateEmployee(id, name, email, salary))
                {
                    ShowStatus("✓ تم تحديث الموظف بنجاح", "success");
                    ClearUpdateFields();
                    LoadData();
                }
                else
                {
                    ShowStatus("❌ فشل التحديث - قد لا يكون الموظف موجوداً", "error");
                }
            }
            catch (Exception ex)
            {
                ShowStatus($"❌ خطأ: {ex.Message}", "error");
            }
        }

        /// <summary>
        /// حذف موظف
        /// </summary>
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(TxtDeleteId.Text, out int id))
                {
                    ShowStatus("❌ أدخل معرّف صحيح", "error");
                    return;
                }

                MessageBoxResult result = MessageBox.Show(
                    $"هل أنت متأكد من رغبتك بحذف الموظف {id}؟",
                    "تأكيد الحذف",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    if (_dbManager.DeleteEmployee(id))
                    {
                        ShowStatus("✓ تم حذف الموظف بنجاح", "success");
                        TxtDeleteId.Clear();
                        LoadData();
                    }
                    else
                    {
                        ShowStatus("❌ فشل الحذف", "error");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowStatus($"❌ خطأ: {ex.Message}", "error");
            }
        }

        /// <summary>
        /// تحديث البيانات
        /// </summary>
        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadData();
                ShowStatus("✓ تم تحديث البيانات", "success");
            }
            catch (Exception ex)
            {
                ShowStatus($"❌ خطأ: {ex.Message}", "error");
            }
        }

        /// <summary>
        /// تصدير البيانات إلى Excel
        /// </summary>
        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataTable dt = _dbManager.GetAllEmployees();
                if (dt.Rows.Count == 0)
                {
                    ShowStatus("❌ لا توجد بيانات للتصدير", "error");
                    return;
                }

                string filePath = $"employees_export_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("الموظفين");

                    // إضافة رؤوس الأعمدة
                    worksheet.Cell(1, 1).Value = "ID";
                    worksheet.Cell(1, 2).Value = "الاسم";
                    worksheet.Cell(1, 3).Value = "البريد الإلكتروني";
                    worksheet.Cell(1, 4).Value = "الراتب";
                    worksheet.Cell(1, 5).Value = "تاريخ الإضافة";

                    // تنسيق الرؤوس
                    var headerRow = worksheet.Row(1);
                    headerRow.Style.Font.Bold = true;
                    headerRow.Style.Fill.BackgroundColor = XLColor.DarkBlue;
                    headerRow.Style.Font.FontColor = XLColor.White;

                    // إضافة البيانات
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow row = dt.Rows[i];
                        worksheet.Cell(i + 2, 1).Value = row["Id"];
                        worksheet.Cell(i + 2, 2).Value = row["Name"];
                        worksheet.Cell(i + 2, 3).Value = row["Email"];
                        worksheet.Cell(i + 2, 4).Value = row["Salary"];
                        worksheet.Cell(i + 2, 5).Value = row["CreatedAt"];
                    }

                    // تعديل عرض الأعمدة
                    worksheet.Columns().AdjustToContents();

                    // حفظ الملف
                    workbook.SaveAs(filePath);
                }

                ShowStatus($"✓ تم التصدير إلى {filePath}", "success");
                MessageBox.Show($"تم حفظ الملف:\n{Path.GetFullPath(filePath)}", "نجح التصدير", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                ShowStatus($"❌ خطأ: {ex.Message}", "error");
            }
        }

        /// <summary>
        /// إنشاء نسخة احتياطية
        /// </summary>
        private void BtnBackup_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string sourceDb = "app_data.db";
                if (!File.Exists(sourceDb))
                {
                    ShowStatus("❌ قاعدة البيانات غير موجودة", "error");
                    return;
                }

                string backupDir = "backups";
                if (!Directory.Exists(backupDir))
                    Directory.CreateDirectory(backupDir);

                string backupPath = Path.Combine(backupDir, $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.db");
                File.Copy(sourceDb, backupPath, true);

                ShowStatus($"✓ تم إنشاء نسخة احتياطية: {backupPath}", "success");
                MessageBox.Show($"تم حفظ النسخة في:\n{Path.GetFullPath(backupPath)}", "نجح النسخ", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                ShowStatus($"❌ خطأ: {ex.Message}", "error");
            }
        }

        /// <summary>
        /// البحث في البيانات
        /// </summary>
        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                string searchText = TxtSearch.Text?.Trim().ToLower();
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    LoadData();
                    return;
                }

                DataTable dt = _dbManager.GetAllEmployees();
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"Name LIKE '%{searchText}%' OR Email LIKE '%{searchText}%'";
                DataGridEmployees.ItemsSource = dv;

                TxtStatus.Text = $"✓ نتائج البحث: {dv.Count}";
            }
            catch (Exception ex)
            {
                ShowStatus($"❌ خطأ: {ex.Message}", "error");
            }
        }

        /// <summary>
        /// مسح حقول الإضافة
        /// </summary>
        private void ClearAddFields()
        {
            TxtName.Clear();
            TxtEmail.Clear();
            TxtSalary.Clear();
            TxtName.Focus();
        }

        /// <summary>
        /// مسح حقول التحديث
        /// </summary>
        private void ClearUpdateFields()
        {
            TxtUpdateId.Clear();
            TxtUpdateName.Clear();
            TxtUpdateEmail.Clear();
            TxtUpdateSalary.Clear();
        }

        /// <summary>
        /// عرض رسالة الحالة
        /// </summary>
        private void ShowStatus(string message, string type)
        {
            TxtStatus.Text = message;
            TxtStatus.Foreground = type == "error" ? System.Windows.Media.Brushes.Red : System.Windows.Media.Brushes.Green;
        }
    }
}
