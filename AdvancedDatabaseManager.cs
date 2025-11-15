using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;

namespace LocalAppDb
{
    /// <summary>
    /// مدير قاعدة البيانات المتقدم مع عمليات متطورة
    /// </summary>
    public class AdvancedDatabaseManager : DatabaseManager
    {
        /// <summary>
        /// البحث المتقدم مع عوامل متعددة
        /// </summary>
        public DataTable AdvancedSearch(string name = null, string email = null, decimal? minSalary = null, decimal? maxSalary = null)
        {
            try
            {
                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT * FROM Employees WHERE 1=1";
                    var parameters = new List<SQLiteParameter>();

                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        sql += " AND Name LIKE @name";
                        parameters.Add(new SQLiteParameter("@name", $"%{name}%"));
                    }

                    if (!string.IsNullOrWhiteSpace(email))
                    {
                        sql += " AND Email LIKE @email";
                        parameters.Add(new SQLiteParameter("@email", $"%{email}%"));
                    }

                    if (minSalary.HasValue)
                    {
                        sql += " AND Salary >= @minSalary";
                        parameters.Add(new SQLiteParameter("@minSalary", minSalary.Value));
                    }

                    if (maxSalary.HasValue)
                    {
                        sql += " AND Salary <= @maxSalary";
                        parameters.Add(new SQLiteParameter("@maxSalary", maxSalary.Value));
                    }

                    sql += " ORDER BY CreatedAt DESC";

                    using (var adapter = new SQLiteDataAdapter(sql, conn))
                    {
                        foreach (var param in parameters)
                            adapter.SelectCommand.Parameters.Add(param);

                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في البحث: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// استيراد بيانات من ملف CSV
        /// </summary>
        public int ImportFromCSV(string filePath)
        {
            int importedCount = 0;

            try
            {
                string[] lines = File.ReadAllLines(filePath);
                if (lines.Length < 2) return 0;

                for (int i = 1; i < lines.Length; i++)
                {
                    string[] parts = lines[i].Split(',');
                    if (parts.Length >= 3)
                    {
                        string name = parts[0].Trim();
                        string email = parts[1].Trim();
                        if (decimal.TryParse(parts[2].Trim(), out decimal salary))
                        {
                            if (AddEmployee(name, email, salary))
                                importedCount++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في الاستيراد: {ex.Message}");
            }

            return importedCount;
        }

        /// <summary>
        /// تصدير البيانات إلى CSV
        /// </summary>
        public bool ExportToCSV(string filePath)
        {
            try
            {
                DataTable dt = GetAllEmployees();

                using (var writer = File.CreateText(filePath))
                {
                    // كتابة الرؤوس
                    writer.WriteLine("الاسم,البريد الإلكتروني,الراتب,تاريخ الإضافة");

                    // كتابة البيانات
                    foreach (DataRow row in dt.Rows)
                    {
                        writer.WriteLine($"\"{row["Name"]}\",\"{row["Email"]}\",{row["Salary"]},\"{row["CreatedAt"]}\"");
                    }
                }

                Console.WriteLine($"✓ تم التصدير إلى {filePath}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في التصدير: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Backup تلقائي
        /// </summary>
        public bool CreateBackup()
        {
            try
            {
                string backupDir = "backups";
                if (!Directory.Exists(backupDir))
                    Directory.CreateDirectory(backupDir);

                string backupPath = Path.Combine(backupDir, $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.db");
                File.Copy("app_data.db", backupPath, true);

                Console.WriteLine($"✓ Backup: {backupPath}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ في Backup: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Restore من Backup
        /// </summary>
        public bool RestoreFromBackup(string backupPath)
        {
            try
            {
                if (!File.Exists(backupPath))
                    throw new FileNotFoundException($"الملف {backupPath} غير موجود");

                // إنشاء backup للقاعدة الحالية قبل الاستعادة
                CreateBackup();

                File.Copy(backupPath, "app_data.db", true);
                Console.WriteLine($"✓ تم الاستعادة من {backupPath}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ في الاستعادة: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// الحصول على إحصائيات متقدمة
        /// </summary>
        public Dictionary<string, object> GetStatistics()
        {
            var stats = new Dictionary<string, object>();

            try
            {
                DataTable dt = GetAllEmployees();

                stats["TotalEmployees"] = dt.Rows.Count;
                stats["TotalSalary"] = dt.AsEnumerable().Sum(r => (decimal)r["Salary"]);
                stats["AverageSalary"] = dt.Rows.Count > 0 ? (decimal)stats["TotalSalary"] / dt.Rows.Count : 0;
                stats["MaxSalary"] = dt.Rows.Count > 0 ? dt.AsEnumerable().Max(r => (decimal)r["Salary"]) : 0;
                stats["MinSalary"] = dt.Rows.Count > 0 ? dt.AsEnumerable().Min(r => (decimal)r["Salary"]) : 0;

                // توزيع الموظفين حسب نطاقات الرواتب
                stats["Below3000"] = dt.AsEnumerable().Count(r => (decimal)r["Salary"] < 3000);
                stats["3000To5000"] = dt.AsEnumerable().Count(r => (decimal)r["Salary"] >= 3000 && (decimal)r["Salary"] <= 5000);
                stats["Above5000"] = dt.AsEnumerable().Count(r => (decimal)r["Salary"] > 5000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في الإحصائيات: {ex.Message}");
            }

            return stats;
        }

        /// <summary>
        /// تحديث راتب موظف بنسبة مئوية
        /// </summary>
        public bool UpdateSalaryByPercentage(int employeeId, decimal percentage)
        {
            try
            {
                DataTable dt = GetAllEmployees();
                DataRow row = dt.AsEnumerable().FirstOrDefault(r => (int)r["Id"] == employeeId);

                if (row == null) return false;

                decimal currentSalary = (decimal)row["Salary"];
                decimal newSalary = currentSalary * (1 + percentage / 100);

                return UpdateEmployee(employeeId, row["Name"].ToString(), row["Email"].ToString(), newSalary);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// الحصول على الموظفين المضافين في فترة زمنية معينة
        /// </summary>
        public DataTable GetEmployeesByDateRange(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT * FROM Employees WHERE CreatedAt BETWEEN @start AND @end ORDER BY CreatedAt DESC";

                    using (var adapter = new SQLiteDataAdapter(sql, conn))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@start", startDate);
                        adapter.SelectCommand.Parameters.AddWithValue("@end", endDate);

                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// Duplicate Detection - العثور على نسخ مكررة
        /// </summary>
        public DataTable FindDuplicates()
        {
            try
            {
                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = @"
                        SELECT Name, Email, COUNT(*) as Count
                        FROM Employees
                        GROUP BY Email
                        HAVING COUNT(*) > 1
                        ORDER BY Count DESC
                    ";

                    using (var adapter = new SQLiteDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// Defragment Database - تحسين الأداء
        /// </summary>
        public bool OptimizeDatabase()
        {
            try
            {
                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SQLiteCommand("VACUUM; ANALYZE;", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                Console.WriteLine("✓ تم تحسين قاعدة البيانات");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// حذف سجلات قديمة
        /// </summary>
        public int DeleteOldRecords(int daysOld)
        {
            try
            {
                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM Employees WHERE CreatedAt < datetime('now', '-' || @days || ' days')";

                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@days", daysOld);
                        int deletedCount = cmd.ExecuteNonQuery();
                        Console.WriteLine($"✓ تم حذف {deletedCount} سجل قديم");
                        return deletedCount;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ: {ex.Message}");
                return 0;
            }
        }
    }
}
