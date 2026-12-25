<div dir="rtl">

# MCPSoftMaker

[English](../../README.md) | [Français](../fr/README.md) | [Deutsch](../de/README.md) | [Italiano](../it/README.md) | [Español](../es/README.md) | [Português](../pt/README.md) | [中文](../zh/README.md) | [日本語](../ja/README.md) | **العربية** | [Русский](../ru/README.md)

> الواجهة الإنجليزية والمستندات الإنجليزية هي المرجع: كتب Claude الترجمات ولم يراجعها متحدثون أصليون.

‏MCPSoftMaker برنامج رسومي وخادم MCP لأداة Claude Code. ترسم البرنامج بشاشة مرئية، ويكتب Claude Code شيفرته المصدرية في مشروع حقيقي على قرصك. ويعمل على Windows وLinux وmacOS.

![متجر مرسوم في MCPSoftMaker: التصميم ولوحة العناصر والخصائص](design.png)

| المستند | المحتوى |
| --- | --- |
| [دليل المستخدم](UserGuide.md) ([PDF](UserGuide.pdf)) | كيفية تثبيت البرنامج واستخدامه، خطوة بخطوة |
| [الدليل المرجعي](Guide.md) ([PDF](Guide.pdf)) | كل صفحة وخيار وتنسيق وحدّ |
| [الأمثلة](../../Examples/README.md) | 51 مشروعًا للاستيراد (بالإنجليزية) |
| [كل اللغات](../README.md) | المستندات بعشر لغات |

## جولة بالصور

**1. ابدأ من مثال أو من مشروع جديد.** 18 مثالًا هي برامج كاملة مع اختباراتها، و33 هي تصاميم يمكن تعديلها وطلب كتابتها.

![صفحة EXAMPLES](../images/examples.png)

**2. ارسم الشاشات وحدّد ما يحدث.** الدالة سلسلة من الخطوات، وللشرط مساران.

![صفحة FUNCTIONS](../images/functions.png)

**3. اطلب من Claude Code كتابة البرنامج.** يقرأ التصميم ويكتب الشيفرة ثم يبنيها ويختبرها.

![صفحة CLAUDE CODE](../images/claude-code.png)

**4. شغّله واختبره واعتمده نهائيًا.** في أي وقت، منذ الدقيقة الأولى للمشروع.

![صفحة RUN](../images/run.png)

**5. استخدم البرامج الجاهزة.** تبدأ بنقرة واحدة، وتعرض برامج الويب مخرجاتها.

![صفحة APPLICATIONS](../images/applications.png)

**6. أدر كل المشاريع.** انسخها وأعد تسميتها وصدّرها إلى ملف واحد واستوردها وأزلها.

![صفحة PROJECTS](../images/projects.png)

## الميزات

