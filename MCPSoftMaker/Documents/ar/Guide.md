<div dir="rtl">

# MCPSoftMaker: الدليل المرجعي

[English](../Guide.md) | [Français](../fr/Guide.md) | [Deutsch](../de/Guide.md) | [Italiano](../it/Guide.md) | [Español](../es/Guide.md) | [Português](../pt/Guide.md) | [中文](../zh/Guide.md) | [日本語](../ja/Guide.md) | **العربية** | [Русский](../ru/Guide.md) | [हिन्दी](../hi/Guide.md)

> الواجهة الإنجليزية والمستندات الإنجليزية هي المرجع: كتب Claude الترجمات ولم يراجعها متحدثون أصليون.

وصف MCPSoftMaker: كل صفحة وخيار، وكيف يعمل من الداخل، وملفاته وتنسيقاته وحدوده. لتثبيته وتعلّم استخدامه خطوة بخطوة، اقرأ [دليل المستخدم](UserGuide.md).

![مساحة عمل](design.png)

*مساحة عمل: المشاريع والصفحات في اليسار، ثم الشجرة ولوحة العناصر ومنطقة الرسم والخصائص.*

## 1. نظرة عامة

MCPSoftMaker برنامجان في واحد:

- **تطبيق سطح مكتب** ترسم فيه البرنامج بشاشة مرئية؛
- **خادم MCP** لأداة Claude Code، يبدأ بالخيار `--mcp`، ويقرأ Claude بواسطته التصاميم نفسها ويغيّرها.

يعمل كلاهما على قاعدة بيانات SQLite نفسها. تبحث النافذة عن التغييرات وتعرض ما فعله Claude خلال ثانيتين.

### من الرسم إلى البرنامج

1. **الإنشاء** أو **الاستيراد**: يكتب MCPSoftMaker مشروعًا حقيقيًا على القرص، مع برنامج صغير يعمل ومستودع Git.
2. **الرسم**: تُحفظ الشاشات والروابط والدوال والبيانات في قاعدة البيانات.
3. **الوصف**: يُكتب التصميم أيضًا كنص في `.softmaker/DESIGN.md` داخل المشروع.
4. **التوليد**: يقرأ Claude Code هذا الملف ويكتب الشيفرة المصدرية.
5. **التشغيل والاختبار**: يبدأ البرنامج من صفحة RUN في أي وقت.
6. **الاعتماد النهائي**: يُختبر البرنامج ويُبنى ويضاف إلى APPLICATIONS.
7. **التصدير**: يصبح المشروع ملفًا واحدًا، للحفظ أو للمشاركة.

لا يعتمد المشروع أبدًا على MCPSoftMaker: إنه مشروع عادي له ملف README وأوامره الخاصة.

### الصفحات

| المكان | الصفحة | الغرض |
| --- | --- | --- |
| اليسار | NEW PROJECT | تنشئ مشروعًا |
| اليسار | PROJECTS | تفتح المشاريع وتنسخها وتعيد تسميتها وتصدّرها وتستوردها وتزيلها |
| اليسار | EXAMPLES | تستورد مشروعًا جاهزًا |
| اليسار | APPLICATIONS | تبدأ البرامج المعتمدة وتديرها |
| مساحة العمل | DESIGN | تضع العناصر على شاشة |
| مساحة العمل | LINKS | تربط الشاشات أو الصفحات أو الموارد |
| مساحة العمل | FUNCTIONS | تصف ما يحدث، خطوة بخطوة |
| مساحة العمل | DATA | تصف قواعد البيانات والملفات |
| مساحة العمل | MODELS | تنشئ نموذج لغة صغيرًا أو تستخدم نموذجًا كبيرًا |
| مساحة العمل | AGENTS | تضيف وكلاء ذكاء اصطناعي إلى البرنامج |
| مساحة العمل | CLAUDE TOOLS | تعطي Claude Code أدوات لهذا المشروع |
| مساحة العمل | CLAUDE CODE | تطلب كتابة البرنامج |
| مساحة العمل | RUN | تبدأ البرنامج وتختبره وتعتمده |

تحتفظ الصفحة التي تعمل بمكانها: يطلب منك MCPSoftMaker إيقاف العمل أو الانتظار قبل فتح صفحة أخرى.

## 2. مساحة العمل

| المنطقة | الغرض |
| --- | --- |
| القائمة في اليسار | المشاريع، مصفّاة حسب المجموعة |
| الشريط الأسود | علامات التبويب، ثم OPEN EDITOR وFOLDER وSYNCHRONIZE |
| الرأس | الرقم والمجموعة والاسم وإطار العمل والمجلد وPLUG LIST (عناصر الشاشة) وLOCK |
| قائمة اللغات | لغة الواجهة، في أعلى اليمين |
| PROJECT | شجرة المشروع كله. تفتح النقرة الكائن في علامة التبويب المناسبة |
| PALETTE | ما يمكنك سحبه إلى منطقة الرسم. تحدد القائمة في الأعلى المجال |
| PROPERTIES | إعدادات الكائن المختار. تُحفظ القيمة عند مغادرة الحقل أو الضغط على Enter |
| الشريط السفلي | نتيجة آخر إجراء، أو سبب الرفض |

اختر اسم المشروع في أعلى الشجرة لتغيير مجموعته ووصفه، أو إظهار الشبكة، أو طلب التأكيد قبل كل حذف، أو المزامنة بعد كل توليد.

يرفض **LOCK** أي تغيير في التصميم، حتى من Claude.

### لغة الواجهة

تبدأ الواجهة بالإنجليزية. تغيّرها القائمة في أعلى اليمين فورًا إلى الفرنسية أو الألمانية أو الإيطالية أو الإسبانية أو البرتغالية أو الصينية أو اليابانية أو العربية أو الروسية أو الهندية. ويُحفظ الاختيار للمرة القادمة.

تأخذ الترجمة مكان نصها الإنجليزي، وتُكتب أصغر قليلًا عندما تكون أطول: تحتفظ كل صفحة بالتخطيط نفسه في كل اللغات.

لا يُترجم ما تكتبه ولا محتوى الأمثلة ولا التصاميم في قاعدة البيانات ولا إجابات خادم MCP ولا مخرجات البرامج.

## 3. NEW PROJECT

![NEW PROJECT](../images/new-project.png)

*NEW PROJECT.*

| الحقل | القاعدة |
| --- | --- |
| Name<br>الاسم | من 2 إلى 50 حرفًا لاتينيًا أو رقمًا أو "-" أو "_"، يبدأ بحرف. بعض الأسماء، مثل System، محجوزة. ويصبح اسم المجلد والشيفرة |
| Description<br>الوصف | نص حر يقرؤه Claude Code |
| Workspace group<br>مجموعة مساحات العمل | ترتّب القائمة في اليسار |
| Author, Project license<br>المؤلف وترخيص المشروع | MIT أو Proprietary (مملوك) أو None (بلا ترخيص). يكتب الأولان ملف LICENSE |
| Local folder<br>المجلد المحلي | يحصل المشروع على مجلده الخاص في داخله. ويُرفض المجلد الذي يحتوي على شيء |
| GitHub repository<br>مستودع GitHub | اختياري. يجب أن يكون موجودًا. إذا كان يحتوي على برنامج، فستبقى ملفاته |
| Screen system<br>نظام الشاشات | نوافذ مستقلة أو MDI أو مساحات عمل لتطبيق سطح المكتب؛ وشاشات فوق بعضها أو علامات تبويب في الأسفل للهاتف |
| Main data storage<br>تخزين البيانات الرئيسي | SQLite أو PostgreSQL أو SQL Server أو MySQL أو JSON أو CSV أو XML |
| Optional components<br>المكوّنات الاختيارية | مكتبات يضيفها Claude Code عند كتابة البرنامج. يخفي «Free only» المكتبات المدفوعة |
| Security<br>الأمان | مكتبة الأمان المصنوعة ذاتيًا، وللغة C#‎ تعمية السلاسل والحماية من العبث |
| Editor<br>المحرر | Visual Studio Code أو Cursor أو Visual Studio أو Rider، الموجود على الحاسوب. تُثبَّت إضافات اللغة في الأولين |

### ما يُكتب

| الملف | المحتوى |
| --- | --- |
| `src/<Name>` | الشيفرة المصدرية (`app` في Python، و`src` في TypeScript وJava وRust) |
| `tests` | الاختبارات الآلية، إذا اختيرت |
| `README.md` | أوامر بدء البرنامج واختباره |
| `.gitignore`, `.gitattributes`, `.editorconfig` | إعدادات Git والمحررات |
| `.github/workflows` | البناء على GitHub، إذا اختير |
| `Dockerfile` | لخادم، إذا اختير |
| `.softmaker/DESIGN.md` | التصميم كنص |

يُسجَّل الإصدار الأول في Git فورًا.

### أجزاء C#‎ المضافة إلى المشروع

