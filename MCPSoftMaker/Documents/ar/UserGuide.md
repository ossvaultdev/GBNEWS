<div dir="rtl">

# MCPSoftMaker: دليل المستخدم

[English](../UserGuide.md) | [Français](../fr/UserGuide.md) | [Deutsch](../de/UserGuide.md) | [Italiano](../it/UserGuide.md) | [Español](../es/UserGuide.md) | [Português](../pt/UserGuide.md) | [中文](../zh/UserGuide.md) | [日本語](../ja/UserGuide.md) | **العربية** | [Русский](../ru/UserGuide.md)

> الواجهة الإنجليزية والمستندات الإنجليزية هي المرجع: كتب Claude الترجمات ولم يراجعها متحدثون أصليون.

كيفية تثبيت MCPSoftMaker ثم إنشاء برامجك وتشغيلها ومشاركتها واستخدامها، خطوة بخطوة. لوصف كل صفحة وخيار وتنسيق، اقرأ [الدليل المرجعي](Guide.md).

![صفحة DESIGN في مشروع](design.png)

*مساحة عمل: المشاريع وشجرة التصميم ولوحة العناصر والشاشة المرسومة والخصائص.*

## 1. ما يمكنك فعله به

يصنع MCPSoftMaker برامج دون أن تكتب شيفرتها بنفسك. ترسم الشاشات والروابط والدوال بشاشة مرئية. ثم يكتب Claude Code الشيفرة المصدرية في مشروع حقيقي على قرصك، يمكنك تشغيله واختباره وتعديله ونشره.

| تريد | اقرأ |
| --- | --- |
| تثبيت البرنامج | الفصل 2 |
| رؤية برنامج يعمل خلال خمس دقائق | الفصل 3 |
| صنع برنامجك الخاص | الفصول من 4 إلى 7 |
| حفظ مشروع أو نسخه أو مشاركته | الفصل 8 |
| استخدام برامجك الجاهزة كل يوم | الفصل 9 |
| العمل من محادثة مع Claude | الفصل 10 |
| حل مشكلة | الفصل 12 |

## 2. التثبيت

### 2.1 ما تحتاج إليه

| الأداة | لازمة من أجل | التحقق في الطرفية |
| --- | --- | --- |
| Windows 10 أو 11، أو Linux مع سطح مكتب رسومي، أو macOS | MCPSoftMaker |  |
| ‎.NET 11 SDK، ‏https://dotnet.microsoft.com | MCPSoftMaker ومشاريع C#‎ | `dotnet --version` |
| Git، ‏https://git-scm.com | سجل كل مشروع | `git --version` |
| Claude Code أو إضافته في Visual Studio Code، مع تسجيل الدخول | كتابة البرامج. لا تحتاج إليه الأمثلة الكاملة | `claude --version` |

تحتاج كل لغة إلى أدواتها الخاصة. ثبّت فقط ما تستخدمه:

| اللغة | ثبّت |
| --- | --- |
| C#‎ | لا شيء آخر. لاستخدام ‎.NET MAUI على حاسوب، شغّل مرة واحدة كمسؤول: `dotnet workload install maui-windows` |
| Python | Python 3 من https://www.python.org |
| TypeScript أو JavaScript | Node.js من https://nodejs.org |
| Java | Java JDK وMaven، ‏https://maven.apache.org |
| Rust | Rust من https://rustup.rs. على Windows، يعرض برنامج تثبيته أيضًا أدوات C++ الخاصة بـ Visual Studio: وافق عليها |
| Android application | Android Studio الذي يتضمن Java وAndroid SDK |
| Local language models | Ollama، ‏https://ollama.com |

عرّف Git بنفسك، مرة واحدة لكل حاسوب:

<div dir="ltr">

```
git config --global user.name "Your name"
git config --global user.email "you@example.com"
```

</div>

### 2.2 الحصول على البرنامج

<div dir="ltr">

```
git clone https://github.com/ossvaultdev/GBNEWS.git
cd GBNEWS
```

</div>

### 2.3 تثبيته مع أيقونة

على Windows:

<div dir="ltr">

```
powershell -ExecutionPolicy Bypass -File MCPSoftMaker/install.ps1
```

</div>

