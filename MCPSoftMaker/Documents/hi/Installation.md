# MCPSoftMaker: इंस्टॉलेशन गाइड

[English](../Installation.md) | [Français](../fr/Installation.md) | [Deutsch](../de/Installation.md) | [Italiano](../it/Installation.md) | [Español](../es/Installation.md) | [Português](../pt/Installation.md) | [中文](../zh/Installation.md) | [日本語](../ja/Installation.md) | [العربية](../ar/Installation.md) | [Русский](../ru/Installation.md) | **हिन्दी**

> अंग्रेज़ी इंटरफ़ेस और अंग्रेज़ी दस्तावेज़ संदर्भ हैं: अनुवाद Claude द्वारा लिखे गए थे और मूल-भाषियों द्वारा जाँचे नहीं गए हैं.

MCPSoftMaker विंडो वाला एक प्रोग्राम और Claude के लिए एक MCP सर्वर है. इंस्टॉल होने के बाद, Claude Code इसके टूल से आपके डिज़ाइन बना और बदल सकता है. एक ही प्रोग्राम सब कुछ इंस्टॉल करता है: न .NET की आवश्यकता है, न प्रशासक अधिकारों की.

**डेमो और लाइसेंस कुंजी।** इन इंस्टॉलर में MCPSoftMaker का सामान्य संस्करण है। लाइसेंस कुंजी के बिना यह एक डेमो है: 10 मिनट के लिए सभी सुविधाएँ। फिर दोबारा चलाने से पहले 10 मिनट रुकना होता है। विंडो बंद होने पर भी 10 मिनट चलते रहते हैं, और MCP सर्वर भी यही समय साझा करता है। आपके प्रोजेक्ट सहेजे जाते हैं, और आपके बनाए प्रोग्रामों पर कोई समय सीमा नहीं है। शुरू में लाइसेंस कुंजी दर्ज करने पर कोई समय सीमा नहीं रहती। यदि आपके पास पुराना प्रोग्राम “MCPSoftMaker Demo” है, तो उसे अनइंस्टॉल करें: आपके प्रोजेक्ट बने रहते हैं।

## 1. इंस्टॉलर डाउनलोड करें

| सिस्टम | इंस्टॉलर |
| --- | --- |
| Windows 10 या 11, 64-बिट | [WINDOWS/MCPSoftMakerSetup.exe](../../Installation/WINDOWS/MCPSoftMakerSetup.exe) |
| ग्राफ़िकल डेस्कटॉप वाला Linux, 64-बिट (x64) | [LINUX/MCPSoftMakerSetup](../../Installation/LINUX/MCPSoftMakerSetup) |
| macOS, Apple चिप (M1 या नई) | [MACOS/MCPSoftMakerSetup-AppleSilicon](../../Installation/MACOS/MCPSoftMakerSetup-AppleSilicon) |
| macOS, Intel प्रोसेसर | [MACOS/MCPSoftMakerSetup-Intel](../../Installation/MACOS/MCPSoftMakerSetup-Intel) |

फ़ाइल के पेज पर **Download raw file** पर क्लिक करें.

फ़ाइल जाँचने के लिए, इसके SHA-256 की तुलना [SHA256SUMS](../../Installation/SHA256SUMS) में दिए मान से करें.

## 2. इंस्टॉलर शुरू करें

### Windows

`MCPSoftMakerSetup.exe` पर डबल-क्लिक करें. इंस्टॉलर हस्ताक्षरित नहीं है: यदि Windows नीली चेतावनी दिखाए, तो **More info**, फिर **Run anyway** पर क्लिक करें.

### Linux

किसी टर्मिनल में, डाउनलोड के फ़ोल्डर में:

```
chmod +x MCPSoftMakerSetup
./MCPSoftMakerSetup
```

यदि Debian या Ubuntu पर विंडो न खुले, तो इसकी लाइब्रेरी इंस्टॉल करें:

```
sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev
```

### macOS

किसी टर्मिनल में, डाउनलोड के फ़ोल्डर में. दूसरा कमांड आवश्यक है क्योंकि Apple ने इंस्टॉलर की जाँच नहीं की है. Intel Mac पर, `AppleSilicon` की जगह `Intel` लिखें.

```
chmod +x MCPSoftMakerSetup-AppleSilicon
xattr -d com.apple.quarantine MCPSoftMakerSetup-AppleSilicon
./MCPSoftMakerSetup-AppleSilicon
```

## 3. चरणों का पालन करें

1. ऊपर दाईं ओर अपनी भाषा चुनें.
2. **स्थापित करें** पर क्लिक करें.
3. कानूनी सूचना पढ़ें, उसे स्वीकार करें, फिर **आगे** पर क्लिक करें.
4. MCP सर्वर जोड़ने के लिए **Claude Code** को चुना हुआ रहने दें. आप **Claude Desktop**, **Visual Studio Code** और **Visual Studio** भी जोड़ सकते हैं.
5. जो प्रोग्राम आपके पास नहीं हैं, उनका चयन हटाएँ: उदाहरण के लिए, Claude Code के बिना इंस्टॉलर अंत में एक त्रुटि बताता है, लेकिन MCPSoftMaker इंस्टॉल हो जाता है.
6. नीचे **स्थापित करें** पर, फिर **बंद करें** पर क्लिक करें.

## 4. Claude से उपयोग करें

1. Claude Code, या चुना गया दूसरा प्रोग्राम, फिर से शुरू करें.
2. किसी टर्मिनल में, `claude mcp list` को `softmaker` दिखाना चाहिए.
3. Claude से कहें: "MCPSoftMaker खोलो".

बाद में, इंस्टॉलर के बिना, MCP सर्वर को Claude Code में जोड़ने के लिए:

```
# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker/MCPSoftMaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker.app"/Contents/MacOS/MCPSoftMaker --mcp
```

## 5. अपडेट करें, मरम्मत करें या हटाएँ

अपडेट करने के लिए, MCPSoftMaker और इसका उपयोग करने वाले Claude Code सत्र बंद करें, नया इंस्टॉलर डाउनलोड करें और **मरम्मत** पर क्लिक करें. यही बटन खराब इंस्टॉलेशन को भी ठीक करता है.

MCPSoftMaker हटाने के लिए, इंस्टॉलर शुरू करें और **अनइंस्टॉल** पर क्लिक करें. यह Claude और एडिटर से MCP सर्वर भी हटाता है.

हर स्थिति में आपके प्रोजेक्ट और उनकी सूची बनी रहती है.