| المشروع | المحتوى |
| --- | --- |
| `<Name>.Models` | النماذج المدرَّبة وعملاء Ollama، دون أي حزمة |
| `<Name>.Finance` | الأسعار والمؤشرات والتوقعات والأخبار والسلاسل الاقتصادية وتوزيعات الأرباح وتجزئة الأسهم |
| `<Name>.Agents`, `<Name>.AgentApp` | وكلاء الذكاء الاصطناعي، وبرنامج لتشغيلهم في طرفية |
| `<Name>.Api` | خادم REST للثلاثة الأخرى |
| `<Name>.Security` | مكتبة الأمان المصنوعة ذاتيًا: الشِّفرات وTCP وML-KEM ما بعد الكمّي، دون أي حزمة |

يستخدمها برنامج C#‎ مباشرة. أما برنامج Python أو TypeScript أو Java أو Rust فيستخدمها عبر خادم REST. ومكتبة الأمان مكتوبة أيضًا للغة Rust، كوحدة `security` داخل المشروع.

## 4. DESIGN

![شاشة جوال](../images/mobile.png)

*DESIGN: تطبيق جوال مع عناصر الهاتف.*

**العنصر** (plug) هو عنصر تحكم في شاشة، أو طلب في واجهة API للويب.

في اللوحة، يحمل كل مكوّن وخطوة ونوع أيقونة صغيرة تذكّر بوظيفته؛ وتُحذف الأيقونة حيثما تزاحم التسمية.

| الإجراء | الكيفية |
| --- | --- |
| الإضافة | اسحبه من اللوحة، أو انقر عليه نقرًا مزدوجًا، أو اضغط Enter عليه |
| التحريك | الفأرة أو مفاتيح الأسهم. تتبع المواضع شبكة |
| تغيير حجمه | اسحب المربع في أسفل اليمين |
| الحذف | المفتاح Delete، أو DELETE |
| ربط عنصرين | اسحب النقطة البرتقالية للأول إلى الثاني. تُنشأ دالة تضم الاثنين |
| إضافة مجال كامل | ADD READY-MADE SCREENS: الشاشات وروابطها ودوالها |

| نوع المشروع | أنواع الشاشات |
| --- | --- |
| GUI application | Window, MDI container, MDI child, Workspace, Dialog |
| Web server | Page, Layout, Partial |
| واجهة API للويب | Resource |
| Mobile application | Screen, Tab, Modal |

يصبح اسم (**name**) العنصر اسمًا في الشيفرة: حروف لاتينية وأرقام و"_"، يبدأ بحرف، مرة واحدة في كل شاشة. **Text** هو ما يراه المستخدم: للجدول، الأعمدة مفصولة بالرمز "|"، وللطلب، مساره. **What it does** هو التعليمة الموجهة إلى Claude Code.

توجد أسماء عناصر كل مجال في الملحق B.

## 5. LINKS

![LINKS](../images/links.png)

*LINKS: خريطة الشاشات.*

كل مربع شاشة، مع عدد عناصرها. يعني الرابط «يفتح». وله تسمية، وفي **Opened by** العنصر الذي يفعل ذلك. الخريطة التي فيها عمود لكل عدد من النقرات سهلة القراءة.

## 6. FUNCTIONS

![FUNCTIONS](../images/functions.png)

*FUNCTIONS: خطوات Checkout.*

تبدأ الدالة بـ **Event** وتستمر على طول روابطها. لكل خطوة نوع (**kind**) وكائن (**object**) من المشروع وتفاصيل (**detail**). يحتوي المجال **Objects of the project** في اللوحة على شاشاتك وعناصرك وبياناتك ونماذجك ووكلائك.

لـ **Condition** رابطان باسم «yes» و«no». وتكرر الحلقة (**Loop**) الخطوات التالية. ويقبل **Instruction** أي جملة. ويُعدّ **WRITE WITH CLAUDE** الطلب الخاص بالدالة المعروضة. كل الخطوات موجودة في الملحق C.

## 7. DATA

![DATA](../images/data.png)

*DATA.*

| النوع | المكان | CREATE THE FILE |
| --- | --- | --- |
| SQLite | ملف في المشروع | ينشئ قاعدة البيانات وجداولها |
| JSON, CSV, XML | ملف في المشروع | ينشئ ملفًا فارغًا فيه الحقول |
| PostgreSQL, SQL Server, MySQL | خادم | لا: يكتب Claude Code الاتصال |

الجدول سطر واحد: `Name: Field type, Field type`. الأنواع هي integer وreal وtext وboolean وdate.

## 8. MODELS

![MODELS](../images/models.png)

*MODELS: الخطوات الخمس للمعالج.*

| السيناريو | النتيجة | يحتاج إلى |
| --- | --- | --- |
| Text generation<br>توليد النصوص | نموذج صغير يكتب بأسلوب نصوصك | ملفات نصية |
| Text classification<br>تصنيف النصوص | نموذج يصنّف النصوص إلى فئات | ملف CSV فيه نص وتسمية |
| Ollama model<br>نموذج Ollama | عميل لنموذج كبير يمكنه أيضًا قراءة الصور | Ollama حيث يعمل البرنامج |

| حجم المولّد | القيم | الوقت |
| --- | --- | --- |
| Small (صغير) | حوالي 100,000 | سريع التجربة |
| Medium (متوسط) | حوالي 360,000 | 10 دقائق أو أكثر |
| Large (كبير) | حوالي 1.3 مليون | ساعة أو أكثر |

يجري التدريب على حاسوبك. ويعرض الخطأ على نصوص وُضعت جانبًا، ويحتفظ STOP بأفضل نتيجة. ويصبح النموذج صنف C#‎ دون أي حزمة.

النموذج الصغير يقلّد: لا يعرف حقائق ولا يجيب عن الأسئلة. لا ينشئ MCPSoftMaker نماذج متعددة الوسائط: يستخدم نماذج Ollama.

## 9. AGENTS

![AGENTS](../images/agents.png)

*AGENTS: وكيل تكراري وحدوده.*

يتلقى الوكيل مهمة ويختار أدواته ويعمل على عدة جولات. والوكيل **التكراري** يسند أيضًا أجزاء من عمله إلى وكلاء آخرين. يكتب MCPSoftMaker شيفرته بلغة C#‎، وشاشته إن أردت.

| المعامل | الغرض | القيم |
| --- | --- | --- |
| Model runs with, Model, Effort<br>خدمة النموذج والنموذج ومستوى الجهد | Claude مع احتساب التكلفة عن كل استخدام، أو Ollama على حاسوبك |  |
| Instructions<br>التعليمات | ما يفعله وكيف | نص |
| Read, Write files<br>قراءة الملفات وكتابتها | الوصول إلى مجلد عمل واحد. ويوافق شخص على كل ملف يُكتب |  |
| Its own tools<br>أدواته الخاصة | واحدة في كل سطر: `name(parameter:type): description`. يطلب الرمز "!" قبل النقطتين موافقة. ويكتب Claude Code شيفرتها | string, int, number, bool |
| Levels<br>المستويات | عمق التكرار | من 1 إلى 5 |
| Agents in all<br>مجموع الوكلاء | للوكيل التكراري | من 2 إلى 100 |
| Turns<br>الجولات | لكل وكيل | من 1 إلى 200 |
| Tokens for the whole task<br>الرموز (tokens) للمهمة كلها | يحدّ التكلفة | من 1,000 إلى 100,000,000 |
| Tokens for one answer<br>الرموز (tokens) لإجابة واحدة |  | من 256 إلى 32,000 |
| Minutes<br>الدقائق |  | من 1 إلى 240 |
| Questions at the same time<br>الأسئلة في الوقت نفسه |  | من 1 إلى 16 |

يتوقف الوكيل عند أول حدّ يبلغه. ويعمل في طرفية أو من C#‎ أو عبر خادم REST، حيث تُرفض الأدوات التي تحتاج إلى موافقة لأنه لا يوجد من يجيب.

يحتاج وكيل Claude إلى `ANTHROPIC_API_KEY`. ولا يُستخدم اشتراك Claude Code.

## 10. CLAUDE TOOLS

![CLAUDE TOOLS](../images/claude-tools.png)

*CLAUDE TOOLS.*

تساعد هذه الأدوات Claude Code أثناء كتابة البرنامج. أما وكلاء الفصل السابق فيعملون داخل البرنامج.

| الأداة | الغرض | الملف |
| --- | --- | --- |
| مهارة (Skill) | طريقة يتبعها Claude عندما تكون مفيدة، أو بواسطة ‎/name | `.claude/skills` |
| وكيل فرعي (Sub-agent) | مساعد منفصل له تعليماته وأدواته الخاصة | `.claude/agents` |
| خطاف (Hook) | أمر يعمل تلقائيًا في لحظة مختارة | `.claude/settings.json` |
| خادم MCP | أدوات جديدة لـ Claude: خادم جديد بلغة C#‎ أو برنامج أو خادم بعيد | `.mcp.json` |

يعمل الخطاف دون أن يسأل: لا تضف إلا الأوامر التي تفهمها. اكتب السر بالشكل `${NAME}` ليُقرأ من متغير بيئة.

## 11. CLAUDE CODE

