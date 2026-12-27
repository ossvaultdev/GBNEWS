<div dir="rtl">

# MCPSoftMaker: دليل التثبيت

[English](../Installation.md) | [Français](../fr/Installation.md) | [Deutsch](../de/Installation.md) | [Italiano](../it/Installation.md) | [Español](../es/Installation.md) | [Português](../pt/Installation.md) | [中文](../zh/Installation.md) | [日本語](../ja/Installation.md) | **العربية** | [Русский](../ru/Installation.md) | [हिन्दी](../hi/Installation.md)

> الواجهة الإنجليزية والمستندات الإنجليزية هي المرجع: كتب Claude الترجمات ولم يراجعها متحدثون أصليون.

MCPSoftMaker برنامج بنافذة وخادم MCP لأداة Claude. بعد تثبيته، يستطيع Claude Code إنشاء تصاميمك وتعديلها بأدواته. برنامج واحد يثبّت كل شيء: لا حاجة إلى .NET ولا إلى صلاحيات المسؤول.

**نسخة تجريبية.** تحتوي برامج التثبيت هذه على النسخة التجريبية من MCPSoftMaker: كل الوظائف لمدة 10 دقائق. ثم تنتظر 10 دقائق قبل تشغيلها من جديد. تستمر الدقائق العشر عند إغلاق النافذة، ويشاركها خادم MCP. مشاريعك محفوظة، والبرامج التي تصنعها ليس لها حد زمني.

## 1. تنزيل برنامج التثبيت

| النظام | برنامج التثبيت |
| --- | --- |
| Windows 10 أو 11، ‏64 بت | [WINDOWS/MCPSoftMakerDemoSetup.exe](../../Installation/WINDOWS/MCPSoftMakerDemoSetup.exe) |
| Linux مع سطح مكتب رسومي، 64 بت (x64) | [LINUX/MCPSoftMakerDemoSetup](../../Installation/LINUX/MCPSoftMakerDemoSetup) |
| macOS، شريحة Apple ‏(M1 أو أحدث) | [MACOS/MCPSoftMakerDemoSetup-AppleSilicon](../../Installation/MACOS/MCPSoftMakerDemoSetup-AppleSilicon) |
| macOS، معالج Intel | [MACOS/MCPSoftMakerDemoSetup-Intel](../../Installation/MACOS/MCPSoftMakerDemoSetup-Intel) |

في صفحة الملف، انقر على **Download raw file**.

للتحقق من الملف، قارن قيمة SHA-256 الخاصة به بالقيمة الموجودة في [SHA256SUMS](../../Installation/SHA256SUMS).

## 2. تشغيل برنامج التثبيت

### Windows

انقر نقرًا مزدوجًا على `MCPSoftMakerDemoSetup.exe`. برنامج التثبيت غير موقّع: إذا أظهر Windows تحذيرًا أزرق، فانقر على **مزيد من المعلومات** ثم على **التشغيل على أي حال**.

### Linux

في الطرفية، داخل مجلد التنزيل:

<div dir="ltr">

```
chmod +x MCPSoftMakerDemoSetup
./MCPSoftMakerDemoSetup
```

</div>

إذا لم تُفتح النافذة على Debian أو Ubuntu، فثبّت مكتباتها:

<div dir="ltr">

```
sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev
```

</div>

### macOS

في الطرفية، داخل مجلد التنزيل. الأمر الثاني ضروري لأن Apple لم تتحقق من برنامج التثبيت. على جهاز Mac بمعالج Intel، استبدل `AppleSilicon` بـ `Intel`.

<div dir="ltr">

```
chmod +x MCPSoftMakerDemoSetup-AppleSilicon
xattr -d com.apple.quarantine MCPSoftMakerDemoSetup-AppleSilicon
./MCPSoftMakerDemoSetup-AppleSilicon
```

</div>

## 3. اتباع الخطوات

1. اختر لغتك من الأعلى.
2. انقر على **تثبيت**.
3. اقرأ الإشعار القانوني واقبله، ثم انقر على **التالي**.
4. اترك **Claude Code** محددًا لإضافة خادم MCP. يمكنك أيضًا إضافة **Claude Desktop** و**Visual Studio Code** و**Visual Studio**.
5. ألغِ تحديد البرامج التي لا تملكها: من دون Claude Code مثلًا، يُبلغ برنامج التثبيت عن خطأ في النهاية، لكن MCPSoftMaker يكون مثبّتًا.
6. انقر على **تثبيت** في الأسفل، ثم على **إغلاق**.

## 4. استخدامه من Claude

1. أعد تشغيل Claude Code أو البرنامج الآخر الذي اخترته.
2. في الطرفية، يجب أن يعرض `claude mcp list` الخادم `softmaker`.
3. اطلب من Claude: «افتح MCPSoftMaker».

لإضافة خادم MCP إلى Claude Code لاحقًا، من دون برنامج التثبيت:

<div dir="ltr">

```
# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker Demo\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker-demo/MCPSoftMaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker Demo.app"/Contents/MacOS/MCPSoftMaker --mcp
```

</div>

## 5. التحديث أو الإصلاح أو إلغاء التثبيت

للتحديث، أغلق MCPSoftMaker وجلسات Claude Code التي تستخدمه، ونزّل برنامج التثبيت الجديد، ثم انقر على **إصلاح**. الزر نفسه يصلح التثبيت التالف.

لإزالة MCPSoftMaker، شغّل برنامج التثبيت وانقر على **إلغاء التثبيت**. وهو يزيل أيضًا خادم MCP من Claude ومن المحررات.

تبقى مشاريعك وقائمتها محفوظة في كل الحالات.

فُتح برنامج التثبيت الخاص بنظام Windows وفُحص محتواه. أما برنامجا التثبيت لنظامي Linux وmacOS فلم يُجرّبا بعد على حاسوب حقيقي.

</div>
