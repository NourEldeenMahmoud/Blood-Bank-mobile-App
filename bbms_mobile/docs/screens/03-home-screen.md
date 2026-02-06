# Home Screen - الشاشة الرئيسية

## نظرة عامة
الشاشة الرئيسية هي نقطة البداية بعد تسجيل الدخول. تعرض إحصائيات المستخدم، المواعيد القادمة، وإجراءات سريعة للوصول إلى الميزات الرئيسية.

## الملف
`lib/screens/home_screen.dart`

## شرح الكود

### البنية الأساسية
الشاشة تستخدم `StatefulWidget` لإدارة حالة البيانات وعرضها.

### المتغيرات الرئيسية
لا توجد متغيرات حالة محلية - جميع البيانات تأتي من Providers.

### دورة الحياة (Lifecycle)

#### `initState()`
- تستدعي `_loadData()` بعد بناء الواجهة باستخدام `addPostFrameCallback`

#### `_loadData()`
تحمّل البيانات من جميع الـProviders:
- **AppointmentsProvider**: تحميل المواعيد
- **DonationsProvider**: تحميل بيانات التبرعات
- **NotificationsProvider**: تحميل الإشعارات

### واجهة المستخدم (UI)

#### التصميم الهيكلي:
1. **AppBar مخصص**: 
   - أيقونة التطبيق (دم)
   - عنوان "Home"
   - زر الإشعارات مع عداد الإشعارات غير المقروءة

2. **رسالة الترحيب**:
   - "Welcome back, [اسم المستخدم]!"

3. **بطاقات الإحصائيات (Stats Cards)**:
   - **Total Donations**: عدد التبرعات الإجمالي
   - **Last Donated**: تاريخ آخر تبرع
   - **Eligibility**: حالة الأهلية للتبرع (Eligible/Not Eligible)

4. **بطاقة الموعد القادم**:
   - تعرض الموعد القادم إن وُجد
   - التاريخ والوقت والموقع
   - زر "View Details" للانتقال إلى تفاصيل المواعيد

5. **إجراءات سريعة (Quick Actions)**:
   - **Book Appointment**: حجز موعد جديد
   - **My Appointments**: عرض المواعيد
   - **Donation History**: سجل التبرعات
   - **Profile**: الملف الشخصي

6. **Bottom Navigation Bar**:
   - Home (نشط)
   - Appointments
   - Profile

### Widgets المخصصة

#### `_buildQuickActionCard()`
- بطاقة قابلة للنقر
- أيقونة ونص
- لون خلفية اختياري (للتمييز)

#### `_buildBottomNavItem()`
- عنصر في شريط التنقل السفلي
- أيقونة ونص
- حالة نشط/غير نشط

## كيفية عمل الشاشة

### 1. تحميل البيانات
عند فتح الشاشة:
1. يتم تحميل بيانات المستخدم من `AuthProvider`
2. تحميل المواعيد من `AppointmentsProvider`
3. تحميل بيانات التبرعات من `DonationsProvider`
4. تحميل الإشعارات من `NotificationsProvider`

### 2. عرض الإحصائيات
- **عدد التبرعات**: من `DonationsProvider.stats`
- **تاريخ آخر تبرع**: من `DonationsProvider.stats`
- **حالة الأهلية**: يتم حسابها باستخدام `EligibilityCalculator.isEligibleToDonate()`

### 3. الموعد القادم
- يتم الحصول على الموعد القادم من `AppointmentsProvider.nextAppointment`
- إذا وُجد موعد، يتم عرضه في بطاقة خاصة
- إذا لم يوجد، لا يتم عرض البطاقة

### 4. الإشعارات
- زر الإشعارات في AppBar
- عداد يظهر عدد الإشعارات غير المقروءة
- عند النقر، الانتقال إلى شاشة الإشعارات

### 5. الإجراءات السريعة
- شبكة من 4 بطاقات (2×2)
- كل بطاقة تؤدي إلى شاشة مختلفة
- "Book Appointment" له لون مميز (أحمر)