![CLAUDE CODE](../images/claude-code.png)

*CLAUDE CODE.*

| الزر | ما يفعله |
| --- | --- |
| GENERATE | يشغّل Claude Code في مجلد المشروع، مع التصميم وطلبك |
| STOP | ينهيه. وتبقى الملفات المكتوبة بالفعل |
| WHOLE DESIGN | يُعدّ طلبًا للبرنامج كله |
| LEAVE FOR CLAUDE CODE | يحفظ الطلب لجلسة تأخذه بواسطة `/softmaker work` |
| الطلبات السابقة | السجل مع كل نتيجة |

تستمر المحادثة من طلب إلى التالي. يمكن لـ Claude Code تعديل الملفات وتشغيل هذه الأوامر فقط:

| اللغة | الأوامر |
| --- | --- |
| C#‎ | `dotnet build`, `test`, `restore`, `add` |
| Python | `python -m pytest` و`pip install` و`py_compile`؛ ومع Django، ‏`makemigrations` و`migrate` و`check` |
| TypeScript, JavaScript | `npm install`, `npm run build`, `npm test` |
| Java | `mvn test`, `compile`, `package` |
| Rust | `cargo build`, `check`, `test`, `clippy`, `fmt`, `add` |

يعثر MCPSoftMaker على Claude Code في PATH أو في مجلده المعتاد أو في إضافة Visual Studio Code أو Cursor. عيّن `MCPSOFTMAKER_CLAUDE` لاستخدام نسخة أخرى.

## 12. RUN

![RUN](../images/run.png)

*RUN: مخرجات الاختبارات وFINALIZE.*

### ما يحدث عند النقر على RUN

1. Python: تُنشأ البيئة `.venv` في المشروع ويُثبَّت `requirements.txt`. Node.js: يُشغَّل `npm install`. ولا يُعاد الاثنان إلا إذا تغيّرت قائمة الحزم.
2. Django: يُطبَّق `migrate`.
3. يبدأ الأمر المذكور في README. تظهر مخرجاته سطرًا بعد سطر، ويُحتفظ بآخر 200,000 حرف.
4. عندما يكتب برنامج الويب عنوانه، يظهر **OPEN IN BROWSER**. ولا يُقبل إلا عنوان من هذا الحاسوب.
5. ينهي **STOP** البرنامج وكل ما بدأه.

توجد الأوامر في الملحق A. ويمكن بدء `<Name>.Api` بالطريقة نفسها عندما يكون للمشروع خادم REST.

### ما يفعله FINALIZE

1. يشغّل الاختبارات. وأي فشل يوقف كل شيء.
2. يُبنى برنامج C#‎ أو Rust بوضع Release في مجلد `apps` ضمن البيانات (الفصل 19)، منفصلًا عن المشروع: يمكنك مواصلة تغيير الشيفرة أثناء استخدام الإصدار الجاهز. وتُنسخ الملفات التي كتبها الإصدار السابق في مجلده إلى المجلد الجديد.
3. يحتفظ برنامج Python أو Node.js أو Java أو ‎.NET MAUI بأوامره ويبدأ من مشروعه.
4. يُسجَّل الإصدار والملاحظات والتاريخ.

إذا فشل البناء، يبقى الإصدار السابق كما كان. ولا يمكن اعتماد ‎.NET MAUI للهواتف ولا Expo ولا Android views.

## 13. PROJECTS

![PROJECTS](../images/projects.png)

*PROJECTS.*

### النسخ وإعادة التسمية

للنسخة مجلدها الخاص وسجل Git خاص بها، وليس لها عنوان GitHub. لا تتغير الأسماء في شيفرتها المصدرية: يتذكرها MCPSoftMaker وتظل أوامره تستخدمها. وتعمل إعادة التسمية بالطريقة نفسها، ولا تنقل المجلد.

### التصدير

ملف `.softmaker` هو أرشيف ZIP:

| المحتوى | الغرض |
| --- | --- |
| `project.json` | التصميم: الشاشات والعناصر والروابط والدوال والبيانات والنماذج والوكلاء. تشير الكائنات إلى بعضها بالاسم |
| `files/` | الملفات المصدرية، إلا إذا صدّرت التصميم فقط |

تُستبعد هذه الملفات:

- ما يتجاهله Git: نواتج البناء والحزم وقواعد البيانات المحلية؛
- ملفات `.env` ما عدا `.env.example`؛ و`secrets.json`؛ والمفاتيح والشهادات (`.pfx` و`.p12` و`.key` و`.pem` و`.jks` و`.keystore`). ويسردها MCPSoftMaker؛
- الروابط الرمزية التي قد تجلب ملفًا من مكان آخر.

لا يمكن التعرف على سر مكتوب داخل ملف مصدري: تحقق من شيفرتك قبل مشاركتها.

### الاستيراد

قد تأتي الحزمة من أي شخص، لذلك يُفحص كل شيء قبل كتابة أي شيء:

- التنسيق وإطار العمل وكل نوع من الشاشات والعناصر والخطوات والبيانات؛
- الروابط بين الكائنات؛
- مسار كل ملف، الذي يجب أن يبقى داخل المشروع وخارج `.git`؛
- عدد الملفات (50,000) والحجم الإجمالي (2 GB)، ويُقاسان أثناء القراءة.

يجب أن يكون المجلد جديدًا أو فارغًا. لا يترك الاستيراد الفاشل شيئًا، لا في قاعدة البيانات ولا على القرص. يحصل التصميم المصدَّر وحده على شيفرة بداية جديدة. والنموذج المدرَّب ليس جزءًا من تصميم مصدَّر وحده: أنشئه من جديد.

لا يشغّل MCPSoftMaker برنامجًا مستوردًا من تلقاء نفسه. وينبّهك عندما يحتوي المشروع على خطافات أو خوادم MCP قد يبدؤها Claude Code.

### الإزالة

يحذف REMOVE المشروع من قاعدة البيانات مع طلباته وبرنامجه المعتمد. ولا يُمس مجلد المشروع ولا GitHub.

## 14. EXAMPLES

![EXAMPLES](../images/examples.png)

*EXAMPLES.*

يغطي 53 مثالًا كل أطر العمل وهذه المجالات: البداية والذكاء الاصطناعي والأعمال والمالية والألعاب والوسائط وتطبيقات الجوال والعلوم والتعليم والأمان وواجهات API للويب ومواقع الويب. 18 منها برامج كاملة مع اختباراتها، و35 تصاميم. القائمة الكاملة موجودة في `MCPSoftMaker/Examples/README.md`.

المثال مجلد له محتوى المشروع المصدَّر نفسه. لإضافة مثالك:

1. استخدم **EXPORT DESIGN ONLY**، أو **EXPORT** لتضمين الشيفرة.
2. استخرج الأرشيف في مجلد جديد داخل `MCPSoftMaker/Examples`.
3. أضف `category` و`description` و`guide` في `project.json`.
4. ثبّت MCPSoftMaker من جديد.

## 15. APPLICATIONS

![APPLICATIONS](../images/applications.png)

*APPLICATIONS.*

| نوع البرنامج | كيف يعمل |
| --- | --- |
| بنافذة | في نافذته الخاصة. ويبقى مفتوحًا عند إغلاق MCPSoftMaker |
| موقع ويب أو واجهة API للويب | داخل MCPSoftMaker الذي يعرض مخرجاته ويوقفه عند إغلاقه |

يحصل برنامج الويب بلغة C#‎ على منفذ حر عندما يكون منفذه المعتاد مشغولًا. ويُحصى كل تشغيل. يفتح **NEW VERSION** صفحة RUN حيث يستبدل FINALIZE الإصدار. ويحذف **REMOVE** البرنامج المبني والبيانات التي كتبها في مجلده الخاص، ويبقى المشروع.

## 16. خادم REST API

برنامج C#‎ صغير بجانب برنامجك، لأي لغة وللهواتف.

| الطلب | الاستجابة |
| --- | --- |
| `GET /api/status` | الخادم يعمل |
| `GET /api/models` | قائمة النماذج |
| `POST /api/models/{name}/classify` أو `/generate` أو `/chat` | إجابة نموذج |
| `POST /api/agents/{name}/run` | نتيجة وكيل |
| `GET /api/market/{symbol}/history`, `/forecast`, `/news`, `/actions` | الأسعار والتوقع والأخبار وتوزيعات الأرباح وتجزئة الأسهم |
| `GET /api/macro/{code}` | سلسلة اقتصادية |

يستمع على `http://127.0.0.1:5080`، لهذا الحاسوب فقط. مع المتغير `API_KEY`، يجب أن يرسله كل طلب في الترويسة `X-Api-Key`. أضف تسجيل دخول حقيقيًا وHTTPS قبل نشره.

## 17. خادم MCP

| التثبيت | الأمر |
| --- | --- |
| Windows (PowerShell) | `claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp` |
| Linux | `claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker/MCPSoftMaker --mcp` |
| macOS | `claude mcp add --scope user softmaker -- ~/Applications/MCPSoftMaker.app/Contents/MacOS/MCPSoftMaker --mcp` |

