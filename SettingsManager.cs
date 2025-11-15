using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;

namespace LocalAppDb.Services
{
    /// <summary>
    /// إدارة إعدادات التطبيق
    /// </summary>
    public class SettingsManager
    {
        private const string SettingsFile = "app_settings.json";
        private Dictionary<string, object> _settings;

        public SettingsManager()
        {
            LoadSettings();
        }

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(SettingsFile))
                {
                    string json = File.ReadAllText(SettingsFile);
                    _settings = JsonSerializer.Deserialize<Dictionary<string, object>>(json) ?? new();
                }
                else
                {
                    _settings = GetDefaultSettings();
                    SaveSettings();
                }
            }
            catch
            {
                _settings = GetDefaultSettings();
            }
        }

        public void SaveSettings()
        {
            string json = JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsFile, json);
        }

        public T GetSetting<T>(string key, T defaultValue = default)
        {
            if (_settings.TryGetValue(key, out var value))
            {
                if (value is JsonElement elem)
                    return JsonSerializer.Deserialize<T>(elem.GetRawText()) ?? defaultValue;
                return (T)value;
            }
            return defaultValue;
        }

        public void SetSetting<T>(string key, T value)
        {
            _settings[key] = value;
            SaveSettings();
        }

        private Dictionary<string, object> GetDefaultSettings()
        {
            return new Dictionary<string, object>
            {
                { "AppName", "نظام إدارة الموظفين" },
                { "Version", "1.0.0" },
                { "Theme", "Light" },
                { "Language", "Arabic" },
                { "AutoBackup", true },
                { "BackupInterval", 24 }, // ساعات
                { "MaxLogDays", 30 },
                { "EnableEncryption", true },
                { "RowsPerPage", 50 },
                { "DateFormat", "yyyy-MM-dd" },
                { "CurrencySymbol", "ريال" }
            };
        }

        public void ResetToDefaults()
        {
            _settings = GetDefaultSettings();
            SaveSettings();
        }
    }
}