على Linux وmacOS وأنظمة Unix الأخرى:

<div dir="ltr">

```
./MCPSoftMaker/install.sh
```

</div>

يبني البرنامج النصي MCPSoftMaker وينسخه مع أمثلته. لا حاجة إلى صلاحيات المسؤول. ثم شغّله من أيقونته:

| النظام | الأيقونة | مجلد البرنامج |
| --- | --- | --- |
| Windows | على سطح المكتب | `%LOCALAPPDATA%\Programs\MCPSoftMaker` |
| Linux وأنظمة Unix الأخرى | في قائمة التطبيقات. وفي الطرفية: `~/.local/bin/mcpsoftmaker` | `~/.local/opt/mcpsoftmaker` |
| macOS | في مجلد التطبيقات داخل مجلدك الشخصي | `~/Applications/MCPSoftMaker.app` |

لتجربته دون تثبيت: `dotnet run --project MCPSoftMaker/src/MCPSoftMaker`

### 2.4 اختيار لغتك

افتح القائمة في أعلى يمين النافذة: الإنجليزية أو الفرنسية أو الألمانية أو الإيطالية أو الإسبانية أو البرتغالية أو الصينية أو اليابانية أو العربية أو الروسية. تتغير الواجهة كلها فورًا، ويُحفظ اختيارك للمرة القادمة.

ما تكتبه والأمثلة والتصاميم تبقى كما هي. تذكر المستندات كلمات الواجهة بالإنجليزية كما في صورها؛ ويعطيها الملحق E من كل [دليل مرجعي](Guide.md) مترجم بلغته.

### 2.5 ربطه بأداة Claude Code

هذا اختياري: يتيح لك إنشاء التصاميم وتعديلها من محادثة (الفصل 10).

<div dir="ltr">

```
powershell -ExecutionPolicy Bypass -File MCPSoftMaker/install.ps1 -ClaudeCode   (Windows)
./MCPSoftMaker/install.sh --claude-code                                         (Linux, macOS)
```

</div>

أعد تشغيل Claude Code، ثم اطلب: «افتح MCPSoftMaker».

### 2.6 التحديث

أغلق MCPSoftMaker وجلسات Claude Code التي تستخدمه، ونفّذ `git pull`، ثم ثبّته من جديد كما في الفصل 2.3.

تبقى مشاريعك محفوظة. وتُحدَّث قاعدة بيانات الإصدار السابق تلقائيًا عند أول تشغيل.

### 2.7 إلغاء التثبيت

1. إذا ربطت Claude Code، فشغّل `claude mcp remove --scope user softmaker`.
2. احذف الأيقونة ومجلد البرنامج (الفصل 2.3). وعلى Linux، الأيقونة هي الملف `~/.local/share/applications/mcpsoftmaker.desktop`.
3. لحذف قائمة مشاريعك وتصاميمها والبرامج المعتمدة أيضًا، احذف مجلد البيانات: `%LOCALAPPDATA%\MCPSoftMaker` على Windows، و`~/.local/share/MCPSoftMaker` على Linux، و`~/Library/Application Support/MCPSoftMaker` على macOS. مجلدات مشاريعك موجودة في مكان آخر وتبقى.

## 3. الخطوات الأولى: تشغيل مثال خلال خمس دقائق

![صفحة EXAMPLES](../images/examples.png)

*الأمثلة، مع ما يجب فعله بكل منها وما يحتويه.*

1. انقر على **EXAMPLES** في اليسار.
2. اختر **Working programs** في القائمة الأولى، ثم **ContactsApi**. يشرح الجانب الأيمن المثال.
3. أبقِ الاسم أو أدخل اسمًا من عندك، واختر المجلد المحلي (**local folder**) وانقر على **IMPORT THIS EXAMPLE**. يحصل المشروع على مجلده الخاص في داخله.
4. تُفتح مساحة عمل المشروع. انقر على **RUN** في الشريط الأسود، ثم على الزر **RUN**.
5. يستغرق البناء الأول وقتًا أطول قليلًا. عندما يصبح الخادم جاهزًا، يظهر **OPEN IN BROWSER**: انقر عليه.
6. انقر على **STOP** عند الانتهاء.

يوجد 51 مثالًا:

- **WORKING PROGRAM** ‏(18): الشيفرة واختباراتها مضمّنة. لا حاجة إلى حساب Claude.
- **DESIGN** ‏(33): الشاشات والروابط والدوال والبيانات مرسومة، ويبدأ المشروع بشاشة أولى فارغة. غيّر التصميم كما تشاء، ثم دع Claude Code يكتب البرنامج (الفصل 6).

![مثالان في المتصفح](../images/example-sites.png)

*مثالان كاملان: PollSite ‏(C#‎، ‏Blazor) وQuizSite ‏(Python، ‏FastAPI).*

أمثلة جيدة للبداية:

| المثال | تتعلم |
| --- | --- |
| Calculator, TaskList, TextEditor | كيف يُنظَّم برنامج سطح مكتب صغير |
| NotesSite, Guestbook | موقع ويب يحفظ البيانات |
| ContactsApi, WeatherStationApi | واجهة API للويب واختباراتها |
| InventoryAdmin | موقع فيه صفحة إدارة. أنشئ حسابك أولًا: انظر دليل المثال |
| PointOfSale | تصميم كامل فيه شرط له مساران |
| DocumentAssistant, ResearchTeam | وكيل ذكاء اصطناعي داخل برنامج |

تصف [قائمة الأمثلة](../../Examples/README.md) جميع الأمثلة (بالإنجليزية).

## 4. إنشاء مشروعك الخاص

![صفحة NEW PROJECT](../images/new-project.png)

*NEW PROJECT: الاسم والمكان والتقنية والخيارات.*

1. انقر على **NEW PROJECT**.
2. أدخل اسمًا (**name**): من 2 إلى 50 حرفًا لاتينيًا أو رقمًا أو "-" أو "_"، يبدأ بحرف.
3. اكتب وصفًا (**description**) في جملة أو جملتين. يقرؤه Claude Code: اذكر من يستخدم البرنامج ولأي غرض.
4. اختر المجلد المحلي (**local folder**). يرفض MCPSoftMaker أي مجلد مشروع يحتوي على شيء، فلا يُستبدل أي من ملفاتك.
5. مستودع GitHub ‏(**GitHub repository**) اختياري. يجب أن يكون موجودًا مسبقًا، ويفضَّل أن يكون فارغًا.
6. اختر اللغة (**language**) ونوع المشروع (**type of project**) وإطار العمل (**framework**).
7. ضع علامة على الخيارات التي تحتاجها وانقر على **CREATE PROJECT**.

المشروع برنامج صغير يعمل بالفعل. يمكنك التحقق من ذلك فورًا: انقر على **RUN**.

### أي نوع وأي إطار عمل؟

| تريد | اختر |
| --- | --- |
| برنامجًا لأنظمة Windows وLinux وMac | GUI application, C#‎, Avalonia |
| برنامجًا لنظام Windows | GUI application, C#‎, WPF or Windows Forms |
| برنامج سريع في ملف واحد صغير | تطبيق رسومي أو خادم ويب أو واجهة API للويب، بلغة Rust |
| برنامجًا بسيطًا بلغة Python | GUI application, Python, Tkinter |
| موقع ويب بقليل من JavaScript | Web server, C#‎ Razor Pages, or Python Django |
| صفحات تتغير دون إعادة تحميل | Web server, Blazor or React |
| خدمة لبرامج أخرى | Web API, ASP.NET Core Minimal API or FastAPI |
| تطبيقًا لأي هاتف، دون متجر تطبيقات | Mobile application, C#‎, Blazor WebAssembly |
| تطبيقًا لأجهزة Android وiPhone | Mobile application, Avalonia, ‎.NET MAUI or Expo |

### الخيارات

| الخيار | ضع علامة عليه عندما |
| --- | --- |
| Automated tests<br>اختبارات آلية | دائمًا إن أمكن: يستخدمها RUN وFINALIZE للتحقق من البرنامج |
| Build on GitHub at each push<br>البناء على GitHub عند كل push | يكون المشروع على GitHub |
| Dockerfile | ستنشر خادم ويب في حاوية |
| REST API server in C#‎<br>خادم REST API بلغة C#‎ | يجب أن يستخدم برنامج آخر أو هاتف نماذجك أو وكلاءك أو دوالك المالية |
| Financial functions and screens<br>دوال وشاشات مالية | تحتاج إلى أسعار أو توقعات أو أخبار مالية |
| Ready-made screens<br>شاشات جاهزة | يناسبك أحد المجالات: العلوم أو الإدارة أو المالية أو الفيديو والصوت أو الألعاب |
| AI agents, Claude Code tools<br>وكلاء ذكاء اصطناعي وأدوات Claude Code | تعرف مسبقًا ما تريده منها. ويمكن إضافة الاثنين لاحقًا |

## 5. رسم البرنامج

يُحفظ كل شيء أثناء العمل: لا يوجد زر للحفظ.

### 5.1 الشاشات والعناصر: DESIGN

1. اختر شاشة في الشجرة **PROJECT**.
2. اسحب عنصرًا، مثل زر أو جدول، من **PALETTE** إلى الشاشة. ويضيفه النقر المزدوج أيضًا. تحدد القائمة فوق اللوحة المجال.
3. حرّكه بالفأرة أو بمفاتيح الأسهم. اسحب المربع في زاويته السفلية اليمنى لتغيير حجمه. ويزيله المفتاح **Delete**.
4. في اليمين، أعطه اسمًا (**name**) واضحًا (`SaveButton` وليس `Button7`) واكتب ما يفعله (**what it does**) في جملة واحدة. هذه الجملة هي ما يتبعه Claude Code.
5. يرسم **ADD READY-MADE SCREENS** شاشات مجال كامل، ثم تعدّلها أنت.

### 5.2 من شاشة إلى أخرى: LINKS

![صفحة LINKS](../images/links.png)

*LINKS: تفتح الشاشة الأولى ثلاث شاشات أخرى.*

1. اسحب نوع شاشة من اللوحة لإضافة شاشة.
2. اسحب النقطة البرتقالية لشاشة إلى شاشة أخرى: يُنشأ رابط.
3. انقر على الرابط لتسميته واختيار الزر الذي يفتحه.

### 5.3 ما يحدث: FUNCTIONS

![صفحة FUNCTIONS](../images/functions.png)

*FUNCTIONS: حدث ثم الخطوات. للشرط مساران، «yes» و«no».*

1. انقر على **NEW FUNCTION** وسمّها، مثلًا `SaveCustomer`.
2. اسحب الخطوات من اللوحة واربطها، من النقطة البرتقالية إلى الخطوة التالية.
3. لكل خطوة، اختر في اليمين الكائن الذي تستخدمه، واكتب التفاصيل.
4. بعد **Condition**، سمّ الرابطين `yes` و`no`.
5. عندما لا تناسبك أي خطوة، استخدم **Instruction** وصفها بكلماتك.

### 5.4 البيانات: DATA

![صفحة DATA](../images/data.png)

*DATA: قاعدة بيانات SQLite وجداولها.*

اسحب نوع تخزين إلى المنطقة، ثم صف جدولًا واحدًا في كل سطر:

<div dir="ltr">

```
Customers: Id integer, Name text, Email text, Active boolean
Orders: Id integer, CustomerId integer, Total real, Day date
```

</div>

الأنواع هي integer (عدد صحيح) وreal (عدد عشري) وtext (نص) وboolean (صح أو خطأ) وdate (تاريخ). يكتب **CREATE THE FILE** قاعدة بيانات SQLite أو ملف JSON أو CSV أو XML. ولا يستبدل أبدًا ملفًا موجودًا.

لا تكتب أبدًا كلمة مرور هنا ولا في طلب: هذه النصوص غير مشفّرة، والتصميم يُرسل إلى GitHub مع المشروع.

### 5.5 نموذج أو وكيل

- يرشدك **MODELS** في خمس خطوات: درّب نموذجًا صغيرًا على نصوصك، أو استخدم نموذج Ollama.
- يضيف **AGENTS** وكيل ذكاء اصطناعي. اختر **Assistant** أو **Researcher** في **Start from**، وغيّر تعليماته وحدوده، ثم أضفه.

تُحتسب تكلفة وكيل Claude عن كل استخدام، بمفتاح في المتغير `ANTHROPIC_API_KEY`. أما وكيل Ollama فيعمل على حاسوبك دون أي تكلفة.

## 6. جعل Claude Code يكتب البرنامج

![صفحة CLAUDE CODE](../images/claude-code.png)

*CLAUDE CODE: طلبك، ثم الإجابة.*

1. افتح **CLAUDE CODE**.
2. انقر على **WHOLE DESIGN** لطلب البرنامج كله، أو اكتب طلبًا أصغر مثل: «اكتب الدالة Checkout واختباراتها».
3. انقر على **GENERATE**. يقرأ Claude Code التصميم ويكتب الملفات ثم يبني ويختبر.
4. اقرأ إجابته: تذكر ما يعمل وما تبقّى.
5. افتح **RUN** وجرّب البرنامج (الفصل 7).

نصائح:

- اطلب دالة واحدة في كل مرة. النتيجة أسهل في التحقق، وتكلفتها أقل.
- اذكر ما تتوقعه: «يجب رفض الاسم الفارغ مع رسالة».
- ينهي **STOP** العمل. وتبقى الملفات المكتوبة بالفعل.
- اقرأ الشيفرة قبل نشرها.

يمكن لـ Claude Code تغيير ملفات المشروع وتشغيل أوامر البناء والاختبار والحزم الخاصة به. ويُرفض أي أمر آخر. ويستخدم حسابك في Claude وحدوده.

## 7. التشغيل والاختبار والاعتماد النهائي

![صفحة RUN](../images/run.png)

*RUN: نجحت اختبارات واجهة API للويب.*

يمكنك فتح **RUN** في أي وقت، منذ الدقيقة الأولى للمشروع.

| الزر | ما يفعله |
| --- | --- |
| RUN | يبني البرنامج ويبدؤه. في المرة الأولى يثبّت أيضًا حزم مشروع Python أو Node.js داخل مجلده |
| TEST | يشغّل الاختبارات الآلية |
| STOP | ينهي البرنامج. وإغلاق نافذته يفعل الشيء نفسه |
| OPEN IN BROWSER | يظهر عندما يكون برنامج الويب جاهزًا |
| ASK CLAUDE TO FIX | يظهر بعد الفشل. يُعدّ طلبًا يتضمن نهاية المخرجات: اقرأه ثم انقر على GENERATE |

إذا كان للمشروع خادم REST API، فإن القائمة على يسار **RUN** تحدد ما يُشغَّل.

أثناء عمل البرنامج تبقى مساحة عمله مفتوحة: أوقفه قبل فتح صفحة أخرى.

### الاعتماد النهائي

عندما يكون البرنامج جاهزًا:

1. أدخل إصدارًا (**version**) مثل `1.0`، وما الجديد فيه.
2. انقر على **FINALIZE**. تُشغَّل الاختبارات أولًا: إذا فشل أحدها، فلن يُعتمد شيء.
3. يظهر البرنامج في **APPLICATIONS** (الفصل 9).

لا يمكن اعتماد تطبيق الهاتف لأنه يعمل على هاتف. أما PWA ونسخة الحاسوب من تطبيق Avalonia للجوال فيمكن اعتمادهما.

## 8. إدارة مشاريعك

![صفحة PROJECTS](../images/projects.png)

*PROJECTS: كل مشاريع قاعدة البيانات مع حالتها.*

انقر على **PROJECTS** ثم اختر مشروعًا. يعثر مربع البحث على اسم أو مجموعة أو إطار عمل أو حالة.

| الزر | ما يفعله | ما لا يفعله |
| --- | --- | --- |
| OPEN | يفتح مساحة العمل. والنقر المزدوج يفعل ذلك أيضًا |  |
| DUPLICATE | ينسخ التصميم والملفات إلى مجلد جديد بجانب الأصل | ليس للنسخة مستودع GitHub |
| RENAME | يغيّر الاسم في MCPSoftMaker | يبقى المجلد والأسماء في الشيفرة كما هي |
| EXPORT | يكتب ملف `.softmaker` واحدًا يضم التصميم والشيفرة المصدرية | تُستبعد الأسرار والملفات التي يتجاهلها Git |
| EXPORT DESIGN ONLY | يكتب ملفًا صغيرًا دون الشيفرة المصدرية |  |
| REMOVE | يحذف المشروع من قاعدة البيانات مع برنامجه المعتمد | لا تُمس ملفات المشروع ولا GitHub |

| الحالة | المعنى |
| --- | --- |
| IN PROGRESS | تعمل عليه حاليًا |
| LOCKED | لا يمكن تغيير تصميمه. يوجد UNLOCK في مساحة عمله |
| FINALIZED 1.0 | هذا الإصدار موجود في APPLICATIONS |
| FOLDER MISSING | نُقل مجلده أو حُذف. ما زال بإمكانك تصدير تصميمه أو إزالته |

### إعطاء مشروع لشخص آخر

1. اختر المشروع وانقر على **EXPORT**. يسرد الشريط السفلي الملفات المستبعدة لأنها قد تحتوي على أسرار.
2. أرسل ملف `.softmaker`.
3. ينقر الشخص الآخر على **PROJECTS** ثم **IMPORT A PROJECT**، ويختار الملف ثم اسمًا.

يحتوي المشروع على شيفرة تعمل على حاسوبك. لا تستورد ولا تشغّل إلا مشاريع أشخاص تثق بهم، واقرأ **CLAUDE TOOLS** عندما يخبرك الشريط السفلي بأن المشروع يحتوي على خطافات أو خوادم MCP.

### إنشاء نسخة احتياطية

استخدم **EXPORT** قبل أي تغيير كبير أو قبل إزالة مشروع. لحفظ كل شيء، انسخ أيضًا مجلد البيانات (الفصل 2.7) أثناء إغلاق MCPSoftMaker.

## 9. استخدام تطبيقاتك

![صفحة APPLICATIONS](../images/applications.png)

*APPLICATIONS: واجهة API للويب قيد التشغيل.*

انقر على **APPLICATIONS**. تعرض القائمة كل برنامج معتمد وإصداره وملاحظاته وآخر مرة شُغّل فيها.

| الزر | ما يفعله |
| --- | --- |
| LAUNCH | يبدأ البرنامج. يُفتح البرنامج ذو النافذة بشكل مستقل ويبقى مفتوحًا عند إغلاق MCPSoftMaker |
| STOP | يغلقه |
| OPEN IN BROWSER | يفتح صفحة برنامج ويب |
| OPEN WORKSPACE | ينتقل إلى تصميمه |
| NEW VERSION | يفتح RUN حيث يستبدل FINALIZE هذا الإصدار |
| REMOVE | يزيله من القائمة. ويبقى المشروع محفوظًا |

- يتوقف برنامج الويب عند إغلاق MCPSoftMaker.
- يمكن لبرنامجي ويب بلغة C#‎ أو Rust أن يعملا معًا: يحصل الثاني تلقائيًا على منفذ آخر.
- تبقى الملفات التي كتبها برنامج C#‎ أو Rust في مجلده الخاص عند اعتماد إصدار جديد. ويحذفها **REMOVE**.
- يبدأ برنامج Python أو Node.js أو Java من مجلد مشروعه: لا تنقل هذا المجلد.

## 10. العمل من محادثة مع Claude

عندما يكون MCPSoftMaker مرتبطًا بأداة Claude Code (الفصل 2.5)، اطلب بكلماتك. تعرض النافذة المفتوحة كل تغيير خلال ثانيتين.

| تقول | ما يحدث |
| --- | --- |
| «افتح MCPSoftMaker» | تُفتح النافذة |
| «ما أمثلة MCPSoftMaker المتعلقة بالمالية؟» | يقرأ Claude القائمة |
| «استورد المثال BankApi إلى C:\Projects باسم MyBank» | يُنشأ المشروع |
| «أنشئ مشروع WPF باسم Shop مع مساحة عمل للمبيعات» | يُنشأ المشروع وشاشاته |
| «أضف قاعدة بيانات SQLite فيها العملاء والطلبات» | تظهر البيانات في DATA |
| «انسخ Shop باسم ShopTest»، «صدّر Shop إلى D:\Backup\shop.softmaker» | يُنسخ المشروع أو يُصدَّر |
| «/softmaker work»، في مستودع GBNEWS | ينفّذ Claude الطلبات التي تركتها بواسطة LEAVE FOR CLAUDE CODE |

## 11. إرسال مشروعك إلى GitHub

1. أنشئ مستودعًا فارغًا على GitHub.
2. أدخل عنوانه في **NEW PROJECT**.
3. انقر على **SYNCHRONIZE**: تُسجَّل تغييراتك، وتُستلم تغييرات GitHub، ثم تُرسل تغييراتك. دون مستودع، يُسجَّل إصدار محلي فقط.

إذا تغيّرت الأسطر نفسها في الجانبين، تُلغى المزامنة ولا يضيع شيء. حل التعارض في محررك ثم زامن من جديد.

## 12. حل مشكلة

| الرسالة أو الحالة | الحل |
| --- | --- |
| The program could not be built, during the installation<br>تعذّر بناء البرنامج أثناء التثبيت | تحقق من `dotnet --version`: يجب أن يبدأ بالرقم 11 |
| Close MCPSoftMaker... before installing<br>أغلق MCPSoftMaker... قبل التثبيت | أغلق النافذة وجلسات Claude Code التي تستخدمه |
| Claude Code was not found<br>لم يُعثر على Claude Code | ثبّت Claude Code أو إضافته في Visual Studio Code، ثم سجّل الدخول |
| Python, npm, Maven or Rust was not found<br>لم يُعثر على Python أو npm أو Maven أو Rust | ثبّت أداة اللغة (الفصل 2.1)، ثم أعد تشغيل MCPSoftMaker |
| No example was found<br>لم يُعثر على أي مثال | أعد التثبيت: تُنسخ الأمثلة بجانب البرنامج |
| The project folder is not empty<br>مجلد المشروع ليس فارغًا | اختر اسمًا آخر أو مجلدًا آخر |
| A project is already named...<br>يوجد مشروع بالاسم نفسه بالفعل... | اختر اسمًا آخر، أو أعد تسمية المشروع الأول في PROJECTS |
| The workspace is locked<br>مساحة العمل مقفلة | انقر على UNLOCK في رأسها |
| RUN: a port or an address is already in use<br>RUN: منفذ أو عنوان مستخدم بالفعل | يستخدمه برنامج آخر. أوقفه في APPLICATIONS أو في نافذته الخاصة |
| RUN: the build fails<br>RUN: يفشل البناء | انقر على ASK CLAUDE TO FIX، أو افتح المحرر |
| A test fails, the application was not finalized<br>فشل اختبار ولم يُعتمد التطبيق | صحّح البرنامج ثم اعتمده من جديد |
| The previous version is still running<br>الإصدار السابق ما زال يعمل | أغلق البرنامج ثم اعتمده من جديد |
| The package is damaged, or was not exported by MCPSoftMaker<br>الحزمة تالفة، أو لم يصدّرها MCPSoftMaker | صدّر المشروع من جديد: ربما انقطع الملف أثناء نقله |
| This package was made by a newer version<br>أُنشئت هذه الحزمة بإصدار أحدث | حدّث MCPSoftMaker (الفصل 2.6) |
| Git asks for a name and an e-mail<br>يطلب Git اسمًا وبريدًا إلكترونيًا | انظر الفصل 2.1 |
| An Ollama model does not answer<br>نموذج Ollama لا يستجيب | شغّل Ollama ونزّل النموذج، مثلًا `ollama pull llama3.2` |
| A Claude agent does not start<br>وكيل Claude لا يبدأ | عيّن `ANTHROPIC_API_KEY`، ثم شغّل البرنامج من جديد |
| The build runs out of memory<br>نفدت الذاكرة أثناء البناء | أغلق البرامج الأخرى |

## 13. عادات جيدة

- جرّب البرنامج في **RUN** بعد كل طلب إلى Claude Code.
- استخدم **DUPLICATE** لنسخ المشروع قبل تجربة تغيير كبير.
- احفظ الأسرار في متغيرات البيئة، وليس أبدًا في تصميم أو طلب أو في الشيفرة.
- أضف تسجيل دخول وHTTPS قبل نشر برنامج ويب لأشخاص آخرين.
- التوقع ليس نصيحة مالية، وقد يخطئ الذكاء الاصطناعي: تحقق من النتائج المهمة.

</div>