| الأداة | ما يفعله |
| --- | --- |
| `open_interface` | تفتح الواجهة الرسومية لـ MCPSoftMaker على حاسوب المستخدم. |
| `list_projects` | تسرد المشاريع مع مجلدها ونوعها وعدد الطلبات المنتظرة. |
| `list_applications` | تسرد البرامج المعتمدة التي يبدؤها المستخدم من صفحة APPLICATIONS. |
| `list_examples` | تسرد الأمثلة الجاهزة التي يمكن أن تجلبها import_project، مع إطار عملها ومحتواها. |
| `import_project` | تنشئ مشروعًا من مثال في list_examples أو من ملف ‎.softmaker صدّره MCPSoftMaker. لا تستبدل أبدًا مجلدًا موجودًا. قد تأتي شيفرة الملف من أي شخص: اقرأها قبل تشغيلها. |
| `export_project` | تكتب مشروعًا في ملف ‎.softmaker واحد، لحفظه أو لإعطائه لشخص آخر. وتُستبعد الملفات التي يتجاهلها Git والملفات التي تحتوي على أسرار. |
| `duplicate_project` | تنسخ مشروعًا مع تصميمه وشيفرته المصدرية إلى مجلد جديد بجانب الأصل. |
| `list_options` | تسرد اللغات وأطر العمل مع تراخيصها وأنواع التخزين وعناصر التحكم وخطوات الدوال. |
| `get_design` | تعيد التصميم الكامل لمشروع: الشاشات وعناصر التحكم والروابط والبيانات والدوال. |
| `create_project` | تنشئ مشروعًا على القرص المحلي مع ملفاته الأولى ومستودع Git. لا تستبدل أبدًا مجلدًا موجودًا. |
| `add_screen` | تضيف نافذة أو صفحة ويب أو مورد API إلى تصميم. |
| `add_control` | تضع عنصر تحكم على شاشة، أو نقطة وصول في مورد API (‏kind هو طريقة HTTP وtext هو المسار). المواضع بالبكسل من الزاوية العلوية اليسرى. |
| `link_screens` | تربط شاشتين، واختياريًا عبر عنصر التحكم الذي يفتح الثانية. |
| `add_data_source` | تضيف قاعدة بيانات أو ملفًا إلى تصميم. ولا تنشئ الملف. |
| `add_function` | تضيف دالة مكوّنة من خطوات تعمل واحدة بعد الأخرى. |
| `create_text_generator` | تدرّب نموذج لغة صغيرًا على نصوص المستخدم، على هذا الحاسوب، وتضيفه إلى المشروع كشيفرة C#‎ قابلة للنقل. وتستغرق عدد الدقائق المحدد. يقلّد النموذج أسلوبًا: لا يعرف حقائق ولا يجيب عن الأسئلة. |
| `create_text_classifier` | تدرّب نموذجًا يصنّف النصوص إلى فئات، من ملف CSV، وتضيفه إلى المشروع كشيفرة C#‎ قابلة للنقل. |
| `add_ollama_model` | تضيف عميل C#‎ لنموذج كبير موجود (LLM أو متعدد الوسائط) يشغّله Ollama. ولا تنزّل النموذج. |
| `create_api_server` | تضيف إلى المشروع خادم REST API بلغة C#‎، مع مسار لكل نموذج ذكاء اصطناعي فيه، أو تحدّث هذه المسارات. |
| `add_financial_frame` | تضيف الدوال المالية لـ LM Market Pulse كمكتبة C#‎ (الأسعار و12 نموذج توقع والمؤشرات الفنية ومشاعر الأخبار والسلاسل الاقتصادية وتوزيعات الأرباح) والشاشات التي تستخدمها. للحصول على برنامج جاهز كامل، استخدم create_project مع إطار العمل marketpulse. |
| `add_ready_screens` | ترسم شاشات جاهزة مع دوالها، لتعديلها بعد ذلك: العلوم والإدارة والمالية وتحرير الفيديو والصوت وألعاب الفيديو. |
| `create_agent` | تضيف وكيل ذكاء اصطناعي إلى برنامج المستخدم كشيفرة C#‎: وكيلًا بسيطًا، أو تكراريًا يسند العمل إلى وكلاء آخرين. واستخدام الاسم نفسه يغيّر معاملاته. |
| `add_skill` | تضيف مهارة Claude Code إلى مشروع، في ‎.claude/skills. لا تستبدل أبدًا مهارة موجودة. |
| `add_subagent` | تضيف وكيلًا فرعيًا لـ Claude Code إلى مشروع، في ‎.claude/agents. لا تستبدل أبدًا وكيلًا موجودًا. |
| `add_hook` | تضيف خطافًا إلى ‎.claude/settings.json: إجراء ينفّذه Claude Code تلقائيًا عند حدث. لا تستخدمها إلا إذا طلب المستخدم ذلك. |
| `add_mcp_server` | تعرّف خادم MCP في ‎.mcp.json: خادم C#‎ جديدًا مكتوبًا للمشروع (أعطِ serverTools)، أو برنامجًا موجودًا (أعطِ command)، أو خادمًا بعيدًا (أعطِ url). |
| `get_next_request` | تأخذ أقدم طلب تركه المستخدم لـ Claude Code في الواجهة. نفّذ العمل في مجلد المشروع، ثم استدعِ complete_request. |
| `complete_request` | تسجّل نتيجة طلب أُخذ بواسطة get_next_request. |

في مستودع GBNEWS، يفتح `/softmaker` النافذة، وينفّذ `/softmaker work` الطلبات المنتظرة.

## 18. Git وGitHub

يسجّل SYNCHRONIZE التغييرات، ويجلب تغييرات GitHub، ثم يرسل تغييراتك. لا يُفرض حل التعارض أبدًا: تُلغى المزامنة ويجب حل التعارض في محرر. يستخدم MCPSoftMaker تسجيل دخول Git الموجود على حاسوبك ولا يرى كلمة مرورك أبدًا.

## 19. البيانات والأمان

| العنصر | المكان |
| --- | --- |
| مجلد البيانات على Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| مجلد البيانات على Linux وأنظمة Unix الأخرى | `~/.local/share/MCPSoftMaker` |
| مجلد البيانات على macOS | `~/Library/Application Support/MCPSoftMaker` |
| قاعدة البيانات | `softmaker.db` في مجلد البيانات، أو الملف المحدد في `MCPSOFTMAKER_DB` |
| برامج C#‎ وRust المعتمدة | `apps`، بجانب قاعدة البيانات |
| لغة الواجهة | `language.txt`، بجانب قاعدة البيانات |
| البرنامج المثبّت والأمثلة | `%LOCALAPPDATA%\Programs\MCPSoftMaker` على Windows، و`~/.local/opt/mcpsoftmaker` على Linux، و`~/Applications/MCPSoftMaker.app` على macOS |
| التصميم الذي يقرؤه Claude Code | `.softmaker/DESIGN.md`، في كل مشروع |
| معاملات الوكلاء | `.softmaker/agents`، في المشروع |
| أدوات Claude Code | `.claude` و`.mcp.json`، في المشروع |

| الجدول | المحتوى |
| --- | --- |
| SoftProject | المشاريع مع مجلدها وإطار عملها وخياراتها |
| SoftApp | الإصدارات المعتمدة وملاحظاتها ومرات تشغيلها |
| Screen, ScreenControl, ScreenLink | الشاشات وعناصرها والروابط |
| SoftFunction, FunctionNode, NodeLink | الدوال وخطواتها والروابط |
| DataSource, AiModel | البيانات والنماذج والوكلاء |
| ClaudeRequest | الطلبات ونتائجها |

- لا شيء في قاعدة البيانات مُشفَّر: لا تكتب أبدًا كلمة مرور في تصميم أو طلب. ولحماية بيانات برنامج نهائي، امنح المشروع مكتبة الأمان وشفِّر البيانات بنفسك.
- تُشغَّل البرامج دون صدفة أوامر (shell)، لذلك لا يُقرأ الاسم أبدًا كأمر.
- تُحدَّث قاعدة بيانات الإصدار السابق عند أول تشغيل.
- لا يرسل MCPSoftMaker شيئًا من تلقاء نفسه. يستخدم Claude Code وGitHub ومديرو الحزم والخدمات المالية الإنترنت عندما تطلبها.

### الأمان والتشفير والاتصال

يمكن منح المشروع مكتبة أمان مصنوعة ذاتيًا، **دون حزمة خارجية**، مكتوبة للغة C#‎ وللغة Rust. تُنسخ إلى المشروع باسم `<Name>.Security` (وحدة `security` في Rust)، وتحصل لوحتا DESIGN وFUNCTIONS على خطوات أمان (التشفير، وفك التشفير، والتجزئة، والتوقيع، والتحقق من توقيع، وتبادل مفتاح، واشتقاق مفتاح من كلمة مرور، إضافةً إلى خادم TCP والاتصال والإرسال والاستقبال).