- **مشروع جديد**: تطبيق سطح مكتب أو خادم ويب أو واجهة API للويب أو تطبيق جوال بلغة C#‎ أو Python أو TypeScript أو JavaScript أو Java أو Rust. يعرض كل إطار عمل ترخيصه، والمكوّنات المدفوعة مميّزة بعلامة. الاختبارات وGitHub Actions وDockerfile والترخيص وREADME اختيارية أو مضمّنة.
- **محلي أولًا**: يوجد المشروع في مجلد محلي مع مستودع Git. ويمكن ربط مستودع GitHub موجود ومزامنته.
- **المحرر**: يعثر على Visual Studio Code وCursor وVisual Studio وRider، ويثبّت إضافات اللغة في Visual Studio Code وCursor.
- **مساحات العمل**: مساحة لكل مشروع، ضمن مجموعات. تعرض شجرة المشروع كله. ويمكن قفل مساحة العمل.
- **DESIGN**: اسحب العناصر (plugs، وهي عناصر تحكم أو نقاط وصول) إلى شاشة، وحرّكها وغيّر حجمها، ثم اسحب من نقطة برتقالية إلى عنصر آخر لربطهما.
- **LINKS**: خريطة النوافذ ونوافذ MDI الفرعية ومساحات العمل ومربعات الحوار والصفحات أو الموارد، والروابط بينها.
- **FUNCTIONS**: خطوات مرتبطة ببعضها وبكائنات المشروع.
- **DATA**: ‏SQLite أو PostgreSQL أو SQL Server أو MySQL أو JSON أو CSV أو XML، مع جداول. يمكن إنشاء SQLite والتخزين في ملفات داخل مجلد المشروع.
- **MODELS**: معالج (Scenario، Data، Train، Evaluate، Use) يدرّب مولّد نصوص صغيرًا أو مصنّف نصوص على حاسوبك، أو يضيف نموذج Ollama موجودًا (LLM أو متعدد الوسائط).
- **AGENTS**: وكلاء ذكاء اصطناعي بسيطون أو تكراريون لبرنامجك، مع Claude أو Ollama.
- **CLAUDE TOOLS**: مهارات ووكلاء فرعيون وخطافات (hooks) وخوادم MCP لأداة Claude Code.
- **CLAUDE CODE**: طلب يرسل التصميم ونصّك إلى Claude Code.
- **RUN**: يبدأ البرنامج ويختبره في أي وقت، ويثبّت حزم مشاريع Python وNode.js، ويفتح برنامج الويب في المتصفح. وبعد أي فشل، تُعدّ نقرة واحدة الطلب الذي يطلب من Claude Code إصلاحه.
- **APPLICATIONS**: البرامج المعتمدة نهائيًا مع إصدارها وملاحظاتها، لتشغيلها أو إيقافها أو تحديثها أو إزالتها.
- **PROJECTS**: انسخ مشاريع قاعدة البيانات أو أعد تسميتها أو صدّرها أو استوردها أو أزلها. المشروع المصدَّر ملف `.softmaker` واحد، مع شيفرته المصدرية أو بدونها. ولا تدخل فيه الأسرار ولا الملفات التي يتجاهلها Git.
- **عشر لغات**: تبدأ الواجهة بالإنجليزية. تغيّرها القائمة في أعلى اليمين إلى الفرنسية أو الألمانية أو الإيطالية أو الإسبانية أو البرتغالية أو الصينية أو اليابانية أو العربية أو الروسية، وتحتفظ كل صفحة بالتخطيط نفسه.
- **EXAMPLES**: ‏51 مشروعًا لكل أطر العمل، في مجلد [Examples](../../Examples/README.md).

### تطبيقات سطح المكتب

| اللغة | أطر العمل |
| --- | --- |
| C#‎ | Avalonia, ‎.NET MAUI (Windows and Mac), WPF, Windows Forms |
| Python | Tkinter, PySide6 |
| TypeScript | Electron |
| Java | Swing |
| Rust | egui |

برامج WPF وWindows Forms لا تعمل إلا على Windows، لكن يمكن بناؤها على Linux وmacOS. يحتاج مشروع ‎.NET MAUI إلى تثبيت إضافي يتطلب صلاحيات المسؤول: `dotnet workload install maui-windows`.

### مواقع الويب وواجهات API للويب

| اللغة | موقع ويب | واجهة API للويب |
| --- | --- | --- |
| C#‎ | Blazor Server, Razor Pages, MVC | Minimal API, Controllers |
| Python | Django، ‏Flask مع Jinja2، ‏FastAPI مع Jinja2 | FastAPI |
| TypeScript or JavaScript | React ‏(TSX أو JSX)، ‏Express مع EJS | Express |
| Java | Spring Boot مع Thymeleaf | Spring Boot REST |
| Rust | Axum مع Askama | Axum |

- يأتي **Django** مع موقع الإدارة الخاص به وSQLite. على خادم حقيقي، عيّن `DJANGO_SECRET_KEY` و`DJANGO_ALLOWED_HOSTS`، وخلف HTTPS عيّن أيضًا `DJANGO_TRUSTED_ORIGINS`.
- يستخدم **React** أداة Vite. تعمل الصفحات في المتصفح، وتأتي بياناتها من واجهة API للويب. ويقدّمها Dockerfile بواسطة nginx.

### تطبيقات الجوال

| إطار العمل | اللغة | يعمل على |
| --- | --- | --- |
| Avalonia | C#‎ | Android وiPhone والحاسوب |
| ‎.NET MAUI | C#‎ | Android وiPhone |
| Blazor PWA | C#‎ | متصفح أي هاتف، دون متجر تطبيقات |
| Kivy | Python | Android وiPhone |
| Expo | TypeScript | Android وiPhone |
| Android | Java | Android |
| Dioxus | Rust | Android وiPhone والحاسوب |

يعطي ملف README في كل مشروع الأوامر الخاصة بالهاتف. يحتاج Android إلى Android SDK وJava، ويحتاج iPhone إلى جهاز Mac مع Xcode.

### عناصر حسب المجال وشاشات جاهزة

تحتوي لوحتا DESIGN وFUNCTIONS على عناصر وخطوات للعلوم والإدارة والمالية والفيديو والصوت والألعاب والجوال. يرسم **ADD READY-MADE SCREENS** شاشات مجال كامل وروابطه ودواله. وهي تصميم فقط: يكتب Claude Code شيفرتها بعد ذلك.

