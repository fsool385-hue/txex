using System;
using System.Data;
using System.Linq;

namespace LocalAppDb.Services
{
    /// <summary>
    /// خدمة توليد التقارير
    /// </summary>
    public class ReportGenerator
    {
        private readonly DatabaseManager _dbManager;

        public ReportGenerator(DatabaseManager dbManager)
        {
            _dbManager = dbManager;
        }

        /// <summary>
        /// تقرير إحصائيات الموظفين
        /// </summary>
        public string GenerateSummaryReport()
        {
            try
            {
                DataTable dt = _dbManager.GetAllEmployees();

                if (dt.Rows.Count == 0)
                    return "لا توجد بيانات للتقرير";

                decimal totalSalary = 0;
                decimal avgSalary = 0;
                decimal maxSalary = 0;
                decimal minSalary = decimal.MaxValue;

                foreach (DataRow row in dt.Rows)
                {
                    decimal salary = (decimal)row["Salary"];
                    totalSalary += salary;
                    maxSalary = Math.Max(maxSalary, salary);
                    minSalary = Math.Min(minSalary, salary);
                }

                avgSalary = totalSalary / dt.Rows.Count;

                return $@"
═════════════════════════════════════════════════════
                تقرير الموظفين الإجمالي
═════════════════════════════════════════════════════
عدد الموظفين:          {dt.Rows.Count}
إجمالي الرواتب:        {totalSalary:N2} ريال
متوسط الراتب:          {avgSalary:N2} ريال
أعلى راتب:             {maxSalary:N2} ريال
أقل راتب:              {minSalary:N2} ريال
التاريخ:               {DateTime.Now:yyyy-MM-dd HH:mm}
═════════════════════════════════════════════════════
";
            }
            catch (Exception ex)
            {
                return $"خطأ في توليد التقرير: {ex.Message}";
            }
        }

        /// <summary>
        /// تقرير تفصيلي لموظف واحد
        /// </summary>
        public string GenerateEmployeeDetailedReport(int employeeId)
        {
            try
            {
                DataTable dt = _dbManager.GetAllEmployees();
                DataRow row = dt.AsEnumerable().FirstOrDefault(r => (int)r["Id"] == employeeId);

                if (row == null)
                    return $"الموظف {employeeId} غير موجود";

                return $@"
═════════════════════════════════════════════════════
                      بيانات الموظف
═════════════════════════════════════════════════════
المعرّف:                {row["Id"]}
الاسم:                  {row["Name"]}
البريد الإلكتروني:      {row["Email"]}
الراتب:                 {row["Salary"]:N2} ريال
تاريخ الإضافة:         {row["CreatedAt"]}
═════════════════════════════════════════════════════
";
            }
            catch (Exception ex)
            {
                return $"خطأ: {ex.Message}";
            }
        }

        /// <summary>
        /// تقرير الموظفين بحسب نطاق الراتب
        /// </summary>
        public string GenerateSalaryRangeReport(decimal minSalary, decimal maxSalary)
        {
            try
            {
                DataTable dt = _dbManager.GetAllEmployees();
                var filtered = dt.AsEnumerable()
                    .Where(r => (decimal)r["Salary"] >= minSalary && (decimal)r["Salary"] <= maxSalary)
                    .ToList();

                if (filtered.Count == 0)
                    return $"لا توجد موظفين برواتب بين {minSalary} و {maxSalary}";

                string report = $"تقرير الموظفين برواتب بين {minSalary} و {maxSalary}\n";
                report += "═══════════════════════════════════════\n";

                foreach (var row in filtered)
                {
                    report += $"• {row["Name"]} - {row["Salary"]:N2} ريال\n";
                }

                return report;
            }
            catch (Exception ex)
            {
                return $"خطأ: {ex.Message}";
            }
        }
    }
}