| الجزء | المحتوى |
| --- | --- |
| الشِّفرات | AES-256-GCM وChaCha20-Poly1305 (موثَّقان)، كلمات مرور PBKDF2، SHA-2، HMAC؛ وفي C#‎ أيضًا RSA-OAEP وECDH وECDSA |
| ما بعد الكمّي | ML-KEM-768 (FIPS 203)، مكتوب من الصفر على Keccak مصنوع ذاتيًا، مع غلاف يربطه بشِفرة سريعة. تتطابق نسختا C#‎ وRust بايتًا ببايت |
| الاتصال | عميل وخادم TCP على IPv4 وIPv6 معًا، مع وضع آمن اختياري: TLS في C#‎، وقناة مفتاحها ML-KEM في Rust |

الشِّفرات الشائعة في C#‎ تستخدم التعمية المدمجة في المنصّة، وهي مُدقَّقة؛ أما ML-KEM ما بعد الكمّي والتجزئات فمصنوعة ذاتيًا كي لا يعتمد البرنامج على أي شيء خارجي. التعمية المصنوعة ذاتيًا مقدَّمة لهذا المنتج؛ دقِّقها قبل أي استخدام عالي المخاطر.

يمكن أيضًا **تعمية برنامج C#‎ وحمايته** عند الإنهاء. تُخفي التعمية سلاسل النص الصريح في البرنامج، على نسخة كي لا يُغيَّر مصدرك أبدًا. وتبني الحماية من العبث إصدار Release مُقوّى بلا رموز، وتجعل البرنامج يرفض العمل تحت منقّح، وتختمه بتجزئته الخاصة. لا يمكن لبرنامج مُدار أن يحفظ سرًّا حقيقيًا؛ لذا تمنع هذه الوسائل العبث العابر والتنقيح العادي، لا مهندسًا عكسيًا صبورًا.

### البريد الإلكتروني

تحتوي لوحة FUNCTIONS على مجموعة **Email** لكي يتعامل البرنامج مع البريد الإلكتروني كعميل أو كخادم أو كليهما. يفتح العميل صندوق بريد ويرسل عبر SMTP، ويقرأ عبر IMAP أو POP3، ويؤلّف رسالة مع مرفقاتها ويسلّمها. يستمع الخادم إلى الرسائل عبر SMTP على IPv4 وIPv6 ويأخذها واحدة تلو الأخرى. في المعالجة، تُحلَّل الرسالة الواردة إلى أجزائها ويُصفّى البريد الوارد وفق قواعد على المُرسِل أو الموضوع أو المحتوى. يكتبها Claude Code بمكتبة البريد الخاصة بالمشروع، مثل MailKit للغة C#‎؛ لا يُرسَل شيء حتى يُشغَّل البرنامج، ولا يسجّل التصميم سوى النية والأسماء، ولا يسجّل أبدًا حسابًا أو كلمة مرور.

## 20. بنية الشيفرة المصدرية

| المجلد | المحتوى |
| --- | --- |
| `src/MCPSoftMaker.Core` | قاعدة البيانات والتصميم وكتابة المشاريع والحزم وRUN والتطبيقات والنماذج والوكلاء وGit وClaude Code |
| `src/MCPSoftMaker` | النافذة (Avalonia) وخادم MCP |
| `src/MCPSoftMaker/Languages` | ترجمات الواجهة: ملف لكل لغة، ومفتاحه النص الإنجليزي |
| `Examples` | الأمثلة |
| `tests/MCPSoftMaker.Tests` | الاختبارات |
| `Documents` | المستندات بإحدى عشرة لغة وصورها و`build.py` الذي يكتب ملفات PDF |

<div dir="ltr">

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

</div>

للاختبارات السريعة فقط، أضف `--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"`.

## 21. الحدود

- لا يُعاد قراءة التصميم من الشيفرة: التغيير الذي يُجرى يدويًا في الشيفرة لا يظهر في الواجهة.
- يجب إنشاء مستودع GitHub على GitHub أولًا.
- العناصر والشاشات الجاهزة تصميم فقط: يكتب Claude Code شيفرتها.
- تبني GitHub Actions برنامج MCPSoftMaker وتثبّته وتختبره على Windows وLinux ‏(Ubuntu) وmacOS. وعلى macOS تُشغَّل جميع الاختبارات ما عدا الاختبار الذي يتحقق من أن التخطيط نفسه في كل اللغات، لأنه يعتمد على قياس النص في النظام. ولم يستخدم أحد نافذته يدويًا بعد على Linux وmacOS. ويحتاج أي نظام Unix آخر، مثل FreeBSD، إلى إصدار ‎.NET 11 خاص به، ولم يُجرَّب.
- على Linux وmacOS، يُنهي **STOP** البرنامج المعتمد ذا النافذة فورًا، دون السؤال عن الحفظ.
- بُنيت الأمثلة الكاملة الـ18 ونجحت اختباراتها. واستُوردت التصاميم الـ35، لكن البرامج التي يكتبها Claude Code منها لم تُختبر.
- اختُبر RUN وFINALIZE مع مشاريع C#‎ وPython وRust. أوامر Node.js وJava هي نفسها المذكورة في README، لكنها لم تُجرَّب من RUN.
- لم تُشغَّل نافذة Kivy ولا مشروع Android Java. ولم يُثبَّت أي تطبيق على هاتف. وشُغّل ‎.NET MAUI للحاسوب على Windows، وليس على Mac.
- لم تُشغَّل ملفات Dockerfile ولا مسارات عمل GitHub Actions.
- اختُبر الوكلاء مع خوادم Claude وOllama مُحاكاة.
- الواجهة الإنجليزية والمستندات الإنجليزية هي المرجع: كتب Claude الترجمات ولم يراجعها متحدثون أصليون.
- التوقع ليس نصيحة مالية. راجع الشيفرة المولّدة واختبرها دائمًا قبل نشرها.

## الملحق A. أطر العمل وأوامرها

| المعرّف | إطار العمل | اللغة | النوع | الترخيص | الأمر |
| --- | --- | --- | --- | --- | --- |
| `avalonia` | Avalonia | C#‎ | GUI application | MIT | `dotnet run --project src/App` |
| `marketpulse` | Financial application: prices, forecasts, news (Avalonia) | C#‎ | GUI application | MIT | `dotnet run --project src/App` |
| `wpf` | WPF (Windows only) | C#‎ | GUI application | MIT | `dotnet run --project src/App` |
| `winforms` | Windows Forms (Windows only) | C#‎ | GUI application | MIT | `dotnet run --project src/App` |
| `maui-desktop` | ‎.NET MAUI: Windows and Mac | C#‎ | GUI application | MIT | `dotnet run --project src/App` |
| `razor` | ASP.NET Core Razor Pages | C#‎ | Web server | MIT | `dotnet run --project src/App` |
| `mvc` | ASP.NET Core MVC | C#‎ | Web server | MIT | `dotnet run --project src/App` |
| `blazor` | Blazor Server | C#‎ | Web server | MIT | `dotnet run --project src/App` |
| `minimalapi` | ASP.NET Core Minimal API | C#‎ | واجهة API للويب | MIT | `dotnet run --project src/App` |
| `controllers` | ASP.NET Core Controllers | C#‎ | واجهة API للويب | MIT | `dotnet run --project src/App` |
| `tkinter` | Tkinter | Python | GUI application | PSF | `python -m app.main` |
| `pyside6` | PySide6 (Qt) | Python | GUI application | LGPL-3.0 | `python -m app.main` |
| `flask` | Flask with Jinja2 pages | Python | Web server | BSD-3-Clause | `python -m app.main` |
| `django` | Django | Python | Web server | BSD-3-Clause | `python manage.py runserver` |
| `fastapi-jinja2` | FastAPI with Jinja2 pages | Python | Web server | MIT / BSD-3-Clause | `python -m uvicorn app.main:app --reload` |
| `fastapi` | FastAPI | Python | واجهة API للويب | MIT | `python -m uvicorn app.main:app --reload` |
| `electron` | Electron | TypeScript | GUI application | MIT | `npm start` |
| `express-ejs` | Express with EJS pages | TypeScript | Web server | MIT / Apache-2.0 | `npm start` |
| `react` | React (TSX, TypeScript) | TypeScript | Web server | MIT | `npm start` |
| `react-jsx` | React (JSX, JavaScript) | TypeScript | Web server | MIT | `npm start` |
| `express` | Express | TypeScript | واجهة API للويب | MIT | `npm start` |
| `swing` | Swing | Java | GUI application | GPL-2.0 with Classpath Exception | `mvn compile exec:java` |
| `spring-thymeleaf` | Spring Boot with Thymeleaf pages | Java | Web server | Apache-2.0 | `mvn spring-boot:run` |
| `spring-api` | Spring Boot REST | Java | واجهة API للويب | Apache-2.0 | `mvn spring-boot:run` |
| `egui` | egui (eframe) | Rust | GUI application | MIT / Apache-2.0 | `cargo run` |
| `axum-askama` | Axum مع صفحات Askama | Rust | Web server | MIT / Apache-2.0 | `cargo run` |
| `axum` | Axum | Rust | واجهة API للويب | MIT | `cargo run` |
| `avalonia-mobile` | Avalonia: Android, iPhone and computer | C#‎ | Mobile application | MIT | `dotnet run --project src/App.Desktop` |
| `maui` | ‎.NET MAUI: Android and iPhone | C#‎ | Mobile application | MIT | `dotnet build src/App -t:Run -f net11.0-android` |
| `pwa` | Blazor WebAssembly: web application that the phone installs | C#‎ | Mobile application | MIT | `dotnet run --project src/App` |
| `kivy` | Kivy: Android, iPhone and computer | Python | Mobile application | MIT | `python -m app.main` |
| `expo` | React Native with Expo: Android and iPhone | TypeScript | Mobile application | MIT | `npm start` |
| `android-java` | Android views | Java | Mobile application | Apache-2.0 | `gradle installDebug` |
| `dioxus` | Dioxus: Android وiPhone والحاسوب | Rust | Mobile application | MIT / Apache-2.0 | `cargo run` |

