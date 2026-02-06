# Profile Screen - شاشة الملف الشخصي

## نظرة عامة
شاشة الملف الشخصي تعرض معلومات المستخدم الشخصية وإحصائيات التبرعات. تسمح أيضاً بتعديل الملف الشخصي وتسجيل الخروج.

## الملف
`lib/screens/profile_screen.dart`

## شرح الكود

### البنية الأساسية
الشاشة تستخدم `StatefulWidget` لإدارة حالة البيانات وعرضها.

### المتغيرات الرئيسية
لا توجد متغيرات حالة محلية - جميع البيانات تأتي من Providers.

### دورة الحياة (Lifecycle)

#### `initState()`
- تستدعي `_loadData()` بعد بناء الواجهة

#### `_loadData()`
تحمّل البيانات من Providers:
- **ProfileProvider**: تحميل بيانات الملف الشخصي
- **DonationsProvider**: تحميل إحصائيات التبرعات

#### `_handleLogout()`
1. عرض حوار تأكيد لتسجيل الخروج
2. إذا أكد المستخدم:
   - استدعاء `AuthProvider.logout()`
   - مسح جميع البيانات المحفوظة
   - التوجيه إلى شاشة تسجيل الدخول
   - عرض رسالة نجاح

### واجهة المستخدم (UI)

#### التصميم الهيكلي:
1. **AppBar**: 
   - عنوان "Profile"
   - العنوان في المنتصف

2. **رأس الملف الشخصي**:
   - **CircleAvatar**: صورة المستخدم (أيقونة افتراضية)
   - **الاسم الكامل**: من بيانات المستخدم
   - **البريد الإلكتروني**: من بيانات المستخدم

3. **التفاصيل الشخصية**:
   - عنوان "Personal Details"
   - بطاقات تفاصيل:
     - **رقم الهاتف**: مع أيقونة هاتف
     - **فصيلة الدم**: مع أيقونة دم
     - **تاريخ الميلاد**: مع أيقونة كعكة

4. **إحصائيات التبرعات**:
   - عنوان "Donation Statistics"
   - بطاقة إحصائيات تحتوي على:
     - **Total Donations**: عدد التبرعات الإجمالي
     - **Lives Saved**: عدد الأرواح المنقذة
     - **Last Donation**: تاريخ آخر تبرع
     - **Next Eligible**: تاريخ الأهلية التالية للتبرع

5. **أزرار الإجراءات**:
   - **Edit Profile**: تعديل الملف الشخصي
   - **Logout**: تسجيل الخروج (لون أحمر)

### Widgets المخصصة

#### `_buildDetailCard()`
- بطاقة تفاصيل مع أيقونة ونص
- تصميم موحد لجميع التفاصيل

## كيفية عمل الشاشة

### 1. تحميل البيانات
عند فتح الشاشة:
1. الحصول على بيانات المستخدم من `AuthProvider`
2. تحميل بيانات الملف الشخصي من `ProfileProvider`
3. تحميل إحصائيات التبرعات من `DonationsProvider`

### 2. عرض المعلومات الشخصية
- الاسم الكامل من `AuthProvider.currentUser`
- البريد الإلكتروني من `ProfileProvider.user`
- رقم الهاتف من `AuthProvider.currentUser`
- فصيلة الدم من `ProfileProvider.user`
- تاريخ الميلاد من `ProfileProvider.user`

### 3. عرض إحصائيات التبرعات
- **عدد التبرعات**: من `DonationsProvider.stats`
- **الأرواح المنقذة**: من `DonationsProvider.stats`
- **تاريخ آخر تبرع**: من `DonationsProvider.stats`
- **تاريخ الأهلية التالية**: يتم حسابه باستخدام `EligibilityCalculator.getNextEligibleDate()`

### 4. تعديل الملف الشخصي
- زر "Edit Profile" يؤدي إلى `EditProfileScreen`
- يمكن تعديل البريد الإلكتروني والعنوان