### شيفرة C#‎ المضافة إلى المشروع

لا تحتاج هذه الشيفرة إلى MCPSoftMaker ولا إلى Windows. ويستدعيها أي برنامج بلغة أخرى عبر خادم REST.

| المشروع | المحتوى |
| --- | --- |
| `<Name>.Models` | النماذج المدرَّبة وعملاء Ollama، دون أي حزمة |
| `<Name>.Finance` | دوال LM Market Pulse: الأسعار والمؤشرات والتوقعات والأخبار والسلاسل الاقتصادية وتوزيعات الأرباح وتجزئة الأسهم |
| `<Name>.Agents` | وكلاء الذكاء الاصطناعي مع حدودهم (الجولات والمستويات والوكلاء والرموز tokens والدقائق) والموافقات |
| `<Name>.Api` | خادم REST للنماذج والدوال المالية والوكلاء |

يستخدم وكيل Claude واجهة Claude API التي تُحتسب تكلفتها بشكل منفصل عن Claude Code:

<div dir="ltr">

```
ant auth login   # or set ANTHROPIC_API_KEY, ant CLI: https://platform.claude.com/docs/en/cli-sdks-libraries/cli/quickstart
```

</div>

يحتاج نموذجه الافتراضي، Claude Opus 5.6، إلى الاحتفاظ بالبيانات لمدة 30 يومًا. إذا رفض Claude طلبًا، فقد يجيب نموذج بديل.

## البدء

تحتاج إلى ‎.NET 11 SDK وGit وClaude Code (أو إضافته في Visual Studio Code) مع تسجيل الدخول إلى حسابك.

هذه الأوامر هي نفسها على Windows وLinux وmacOS:

<div dir="ltr">

```
git clone https://github.com/ossvaultdev/GBNEWS.git
cd GBNEWS
dotnet run --project MCPSoftMaker/src/MCPSoftMaker
```

</div>

على Windows، لتثبيت البرنامج مع أيقونة على سطح المكتب:

<div dir="ltr">

```
powershell -ExecutionPolicy Bypass -File MCPSoftMaker/install.ps1
```

</div>

على Linux وmacOS وأنظمة Unix الأخرى، لتثبيته مع أيقونة بين التطبيقات:

<div dir="ltr">

```
./MCPSoftMaker/install.sh
```

</div>

## الاستخدام من Claude Code

في هذا المستودع، يعرّف الملف `.mcp.json` الخادم `softmaker`. ابنِه مرة واحدة، وأعد تشغيل Claude Code، ووافق على الخادم، ثم اكتب `/softmaker`:

<div dir="ltr">

```
dotnet build MCPSoftMaker/src/MCPSoftMaker -c Release
```

</div>

لاستخدامه من أي مجلد، ثبّته بالأمر `install.ps1 -ClaudeCode` على Windows، أو `install.sh --claude-code` على Linux وmacOS.

يستطيع Claude فتح الواجهة واستيراد مثال وإنشاء المشاريع ونسخها وتصديرها، وإضافة شاشات وعناصر تحكم وروابط ومصادر بيانات ودوال وشاشات جاهزة ونماذج ووكلاء وخادم REST وأدوات Claude Code، وقراءة تصميم، ومعالجة الطلبات المحفوظة بواسطة **LEAVE FOR CLAUDE CODE**. وتعرض الواجهة المفتوحة تغييراته خلال ثانيتين.

## ما يمكن أن يفعله Claude Code

يشغّل **GENERATE** أداة Claude Code في مجلد المشروع، بحسابك وحدود استخدامه. يمكنه تعديل الملفات وتشغيل أوامر البناء والاختبار والحزم الخاصة باللغة. وتُرفض الأوامر الأخرى. راجع الشيفرة قبل نشرها.

## الحدود