`App` هو اسم المشروع. تُثبَّت حزم مشروع Python أو Node.js أولًا: يفعل RUN ذلك تلقائيًا.

## الملحق B. العناصر

### عناصر شاشة أو صفحة

| الحقل | العناصر |
| --- | --- |
| Display | **Label**, **ProgressBar**, **Image**, **TextViewer** |
| Action | **Button**, **FileDialog** |
| Input | **TextBox**, **PasswordBox**, **TextArea**, **CheckBox**, **RadioButton**, **ComboBox**, **DatePicker**, **Slider** |
| Data | **ListBox**, **DataGrid**, **TreeView**, **Chart**, **FileViewer** |
| Structure | **Panel**, **Tabs**, **Menu**, **StatusBar** |
| Service | **Scheduler**, **WebRequest** |
| AI | **AiModel**, **AiChat** |
| Finance | **InstrumentPicker**, **MarketChart**, **VolumeChart**, **IndicatorChart**, **ForecastPanel**, **NewsTable**, **MacroTable**, **CorporateActions**, **PortfolioTable** (المراكز مع تكلفتها وقيمتها وربحها), **BudgetTable** (ميزانية كل شهر مع الفرق), **LedgerTable** (قيود محاسبية: المدين يساوي الدائن دائمًا), **LoanCalculator** (أقساط قرض وجدول سداده), **CurrencyConverter** (مبلغ محوَّل بسعر الصرف في تاريخ معيّن) |
| Science | **FunctionPlot** (منحنيات دالة أو أكثر، مع تكبير والقيمة تحت المؤشر), **ScatterPlot** (نقاط مقيسة مع أشرطة الخطأ ومنحنى ملائم), **Histogram** (توزيع سلسلة مع عدد الفئات), **Heatmap** (جدول قيم معروضة بالألوان مع مقياس), **SurfacePlot** (سطح ثلاثي الأبعاد يدور مع المؤشر), **SpectrumPlot** (السعة لكل تردد في إشارة), **FormulaEditor** (صيغة يكتبها المستخدم وتُفحص أثناء الكتابة. تُحلَّل ولا تُنفَّذ أبدًا كشيفرة), **MatrixGrid** (مصفوفة يملؤها المستخدم), **UnitConverter** (قيمة مع وحدتها، محوَّلة بدقة), **StatisticsPanel** (ملخص سلسلة: العدد والمتوسط والوسيط والانحراف والربيعات), **SimulationView** (رسم نموذج يتغير مع الزمن: بدء وإيقاف مؤقت وخطوة وسرعة), **SensorInput** (قياسات مقروءة من جهاز، مع وقتها ووحدتها), **MoleculeViewer** (جزيء ثلاثي الأبعاد مقروء من ملف MOL أو PDB) |
| Administration | **LoginForm** (الاسم وكلمة المرور، مع الأخطاء وتقدّم تسجيل الدخول), **UserTable** (مستخدمو البرنامج: بحث وإضافة وتعطيل), **RoleMatrix** (أذونات كل دور), **AuditLog** (من فعل ماذا ومتى. للقراءة فقط ولا يُغيَّر أبدًا), **CalendarView** (تقويم مع أحداث: يوم أو أسبوع أو شهر), **ApprovalList** (طلبات للموافقة أو الرفض مع تعليق), **DocumentList** (مستندات مع إصداراتها وبحث), **InvoiceEditor** (فاتورة أو عرض سعر: البنود والضرائب والمجموع), **EmployeeTable** (الموظفون وسجلاتهم), **StockTable** (المخزون مع تنبيه عند النزول تحت الحد الأدنى), **SignatureBox** (توقيع مرسوم بالمؤشر أو بالإصبع), **KpiTile** (رقم مهم واحد مع تغيّره), **PrintPreview** (الصفحات كما ستُطبع أو تُحفظ بصيغة PDF), **SettingsForm** (إعدادات البرنامج، تُفحص قبل حفظها) |
| Video and audio | **VideoPlayer** (فيديو مع تشغيل وإيقاف مؤقت وعرض إطار بإطار والوقت), **Timeline** (مسارات فيديو وصوت: تحريك المقاطع وقصّها وتشذيبها، مع رأس التشغيل), **MediaBin** (ملفات مستوردة مع صورة مصغّرة ومدة، لسحبها إلى الخط الزمني), **WaveformView** (شكل الصوت، لاختيار جزء منه), **AudioMixer** (المستوى والتوازن والكتم والعزف المنفرد لكل مسار), **Equalizer** (مستوى كل نطاق ترددات), **LevelMeter** (مستوى الصوت، مع إشارة عندما يكون مرتفعًا جدًا), **EffectsPanel** (مؤثرات المقطع المختار وإعداداتها), **TransitionsPanel** (انتقالات بين مقطعين), **ColorPanel** (ألوان الصورة، مع عرض قبل وبعد), **SubtitleEditor** (ترجمات نصية تُقرأ وتُحفظ بصيغة SRT أو VTT), **RecorderPanel** (يسجّل مصدرًا اختاره المستخدم ويراه), **ExportPanel** (يكتب النتيجة، مع تقدّمها وطريقة لإيقافها) |
| Games | **GameCanvas** (المنطقة التي تُرسم فيها اللعبة، بخطوة زمنية ثابتة), **SpriteView** (صورة تتحرك، مع حركاتها وحدودها), **TileMap** (خريطة من مربعات، منها ما يوقف اللاعب), **Hud** (معلومات مرسومة فوق اللعبة), **HealthBar** (صحة الشخصية أو طاقتها), **Inventory** (أغراض اللاعب: استخدام وتحريك وإسقاط), **Minimap** (خريطة صغيرة فيها مكان اللاعب), **DialogueBox** (كلام شخصية وإجابات اللاعب), **VirtualJoystick** (عصا تحكم على شاشة لمس), **GameMenu** (القائمة الأولى وقائمة الإيقاف المؤقت), **LevelSelector** (المستويات، ومنها ما زال مقفلًا), **ScoreBoard** (أفضل النتائج) |

### عناصر إضافية لتطبيق جوال

| الحقل | العناصر |
| --- | --- |
| Mobile | **AppBar** (شريط في الأعلى: رجوع وعنوان وإجراءات), **BottomTabs** (الشاشات الرئيسية، في الأسفل), **Drawer** (قائمة تنزلق من الجانب), **FloatingButton** (الإجراء الرئيسي للشاشة), **SwipeList** (قائمة تُسحب إلى الأسفل للتحديث، مع إجراءات عند انزلاق عنصر), **CameraView** (الكاميرا. يُطلب الإذن عند أول استخدام), **BarcodeScanner** (يقرأ رمز QR أو رمزًا شريطيًا), **MapView** (خريطة فيها مكان الهاتف، إذا سمح المستخدم), **MotionSensor** (حركة الهاتف واتجاهه), **Notification** (إشعار، حتى عندما يكون التطبيق مغلقًا), **BiometricLogin** (تسجيل الدخول بالإصبع أو الوجه عبر النظام), **ShareButton** (يرسل نصًا أو ملفًا إلى تطبيق آخر) |

### عناصر واجهة API للويب

| الحقل | العناصر |
| --- | --- |
| Endpoint | **GET**, **POST**, **PUT**, **PATCH**, **DELETE** |

## الملحق C. خطوات الدالة

