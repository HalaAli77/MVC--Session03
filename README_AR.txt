مشروع Gym Management MVC
========================

المشروع معمول للتطبيق على موضوعات Session 03:
1) Repository Pattern: فصل التعامل مع قاعدة البيانات داخل PlanRepository.
2) SOLID:
   - Single Responsibility: الـ Controller مسؤول عن طلبات المستخدم، والـ Repository مسؤول عن البيانات.
   - Dependency Inversion: الـ Controller يتعامل مع IPlanRepository وليس PlanRepository مباشرة.
3) Dependency Injection: تسجيل الخدمات في Program.cs وحقن Repository عن طريق Constructor.
4) Service Lifetimes: استخدام AddScoped للـ Repository و DbContext.
5) appsettings.json: Connection String خارج كود C#.
6) Edit GET: جلب الخطة وعرض بياناتها في الفورم.
7) ViewData و ViewBag: عنوان الصفحة ومعلومة MaxDays.
8) TempData: رسالة نجاح بعد التحويل إلى صفحة Index.
9) Edit POST: استقبال البيانات والتحقق من ModelState.
10) ViewModel: UpdatePlanViewModel يحتوي فقط على الحقول المسموح بتعديلها.
11) Anti-Forgery Token: موجود تلقائياً مع Form Tag Helper و [ValidateAntiForgeryToken].
12) PRG: بعد الحفظ يتم RedirectToAction بدلاً من عرض الصفحة مباشرة.

طريقة التشغيل على Visual Studio
--------------------------------
المتطلبات:
- Visual Studio 2022
- .NET 8 SDK
- SQL Server LocalDB (يأتي غالباً مع Visual Studio عند اختيار مكونات SQL Server Data Tools / LocalDB)

الخطوات:
1) فك ضغط الملف.
2) افتح GymManagementMVC.csproj باستخدام Visual Studio.
3) انتظر استعادة NuGet Packages.
4) تأكد أن SQL Server LocalDB مثبت.
5) اضغط F5 أو زر Start.

المشروع يستخدم قاعدة بيانات:
GymManagementDb

ويحاول إنشاء قاعدة البيانات وإضافة خطتين تجريبيتين أول مرة يعمل فيها.

لو ظهر خطأ في الاتصال بقاعدة البيانات:
- افتح View > SQL Server Object Explorer وتأكد من وجود (localdb)\\MSSQLLocalDB.
- لو عندك SQL Server باسم مختلف، عدّل Connection String في appsettings.json.

تجربة المشروع:
1) ستظهر صفحة الخطط.
2) اضغط Edit بجانب أي خطة.
3) غيّر Description أو Duration أو Price.
4) جرّب إدخال Duration = 0 أو Price = -5 لتشاهد Validation.
5) اضغط Save Changes، ثم ستعود إلى Index وتظهر رسالة النجاح.
6) جرّب Create Plan لإضافة خطة جديدة.

ملاحظات:
- المشروع يستخدم SQL Server LocalDB مثل فكرة المحاضرة.
- استخدمنا EnsureCreated للتبسيط التعليمي. لو أردت استخدام Migrations لاحقاً، لا تخلط بين EnsureCreated و Migrations على نفس قاعدة البيانات.
- هذا مشروع تدريبي مبسط، وليس نظاماً جاهزاً للاستخدام التجاري.