### 6. Bottom Navigation
- شريط تنقل سفلي ثابت
- Home نشط دائماً في هذه الشاشة
- النقر على Appointments أو Profile يؤدي إلى التنقل

## التقنيات والأدوات المستخدمة

### المكتبات (Packages)
- **flutter/material.dart**: واجهة Material Design
- **provider**: إدارة الحالة

### الملفات المستوردة
```dart
import '../config/theme.dart';                    // إعدادات الثيم
import '../providers/auth_provider.dart';        // Provider للمصادقة
import '../providers/appointments_provider.dart'; // Provider للمواعيد
import '../providers/donations_provider.dart';   // Provider للتبرعات
import '../providers/notifications_provider.dart'; // Provider للإشعارات
import '../utils/date_formatter.dart';           // تنسيق التواريخ
import '../utils/eligibility_calculator.dart';    // حساب الأهلية
import '../routes/app_router.dart';               // مسارات التطبيق
import '../widgets/stats_card.dart';              // بطاقة الإحصائيات
```

### Widgets المستخدمة
- **Scaffold**: الهيكل الأساسي
- **SafeArea**: تجنب مناطق النظام
- **SingleChildScrollView**: التمرير
- **Column & Row**: تخطيط العناصر
- **GridView**: شبكة الإجراءات السريعة
- **Consumer**: للاستماع إلى تغييرات Providers
- **StatsCard**: بطاقة إحصائيات مخصصة

### الخدمات المستخدمة
- **AuthProvider**: بيانات المستخدم الحالي
- **AppointmentsProvider**: إدارة المواعيد
- **DonationsProvider**: إدارة التبرعات والإحصائيات
- **NotificationsProvider**: إدارة الإشعارات
- **EligibilityCalculator**: حساب الأهلية للتبرع
- **DateFormatter**: تنسيق التواريخ والأوقات

## الميزات الخاصة

### 1. حساب الأهلية للتبرع
- يتم حساب الأهلية بناءً على تاريخ آخر تبرع
- القاعدة: يجب أن يكون آخر تبرع قبل 56 يوماً على الأقل
- عرض حالة واضحة (Eligible/Not Eligible) مع أيقونة

### 2. عداد الإشعارات
- عداد ديناميكي يظهر عدد الإشعارات غير المقروءة
- يظهر فقط إذا كان العدد أكبر من 0
- يظهر "9+" إذا كان العدد أكبر من 9

### 3. بطاقة الموعد القادم
- تظهر فقط إذا كان هناك موعد قادم
- تعرض معلومات كاملة: التاريخ، الوقت، الموقع
- زر للانتقال إلى تفاصيل المواعيد

### 4. إحصائيات شاملة
- عدد التبرعات الإجمالي
- تاريخ آخر تبرع
- حالة الأهلية الحالية

### 5. إجراءات سريعة
- وصول سريع إلى الميزات الرئيسية
- تصميم بصري جذاب
- بطاقة "Book Appointment" مميزة بلون أحمر

## التكامل مع الشاشات الأخرى
- **BookAppointmentScreen**: حجز موعد جديد
- **MyAppointmentsScreen**: عرض المواعيد
- **DonationHistoryScreen**: سجل التبرعات
- **ProfileScreen**: الملف الشخصي
- **NotificationsScreen**: الإشعارات

## البيانات المعروضة

### من DonationsProvider:
```dart
stats = {
  'totalDonations': int,
  'lastDonationDate': String (ISO8601),
  'livesSaved': int
}
```

### من AppointmentsProvider:
```dart
nextAppointment = {
  'transfusionID': int,
  'appointmentDate': DateTime,
  'appointmentTime': String,
  'location': String,
  'formattedDate': String
}
```

### من NotificationsProvider:
```dart
unreadCount = int
```

## ملاحظات التطوير
- الشاشة تستخدم `Consumer` متعدد للاستماع إلى عدة Providers
- استخدام `addPostFrameCallback` لضمان تحميل البيانات بعد بناء الواجهة
- التصميم متجاوب مع أحجام الشاشات المختلفة
- دعم الوضع الفاتح والداكن
- استخدام `mounted` للتحقق قبل التحديث



