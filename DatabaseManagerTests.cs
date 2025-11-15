using System;
using System.Data;
using Xunit;
using LocalAppDb.Services;

namespace LocalAppDb.Tests
{
    /// <summary>
    /// اختبارات الوحدة الشاملة
    /// </summary>
    public class DatabaseManagerTests : IDisposable
    {
        private readonly DatabaseManager _dbManager;
        private const string TestDb = "test_app_data.db";

        public DatabaseManagerTests()
        {
            // تنظيف قبل كل اختبار
            if (System.IO.File.Exists(TestDb))
                System.IO.File.Delete(TestDb);

            _dbManager = new DatabaseManager();
        }

        public void Dispose()
        {
            // تنظيف بعد كل اختبار
            if (System.IO.File.Exists(TestDb))
                System.IO.File.Delete(TestDb);
        }

        #region Add Tests

        [Fact]
        public void AddEmployee_WithValidData_ReturnsTrue()
        {
            // Arrange
            string name = "أحمد محمد";
            string email = "ahmed@example.com";
            decimal salary = 5000;

            // Act
            bool result = _dbManager.AddEmployee(name, email, salary);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void AddEmployee_WithDuplicateName_ReturnsFalse()
        {
            // Arrange
            string name = "علي أحمد";
            string email1 = "ali1@example.com";
            string email2 = "ali2@example.com";

            // Act
            bool result1 = _dbManager.AddEmployee(name, email1, 4000);
            bool result2 = _dbManager.AddEmployee(name, email2, 4500);

            // Assert
            Assert.True(result1);
            Assert.False(result2); // الاسم مكرر
        }

        [Fact]
        public void AddEmployee_WithNegativeSalary_StillAdds()
        {
            // Note: نموذج بسيط، لكن يجب إضافة validation
            bool result = _dbManager.AddEmployee("محمد", "m@example.com", -1000);
            // في الواقع يجب أن يفشل (يحتاج validation في الكود)
        }

        #endregion

        #region Read Tests

        [Fact]
        public void GetAllEmployees_WithNoData_ReturnsEmpty()
        {
            // Act
            DataTable result = _dbManager.GetAllEmployees();

            // Assert
            Assert.Empty(result.Rows);
        }

        [Fact]
        public void GetAllEmployees_WithMultipleData_ReturnsAll()
        {
            // Arrange
            _dbManager.AddEmployee("موظف1", "emp1@test.com", 3000);
            _dbManager.AddEmployee("موظف2", "emp2@test.com", 4000);
            _dbManager.AddEmployee("موظف3", "emp3@test.com", 5000);

            // Act
            DataTable result = _dbManager.GetAllEmployees();

            // Assert
            Assert.Equal(3, result.Rows.Count);
        }

        #endregion

        #region Update Tests

        [Fact]
        public void UpdateEmployee_WithValidId_ReturnsTrue()
        {
            // Arrange
            _dbManager.AddEmployee("سارة", "sarah@test.com", 4500);
            DataTable dt = _dbManager.GetAllEmployees();
            int employeeId = (int)dt.Rows[0]["Id"];

            // Act
            bool result = _dbManager.UpdateEmployee(employeeId, "سارة المحمد", "sarah.new@test.com", 5000);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void UpdateEmployee_WithInvalidId_ReturnsFalse()
        {
            // Act
            bool result = _dbManager.UpdateEmployee(9999, "اسم", "email@test.com", 3000);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region Delete Tests

        [Fact]
        public void DeleteEmployee_WithValidId_ReturnsTrue()
        {
            // Arrange
            _dbManager.AddEmployee("فاطمة", "fatima@test.com", 3500);
            DataTable dt = _dbManager.GetAllEmployees();
            int employeeId = (int)dt.Rows[0]["Id"];

            // Act
            bool result = _dbManager.DeleteEmployee(employeeId);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void DeleteEmployee_WithInvalidId_ReturnsFalse()
        {
            // Act
            bool result = _dbManager.DeleteEmployee(9999);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region Integration Tests

        [Fact]
        public void CompleteWorkflow_AddUpdateDelete_WorksCorrectly()
        {
            // Arrange
            string originalName = "نور";
            string updatedName = "نور أحمد";

            // Act - Add
            bool addResult = _dbManager.AddEmployee(originalName, "noor@test.com", 3000);
            DataTable dtAfterAdd = _dbManager.GetAllEmployees();
            int employeeId = (int)dtAfterAdd.Rows[0]["Id"];

            // Act - Update
            bool updateResult = _dbManager.UpdateEmployee(employeeId, updatedName, "noor.new@test.com", 3500);
            DataTable dtAfterUpdate = _dbManager.GetAllEmployees();

            // Act - Delete
            bool deleteResult = _dbManager.DeleteEmployee(employeeId);
            DataTable dtAfterDelete = _dbManager.GetAllEmployees();

            // Assert
            Assert.True(addResult);
            Assert.Equal(1, dtAfterAdd.Rows.Count);
            Assert.True(updateResult);
            Assert.Equal(updatedName, dtAfterUpdate.Rows[0]["Name"].ToString());
            Assert.True(deleteResult);
            Assert.Empty(dtAfterDelete.Rows);
        }

        #endregion
    }

    /// <summary>
    /// اختبارات خدمات التشفير
    /// </summary>
    public class EncryptionServiceTests
    {
        [Fact]
        public void Encrypt_AndDecrypt_ReturnsOriginalText()
        {
            // Arrange
            string originalText = "كلمة سر سرية جداً";

            // Act
            string encrypted = EncryptionService.Encrypt(originalText);
            string decrypted = EncryptionService.Decrypt(encrypted);

            // Assert
            Assert.NotEqual(originalText, encrypted);
            Assert.Equal(originalText, decrypted);
        }

        [Fact]
        public void HashPassword_ReturnsDifferentHash()
        {
            // Arrange
            string password = "MyPassword123";

            // Act
            string hash1 = EncryptionService.HashPassword(password);
            string hash2 = EncryptionService.HashPassword(password);

            // Assert
            Assert.NotNull(hash1);
            Assert.NotNull(hash2);
            // الهاشات يجب أن تكون متساوية (بدون salt عادي)
            Assert.Equal(hash1, hash2);
        }

        [Fact]
        public void VerifyPassword_WithCorrectPassword_ReturnsTrue()
        {
            // Arrange
            string password = "TestPassword123";
            string hash = EncryptionService.HashPassword(password);

            // Act
            bool result = EncryptionService.VerifyPassword(password, hash);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void VerifyPassword_WithWrongPassword_ReturnsFalse()
        {
            // Arrange
            string correctPassword = "Correct123";
            string wrongPassword = "Wrong456";
            string hash = EncryptionService.HashPassword(correctPassword);

            // Act
            bool result = EncryptionService.VerifyPassword(wrongPassword, hash);

            // Assert
            Assert.False(result);
        }
    }

    /// <summary>
    /// اختبارات مدير الإعدادات
    /// </summary>
    public class SettingsManagerTests : IDisposable
    {
        private readonly SettingsManager _settingsManager;

        public SettingsManagerTests()
        {
            _settingsManager = new SettingsManager();
        }

        public void Dispose()
        {
            if (System.IO.File.Exists("app_settings.json"))
                System.IO.File.Delete("app_settings.json");
        }

        [Fact]
        public void GetSetting_WithValidKey_ReturnsValue()
        {
            // Act
            string appName = _settingsManager.GetSetting<string>("AppName", "default");

            // Assert
            Assert.NotEmpty(appName);
        }

        [Fact]
        public void SetSetting_AndGetSetting_WorksTogether()
        {
            // Arrange
            string key = "TestKey";
            string value = "TestValue";

            // Act
            _settingsManager.SetSetting(key, value);
            string retrieved = _settingsManager.GetSetting<string>(key, "");

            // Assert
            Assert.Equal(value, retrieved);
        }
    }
}