| الحقل | الخطوة | ما يفعله |
| --- | --- | --- |
| General | Event | تبدأ الدالة: حدث عنصر تحكم أو طلب أو بدء البرنامج |
| General | Read value | تقرأ عنصر تحكم أو معامل طلب |
| General | Set value | تغيّر عنصر تحكم أو الاستجابة |
| General | Open screen | تعرض شاشة أو صفحة |
| General | Close screen | تغلق شاشة |
| General | Read data | تقرأ قاعدة بيانات أو ملفًا |
| General | Write data | تضيف بيانات أو تغيّرها |
| General | Delete data | تزيل بيانات |
| General | Condition | تختار مسارًا: سمّ الرابطين yes وno |
| General | Loop | تكرر الخطوات التالية |
| General | Calculate | تحسب نتيجة |
| General | Call API | تستدعي خدمة ويب |
| General | Ask model | ترسل نصًا إلى نموذج ذكاء اصطناعي في المشروع |
| General | Run agent | تعطي مهمة لوكيل ذكاء اصطناعي في المشروع |
| Finance | Market data | تقرأ الأسعار أو سلسلة اقتصادية أو توزيعات الأرباح أو تجزئة الأسهم |
| Finance | Forecast | تقدّر الأسعار التالية |
| Finance | News sentiment | تقرأ الأخبار المالية ومشاعرها |
| Science | Statistics | المتوسط والانحراف والارتباط والاختبار الإحصائي |
| Science | Solve equation | تجد القيم التي تحل معادلة أو نظام معادلات |
| Science | Fit curve | تجد المنحنى الأقرب إلى النقاط المقيسة |
| Science | Transform signal | ترشيح وطيف وتنعيم |
| Science | Simulate | تحسب الحالة التالية لنموذج |
| Science | Convert units | تغيّر وحدة قيمة |
| Science | Read measurements | تقرأ جهازًا أو ملف قياسات |
| Administration | Check permission | تتوقف عندما لا يملك المستخدم الحق |
| Administration | Approve or refuse | تسجّل القرار ومن اتخذه |
| Administration | Write audit log | تسجّل من فعل ماذا ومتى |
| Administration | Create PDF | تكتب مستندًا للطباعة أو الإرسال |
| Administration | Send email | ترسل رسالة بعد أن يؤكدها المستخدم |
| Administration | Schedule task | تشغّل الخطوات التالية لاحقًا أو بانتظام |
| Administration | Back up data | تنسخ البيانات وتتحقق من النسخة |
| Finance | Calculate loan | أقساط القرض وجدول سداده |
| Finance | Convert currency | تستخدم سعر الصرف في تاريخ معيّن |
| Finance | Value portfolio | قيمة المراكز وربحها ومخاطرها |
| Finance | Post entry | تسجّل قيدًا محاسبيًا: المدين يساوي الدائن |
| Video and audio | Import media | تقرأ فيديو أو صوتًا أو صورة، مع خصائصها |
| Video and audio | Cut clip | تحتفظ بجزء من مقطع دون تغيير الملف الأصلي |
| Video and audio | Join clips | تضع المقاطع واحدًا بعد الآخر، مع انتقال |
| Video and audio | Apply effect | تغيّر صورة مقطع أو صوته |
| Video and audio | Mix audio | تدمج الأصوات بمستوياتها |
| Video and audio | Add subtitles | تضيف نصوصًا مع أوقاتها |
| Video and audio | Export media | تكتب الملف النهائي مع تقدّمه |
| Games | Game loop | تكرر الخطوات التالية في كل خطوة زمنية |
| Games | Read player input | لوحة المفاتيح أو الفأرة أو ذراع التحكم أو اللمس |
| Games | Move object | تغيّر مكانًا انطلاقًا من سرعة |
| Games | Detect collision | تحدد الكائنات التي تتلامس |
| Games | Create object | تضيف عدوًا أو طلقة أو غرضًا |
| Games | Change score | النقاط والأرواح والمستوى |
| Games | Play sound | موسيقى أو مؤثر |
| Games | Save game | تحفظ تقدّم اللاعب |
| Mobile | Take picture | كاميرا الهاتف أو معرض صوره |
| Mobile | Read position | مكان الهاتف، إذا سمح المستخدم |
| Mobile | Send notification | رسالة على الهاتف، الآن أو لاحقًا |
| Mobile | Vibrate | إشارة قصيرة في اليد |
| Mobile | Share | تعطي نصًا أو ملفًا لتطبيق آخر |
| Security | Encrypt data | يُشفِّر نصًّا أو بايتات، بشِفرة كلاسيكية أو ما بعد كمّية |
| Security | Decrypt data | يقرأ من جديد بيانات سبق تشفيرها |
| Security | Hash data | يحسب بصمة للبيانات باستخدام SHA-2 |
| Security | Sign data | يوقّع البيانات بمفتاح خاص |
| Security | Check signature | يتحقق من توقيع مقابل مفتاح عام |
| Security | Exchange key | يتفق على مفتاح مشترك مع الطرف الآخر |
| Security | Key from password | يشتق مفتاحًا من كلمة مرور باستخدام PBKDF2 |
| Security | Start TCP server | يستمع للاتصالات على IPv4 وIPv6، مع وضع آمن اختياري |
| Security | Connect over TCP | يفتح اتصالًا بخادم، مع وضع آمن اختياري |
| Security | Send over TCP | يرسل رسالة على اتصال |
| Security | Receive over TCP | يقرأ الرسالة التالية من اتصال |
| Email | Open mailbox | يتصل بصندوق بريد كعميل عبر SMTP أو IMAP أو POP3 |
| Email | Fetch email | يقرأ الرسائل من صندوق البريد، مع مرشّح |
| Email | Compose email | ينشئ رسالة بنصها ومرفقاتها |
| Email | Deliver email | يرسل رسالة مؤلَّفة عبر الاتصال |
| Email | Parse email | يحلّل رسالة واردة إلى أجزائها |
| Email | Filter email | يصنّف الرسائل الواردة وفق قواعد |
| Email | Start email server | يستقبل الرسائل عبر SMTP على IPv4 وIPv6 |
| Email | Receive email | يأخذ الرسالة التالية التي استقبلها الخادم |
| General | Show message | تُعلم المستخدم |
| General | Instruction | أي خطوة أخرى، موصوفة بكلماتك |

## الملحق D. المكوّنات الاختيارية

| اللغة | المكوّن | الترخيص |
| --- | --- | --- |
| C#‎ | CommunityToolkit.Mvvm | MIT |
| C#‎ | LiveCharts2 | MIT |
| C#‎ | ML.NET | MIT |
| C#‎ | ONNX Runtime | MIT |
| C#‎ | LLamaSharp | MIT |
| C#‎ | Entity Framework Core | MIT |
| C#‎ | Serilog | Apache-2.0 |
| C#‎ | Bootstrap | MIT |
| C#‎ | MudBlazor | MIT |
| C#‎ | Math.NET Numerics | MIT |
| C#‎ | ScottPlot | MIT |
| C#‎ | ClosedXML (Excel files) | MIT |
| C#‎ | MailKit | MIT |
| C#‎ | Quartz.NET | Apache-2.0 |
| C#‎ | NAudio | MIT |
| C#‎ | FFMpegCore (needs FFmpeg) | MIT, FFmpeg: LGPL or GPL |
| C#‎ | LibVLCSharp | LGPL-2.1 |
| C#‎ | MonoGame | MS-PL |
| C#‎ | Raylib-cs | Zlib |
| C#‎ | SkiaSharp | MIT |
| C#‎ | ZXing.Net (bar codes) | Apache-2.0 |
| C#‎ | QuestPDF | **مدفوع**: تجاري، مع نسخة مجتمعية مجانية بشروط |
| C#‎ | Telerik UI | **مدفوع**: تجاري |
| C#‎ | DevExpress | **مدفوع**: تجاري |
| C#‎ | Syncfusion | **مدفوع**: تجاري، مع نسخة مجتمعية مجانية بشروط |
| Python | SQLAlchemy | MIT |
| Python | Hugging Face Transformers | Apache-2.0 |
| Python | Matplotlib | PSF-based |
| Python | NumPy | BSD-3-Clause |
| Python | SciPy | BSD-3-Clause |
| Python | pandas | BSD-3-Clause |
| Python | SymPy | BSD-3-Clause |
| Python | openpyxl (Excel files) | MIT |
| Python | ReportLab (PDF) | BSD-3-Clause |
| Python | MoviePy (needs FFmpeg) | MIT, FFmpeg: LGPL or GPL |
| Python | pygame | LGPL-2.1 |
| Python | Arcade | MIT |
| Python | Bootstrap | MIT |
| TypeScript | Prisma ORM | Apache-2.0 |
| TypeScript | Bootstrap | MIT |
| TypeScript | Plotly.js | MIT |
| TypeScript | Three.js | MIT |
| TypeScript | Phaser | MIT |
| TypeScript | PDFKit | MIT |
| TypeScript | AG Grid Enterprise | **مدفوع**: تجاري |
| Java | Hibernate ORM | Apache-2.0 |
| Java | LangChain4j | Apache-2.0 |
| Java | Apache Commons Math | Apache-2.0 |
| Java | Apache POI (Excel files) | Apache-2.0 |
| Java | Apache PDFBox | Apache-2.0 |
| Java | JFreeChart | LGPL-2.1 |
| Java | libGDX | Apache-2.0 |
| Java | FlatLaf | Apache-2.0 |
| Java | Bootstrap | MIT |
| Rust | Serde | MIT / Apache-2.0 |
| Rust | Tokio | MIT |
| Rust | SQLx | MIT / Apache-2.0 |
| Rust | rusqlite | MIT |
| Rust | reqwest | MIT / Apache-2.0 |
| Rust | tracing | MIT |
| Rust | Polars | MIT |
| Rust | ndarray | MIT / Apache-2.0 |
| Rust | nalgebra | Apache-2.0 |
| Rust | Candle | MIT / Apache-2.0 |
| Rust | Rayon | MIT / Apache-2.0 |
| Rust | Plotters | MIT |
| Rust | egui_plot | MIT / Apache-2.0 |
| Rust | Bevy | MIT / Apache-2.0 |
| Rust | rodio | MIT / Apache-2.0 |
| Rust | rust_xlsxwriter (Excel files) | MIT / Apache-2.0 |
| Rust | printpdf | MIT |
| Rust | Bootstrap | MIT |

