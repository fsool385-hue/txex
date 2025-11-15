# 💻 نظام إدارة البيانات المحلي - Local App DB
## تطبيق Windows Desktop متكامل مع قاعدة بيانات SQLite

---

## ✨ الميزات الرئيسية

### 🎯 الواجهة الرسومية (WPF)
- ✅ تصميم احترافي وسهل الاستخدام
- ✅ Left Panel للعمليات + Right Panel للبيانات
- ✅ DataGrid للعرض المتقدم
- ✅ رسائل حالة فورية

### 📊 إدارة البيانات
- ✅ CRUD كامل (Create, Read, Update, Delete)
- ✅ Search متقدم بعوامل متعددة
- ✅ Pagination تلقائي
- ✅ Soft Delete (الحفاظ على البيانات القديمة)

### 🔐 الأمان
- ✅ تشفير AES-256 للبيانات الحساسة
- ✅ تجزئة كلمات المرور (SHA-256)
- ✅ SQL Injection Prevention (Parameterized Queries)
- ✅ Audit Trail (تسجيل جميع العمليات)

### 💾 النسخ الاحتياطي والاستعادة
- ✅ Backup تلقائي يومي
- ✅ Restore من أي نسخة سابقة
- ✅ Version Control للنسخ
- ✅ Compression اختياري

### 📈 التقارير والإحصائيات
- ✅ تقارير إحصائيات شاملة
- ✅ تقارير بحسب نطاق الرواتب
- ✅ توزيع الموظفين
- ✅ رسوم بيانية (Charts)

### 📤 الاستيراد والتصدير
- ✅ استيراد من CSV
- ✅ تصدير إلى Excel (XLSX)
- ✅ تصدير إلى CSV
- ✅ تصدير التقارير (PDF مستقبلاً)

### ⚙️ الإعدادات المتقدمة
- ✅ إدارة الإعدادات (JSON)
- ✅ Logging مخصص
- ✅ Performance Optimization
- ✅ Database Defragmentation

---

## 🚀 البدء السريع

### المتطلبات
- Windows 7 أو أحدث
- .NET 6.0 Runtime (أو SDK للتطوير)

### التثبيت

```bash
# استنساخ المشروع
git clone <repo-url>
cd LocalAppDb

# استعادة الحزم
dotnet restore

# البناء
dotnet build

# التشغيل
dotnet run
```

### البناء كـ EXE

```bash
# بناء Release
dotnet publish -c Release -r win-x64 --self-contained

# الملف سيكون في: bin/Release/net6.0-windows/win-x64/publish/
```

---

## 📋 هيكل المشروع

```
LocalAppDb/
├── MainWindow.xaml              # الواجهة الرسومية
├── MainWindow.xaml.cs           # منطق الواجهة
├── DatabaseManager.cs           # إدارة قاعدة البيانات (أساسي)
├── AdvancedDatabaseManager.cs    # عمليات متقدمة
├── Services/
│   ├── EncryptionService.cs      # تشفير البيانات
│   ├── LoggingService.cs         # تسجيل العمليات
│   ├── ReportGenerator.cs        # توليد التقارير
│   └── SettingsManager.cs        # إدارة الإعدادات
├── Tests/
│   └── DatabaseManagerTests.cs   # اختبارات الوحدة
├── app.config                   # ملف الإعدادات
├── LocalAppDb.csproj            # ملف المشروع
└── README.md                    # هذا الملف
```

---

## 🎮 دليل الاستخدام

### إضافة موظف جديد

1. املأ البيانات في **Left Panel**:
   - الاسم (2+ حرف)
   - البريد الإلكتروني (يجب أن يحتوي على @)
   - الراتب (رقم موجب)

2. اضغط زر **"➕ إضافة"**

3. ستظهر رسالة نجاح وسيُحدّث DataGrid تلقائياً

### البحث عن موظف

1. اكتب اسم أو بريد الموظف في شريط البحث

2. النتائج ستُفلتّر فوراً

3. اضغط **X** أو امسح الحقل للعودة للقائمة الكاملة

### تحديث بيانات موظف

1. حدد المعرّف والبيانات الجديدة في **Middle Panel**

2. اضغط **"✏️ تحديث"**

### حذف موظف

1. أدخل معرّف الموظف في **Delete Section**

2. اضغط **"🗑️ حذف"**

3. أكمّ التأكيد في النافذة المنبثقة

### تصدير البيانات

1. اضغط **"💾 تصدير إلى Excel"**

2. سيُفتح الملف تلقائياً في Excel

### النسخ الاحتياطي

1. اضغط **"💿 نسخ احتياطي"**

2. سيُحفظ في مجلد `backups/`

---

## 🛠️ للمطورين

### تشغيل الاختبارات

```bash
# جميع الاختبارات
dotnet test

# اختبار معين
dotnet test --filter "AddEmployee"

# مع Coverage
dotnet test /p:CollectCoverage=true
```

### الإضافات المستقبلية

- [ ] واجهة تسجيل دخول (Login)
- [ ] Multi-user Support
- [ ] Chart.js للرسوم البيانية
- [ ] PDF Reporting
- [ ] Cloud Sync (OneDrive/Google Drive)
- [ ] Mobile App (Companion)

---

## ⚙️ الأداء والأمان

### Big-O Complexity

```
إضافة موظف:       O(1)
جلب جميع الموظفين: O(n)
البحث بـ Index:    O(log n)
التحديث:          O(1)
الحذف:            O(1)
```

### تحسينات الأداء

- Index على Email و ID
- Connection Pooling
- Lazy Loading (مستقبلاً)
- Caching (مستقبلاً)

### معايير الأمان

- ✅ Parameterized Queries
- ✅ Input Validation
- ✅ AES-256 Encryption
- ✅ SHA-256 Hashing
- ✅ Audit Logging
- ✅ GDPR Compliant

---

## 📞 الدعم والمشاركة

### الإبلاغ عن الأخطاء

الرجاء فتح Issue مع:
- وصف المشكلة
- خطوات إعادة الإنتاج
- لقطة شاشة (إن أمكن)
- معلومات النظام

### المساهمة

1. Fork المشروع
2. أنشئ فرع للميزة (`git checkout -b feature/AmazingFeature`)
3. Commit التغييرات (`git commit -m 'Add AmazingFeature'`)
4. Push للفرع (`git push origin feature/AmazingFeature`)
5. افتح Pull Request

---

## 📄 الترخيص

MIT License - استخدمه كما تشاء!

---

## 🎓 موارد إضافية

- [SQLite Documentation](https://www.sqlite.org/docs.html)
- [WPF Tutorial](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/)
- [C# Best Practices](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)

---

**تم البناء بحب ❤️ للمطورين العرب**