- تبني GitHub Actions برنامج MCPSoftMaker وتثبّته وتختبره على Windows وLinux ‏(Ubuntu) وmacOS. وعلى macOS تُشغَّل جميع الاختبارات ما عدا الاختبار الذي يتحقق من أن التخطيط نفسه في كل اللغات، لأنه يعتمد على قياس النص في النظام. ولم يستخدم أحد نافذته يدويًا بعد على Linux وmacOS. ويحتاج أي نظام Unix آخر، مثل FreeBSD، إلى إصدار ‎.NET 11 خاص به، ولم يُجرَّب.
- على Linux وmacOS، يُنهي **STOP** البرنامج المعتمد ذا النافذة فورًا، دون السؤال عن الحفظ.
- اختُبر RUN وFINALIZE مع مشاريع C#‎ وPython وRust. أما أوامر Node.js وJava فلم تُجرَّب من RUN. ولا يمكن اعتماد تطبيق مخصص للهاتف.
- لم تُختبر البرامج التي يكتبها Claude Code انطلاقًا من التصاميم الـ33.
- يحتوي المشروع المستورد على شيفرة ربما كتبها شخص آخر: لا تشغّله إلا إذا كنت تثق بمؤلفه.
- يجب أن يكون مستودع GitHub موجودًا مسبقًا: لا ينشئه MCPSoftMaker.
- لا يُفرض حل تعارض المزامنة أبدًا: تُلغى المزامنة ويجب حل التعارض في محرر.
- لا يُعاد قراءة التصميم من الشيفرة المصدرية. والتغييرات التي تُجرى في الشيفرة لا تظهر في الواجهة.
- بُنيت أو اختُبرت مشاريع C#‎ وDjango وFlask وFastAPI وReact وExpress وSwing وSpring Boot، وكذلك Tkinter وPySide6 وElectron ونسخة سطح المكتب من Avalonia للجوال وPWA وExpo ومشاريع Rust. ولم تُشغَّل بعد نافذة Kivy ومشروع Android Java.
- لم تُشغَّل بعد ملفات Dockerfile ولا مسارات عمل GitHub Actions.
- لم يُثبَّت أي تطبيق على هاتف بعد. تُترجم شيفرة Android وiPhone وMAUI للجوال بنجاح، لكن حزم التثبيت لم تُنشأ.
- بُني ‎.NET MAUI للحاسوب وشُغّل على Windows، وليس على Mac.
- اختُبر الوكلاء مع خوادم Claude وOllama مُحاكاة، وليس مع الخدمات الحقيقية.
- النموذج الصغير المدرَّب يقلّد أسلوب نصوصك: لا يعرف أي حقائق. وتُستخدم النماذج متعددة الوسائط عبر Ollama، ولا تُنشأ.
- التوقع ليس نصيحة مالية.
- لا يستجيب خادم REST إلا للحاسوب المحلي وليس فيه تسجيل دخول. أضف تسجيل دخول مع HTTPS قبل نشره.
- توصف قواعد بيانات الخوادم في التصميم، ويكتب Claude Code الاتصال بها.

## التخزين والأمان

تُحفظ مساحات العمل في `softmaker.db` ‏(SQLite) داخل مجلد البيانات:

| النظام | مجلد البيانات |
| --- | --- |
| Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Linux وأنظمة Unix الأخرى | `~/.local/share/MCPSoftMaker` |
| macOS | `~/Library/Application Support/MCPSoftMaker` |

عيّن `MCPSOFTMAKER_DB` لاستخدام ملف آخر. وتوجد برامج C#‎ وRust المعتمدة في مجلد `apps` بجانبه. لا تكتب أبدًا كلمة مرور في طلب أو في مصدر بيانات: كلاهما غير مشفّر. ويُكتب التصميم أيضًا في `.softmaker/DESIGN.md` داخل المشروع، لذلك يُرسل إلى مستودع GitHub الخاص به.

## البنية

- `src/MCPSoftMaker.Core`: البيانات الوصفية وملفات المشاريع والحزم والتشغيل والتطبيقات والنماذج والوكلاء والمالية وGit والمحررات وClaude Code. يحتوي `Portable` و`Templates` على الشيفرة التي تُنسخ إلى المشاريع.
- `src/MCPSoftMaker`: واجهة Avalonia، وخادم MCP مع `--mcp`.
- `Examples`: مجلد لكل مثال، يُنسخ بجانب البرنامج.
- `Documents`: المستندات بعشر لغات، مجلد لكل ترجمة. يكتب `python build.py` ملفات PDF الخاصة بها.
- `tests/MCPSoftMaker.Tests`: النواة والحزم والواجهة (فأرة مُحاكاة) وخادم MCP والشيفرة المولّدة والأمثلة. يعيد `Screenshots.cs` رسم صور الأدلة.

<div dir="ltr">

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

</div>

تبني `GeneratedCodeTests` و`ExampleRunTests` مشاريع حقيقية وتشغّلها، وتستغرق عدة دقائق. وتحتاج الثانية إلى Python 3، وإلى Rust لأمثلته. وتشغّل GitHub Actions كل الاختبارات على Windows وLinux وmacOS. للاختبارات السريعة فقط، أضف `--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"`.

</div>