### 5. تسجيل الخروج
- يتطلب تأكيد من المستخدم
- بعد التأكيد:
  - مسح بيانات المستخدم من التخزين المحلي
  - مسح Token المصادقة
  - التوجيه إلى شاشة تسجيل الدخول
  - مسح جميع المواعيد والإشعارات من الذاكرة

## التقنيات والأدوات المستخدمة

### المكتبات (Packages)
- **flutter/material.dart**: واجهة Material Design
- **provider**: إدارة الحالة

### الملفات المستوردة
```dart
import '../config/theme.dart';                    // إعدادات الثيم
import '../providers/profile_provider.dart';      // Provider للملف الشخصي
import '../providers/donations_provider.dart';   // Provider للتبرعات
import '../providers/auth_provider.dart';         // Provider للمصادقة
import '../utils/date_formatter.dart';            // تنسيق التواريخ
import '../utils/eligibility_calculator.dart';    // حساب الأهلية
import '../widgets/custom_button.dart';           // زر مخصص
import '../routes/app_router.dart';               // مسارات التطبيق
import '../utils/error_handler.dart';             // معالجة الأخطاء
```

### Widgets المستخدمة
- **Scaffold**: الهيكل الأساسي
- **AppBar**: شريط العنوان
- **SingleChildScrollView**: التمرير
- **CircleAvatar**: صورة المستخدم
- **Container**: بطاقات التفاصيل
- **Column & Row**: تخطيط العناصر
- **CustomButton**: زر مخصص
- **Consumer**: للاستماع إلى تغييرات Providers
- **AlertDialog**: حوار التأكيد

### الخدمات المستخدمة
- **ProfileProvider**: إدارة بيانات الملف الشخصي
- **DonationsProvider**: إدارة التبرعات والإحصائيات
- **AuthProvider**: بيانات المستخدم الحالي والمصادقة
- **EligibilityCalculator**: حساب الأهلية للتبرع
- **DateFormatter**: تنسيق التواريخ
- **ErrorHandler**: عرض رسائل النجاح/الخطأ

## الميزات الخاصة

### 1. عرض شامل للمعلومات
- معلومات شخصية كاملة
- إحصائيات تفصيلية للتبرعات
- تصميم منظم وسهل القراءة

### 2. حساب الأهلية التالية
- يتم حساب تاريخ الأهلية التالية بناءً على آخر تبرع
- القاعدة: 56 يوماً بعد آخر تبرع
- عرض واضح للتاريخ

### 3. إحصائيات متعددة
- عدد التبرعات الإجمالي
- عدد الأرواح المنقذة (تقدير)
- تاريخ آخر تبرع
- تاريخ الأهلية التالية

### 4. تسجيل الخروج الآمن
- يتطلب تأكيد من المستخدم
- مسح شامل لجميع البيانات
- التوجيه الآمن إلى شاشة تسجيل الدخول

### 5. تعديل الملف الشخصي
- زر واضح للانتقال إلى شاشة التعديل
- يمكن تعديل البريد الإلكتروني والعنوان

## البيانات المعروضة

### من AuthProvider:
```dart
currentUser = {
  'mobileUserID': int,
  'fullName': String,
  'phoneNumber': String
}
```

### من ProfileProvider:
```dart
user = {
  'email': String,
  'bloodType': String,
  'dateOfBirth': DateTime,
  'address': String
}
```

### من DonationsProvider:
```dart
stats = {
  'totalDonations': int,
  'livesSaved': int,
  'lastDonationDate': String (ISO8601)
}
```

## التكامل مع الشاشات الأخرى
- **EditProfileScreen**: تعديل الملف الشخصي
- **LoginScreen**: بعد تسجيل الخروج
- **HomeScreen**: العودة إلى الشاشة الرئيسية

## ملاحظات التطوير
- الصورة الشخصية افتراضية (أيقونة شخص)
- يمكن إضافة رفع صورة شخصية في المستقبل
- إحصائيات الأرواح المنقذة تقديرية (يمكن تحسينها)
- تسجيل الخروج يمسح جميع البيانات المحلية
- التصميم متجاوب مع أحجام الشاشات المختلفة
- دعم الوضع الفاتح والداكن
- استخدام `mounted` للتحقق قبل التحديث