## الملحق E. كلمات الواجهة

كلمات الواجهة بالإنجليزية كما في الصور، وبالعربية عند اختيار هذه اللغة في أعلى اليمين.

| English | العربية |
| --- | --- |
| ADD OR CHANGE | إضافة أو تغيير |
| ADD READY-MADE SCREENS | إضافة شاشات جاهزة |
| ADD TO PROJECT | إضافة إلى المشروع |
| ADD TO THE NEW PROJECT | إضافة إلى المشروع الجديد |
| ADD TO THE PROJECT | إضافة إلى المشروع |
| AGENTS | الوكلاء |
| AI | ذكاء اصطناعي |
| ALL GROUPS | كل المجموعات |
| APPLICATIONS | التطبيقات |
| ASK CLAUDE TO FIX | اطلب من CLAUDE الإصلاح |
| BACK | رجوع |
| BROWSE | استعراض |
| CANCEL | إلغاء |
| CHECK | فحص |
| CLAUDE CODE | CLAUDE CODE |
| CLAUDE TOOLS | أدوات CLAUDE |
| CREATE PROJECT | إنشاء المشروع |
| CREATE REST API SERVER | إنشاء خادم REST API |
| CREATE THE FILE | إنشاء الملف |
| DATA | البيانات |
| DECLINE AND QUIT | رفض وخروج |
| DELETE | حذف |
| DESIGN | التصميم |
| DUPLICATE | تكرار |
| EXAMPLES | الأمثلة |
| EXPORT | تصدير |
| EXPORT DESIGN ONLY | تصدير التصميم فقط |
| FILE | ملف |
| FINALIZE | إنهاء |
| FOLDER | المجلد |
| FOLDER MISSING | المجلد مفقود |
| FUNCTIONS | الدوال |
| GENERATE | توليد |
| I ACCEPT | أوافق |
| IMPORT | استيراد |
| IMPORT A PROGRAM | استيراد برنامج |
| IMPORT A PROJECT | استيراد مشروع |
| IMPORT THIS EXAMPLE | استيراد هذا المثال |
| IN PROGRESS | قيد العمل |
| INSTALL | تثبيت |
| LAUNCH | تشغيل |
| LEAVE FOR CLAUDE CODE | اتركه لـ CLAUDE CODE |
| LINKS | الروابط |
| LIST INSTALLED | عرض المثبتة |
| LOCK | قفل |
| LOCKED | مقفل |
| MODELS | النماذج |
| NEW FUNCTION | دالة جديدة |
| NEW PROJECT | مشروع جديد |
| NEW VERSION | إصدار جديد |
| NEXT | التالي |
| NO | لا |
| OPEN | فتح |
| OPEN EDITOR | فتح المحرر |
| OPEN IN BROWSER | فتح في المتصفح |
| OPEN WORKSPACE | فتح مساحة العمل |
| PALETTE | اللوحة |
| PLUG LIST | العناصر |
| PROJECT | المشروع |
| PROJECTS | المشاريع |
| PROPERTIES | الخصائص |
| REMOVE | إزالة |
| RENAME | إعادة تسمية |
| RUN | التشغيل |
| RUNNING | يعمل |
| SAVE | حفظ |
| START TRAINING | بدء التدريب |
| STOP | إيقاف |
| SYNCHRONIZE | مزامنة |
| TEST | اختبار |
| TRY | جرّب |
| UNLOCK | فتح القفل |
| WHOLE DESIGN | التصميم كاملا |
| WORKING PROGRAM | برنامج جاهز |
| WRITE WITH CLAUDE | الكتابة مع CLAUDE |
| YES | نعم |
| AiChat | محادثة ذكاء اصطناعي |
| AiModel | نموذج ذكاء اصطناعي |
| AppBar | شريط التطبيق |
| ApprovalList | قائمة الموافقات |
| AudioMixer | مازج الصوت |
| AuditLog | سجل التدقيق |
| BarcodeScanner | قارئ الرموز |
| BiometricLogin | دخول بيومتري |
| BottomTabs | تبويبات سفلية |
| BudgetTable | جدول الميزانية |
| Button | زر |
| CalendarView | تقويم |
| CameraView | الكاميرا |
| Chart | مخطط |
| CheckBox | خانة اختيار |
| ColorPanel | لوحة الألوان |
| ComboBox | قائمة منسدلة |
| Condition | شرط |
| CorporateActions | التوزيعات والتجزئة |
| CurrencyConverter | محول العملات |
| DataGrid | جدول |
| DatePicker | اختيار التاريخ |
| DialogueBox | مربع الحوار |
| DocumentList | قائمة المستندات |
| Drawer | قائمة جانبية |
| EffectsPanel | لوحة المؤثرات |
| EmployeeTable | جدول الموظفين |
| Equalizer | معادل الصوت |
| Event | الحدث |
| ExportPanel | لوحة التصدير |
| FileDialog | اختيار ملف |
| FileViewer | عارض ملفات |
| Finalize | إنهاء |
| FloatingButton | زر عائم |
| ForecastPanel | لوحة التوقعات |
| FormulaEditor | محرر الصيغ |
| FunctionPlot | رسم دالة |
| GameCanvas | مساحة اللعب |
| GameMenu | قائمة اللعبة |
| GitHub repository | مستودع GitHub |
| HealthBar | شريط الصحة |
| Heatmap | خريطة حرارية |
| Histogram | مدرج تكراري |
| Hud | معلومات اللعبة |
| Image | صورة |
| IndicatorChart | مخطط المؤشرات |
| Instruction | تعليمة |
| InstrumentPicker | اختيار الأداة المالية |
| Inventory | المخزون |
| InvoiceEditor | محرر الفواتير |
| KpiTile | مؤشر رئيسي |
| Label | تسمية |
| LedgerTable | دفتر القيود |
| LevelMeter | مقياس المستوى |
| LevelSelector | اختيار المستوى |
| ListBox | قائمة |
| LoanCalculator | حاسبة القروض |
| LoginForm | نموذج الدخول |
| Loop | حلقة |
| MCP server | خادم MCP |
| MacroTable | جدول الاقتصاد |
| MapView | خريطة |
| MarketChart | مخطط الأسعار |
| MatrixGrid | مصفوفة |
| MediaBin | ملفات مستوردة |
| Menu | قائمة أوامر |
| Minimap | خريطة مصغرة |
| MoleculeViewer | عارض الجزيئات |
| MotionSensor | مستشعر الحركة |
| NewsTable | جدول الأخبار |
| Notification | إشعار |
| Objects of the project | كائنات المشروع |
| Opened by | يفتحه |
| Panel | لوحة |
| PasswordBox | كلمة المرور |
| PortfolioTable | جدول المحفظة |
| PrintPreview | معاينة الطباعة |
| ProgressBar | شريط التقدم |
| RadioButton | زر خيار |
| RecorderPanel | لوحة التسجيل |
| RoleMatrix | مصفوفة الأدوار |
| ScatterPlot | مخطط مبعثر |
| Scheduler | مجدول |
| ScoreBoard | لوحة النقاط |
| SensorInput | مستشعر |
| SettingsForm | نموذج الإعدادات |
| ShareButton | زر المشاركة |
| SignatureBox | مربع التوقيع |
| SimulationView | عرض المحاكاة |
| Slider | شريط تمرير |
| SpectrumPlot | طيف |
| SpriteView | شخصية متحركة |
| Start from | ابدأ من |
| StatisticsPanel | لوحة الإحصاءات |
| StatusBar | شريط الحالة |
| StockTable | جدول المخزون |
| SubtitleEditor | محرر الترجمة |
| SurfacePlot | سطح ثلاثي الأبعاد |
| SwipeList | قائمة بالسحب |
| Tabs | علامات تبويب |
| Text | النص |
| TextArea | نص طويل |
| TextBox | مربع نص |
| TextViewer | عارض نص |
| TileMap | خريطة البلاطات |
| Timeline | خط زمني |
| TransitionsPanel | لوحة الانتقالات |
| TreeView | عرض شجري |
| UnitConverter | محول الوحدات |
| UserTable | جدول المستخدمين |
| VideoPlayer | مشغل فيديو |
| VirtualJoystick | عصا تحكم افتراضية |
| VolumeChart | مخطط الحجم |
| WaveformView | شكل الموجة |
| WebRequest | طلب ويب |
| What it does | ماذا يفعل |
| Working programs | برامج جاهزة |

</div>
