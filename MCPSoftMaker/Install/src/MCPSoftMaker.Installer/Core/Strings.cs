using System.Collections.Generic;
using System.ComponentModel;

namespace MCPSoftMaker.Installer.Core;

/// <summary>One of the eleven languages of MCPSoftMaker, chosen at the top right of the wizard.</summary>
public sealed record Language(string Code, string Name, bool RightToLeft = false);

/// <summary>Every text of the wizard, in the eleven languages of MCPSoftMaker. The English text is the key.</summary>
public sealed class Strings : INotifyPropertyChanged
{
    public static readonly IReadOnlyList<Language> Languages =
    [
        new("en", "English"), new("fr", "Français"), new("de", "Deutsch"), new("it", "Italiano"),
        new("es", "Español"), new("pt", "Português"), new("zh", "中文"), new("ja", "日本語"),
        new("ar", "العربية", RightToLeft: true), new("ru", "Русский"), new("hi", "हिन्दी")
    ];

    // Language order of every row below.
    private static readonly string[] Order = ["en", "fr", "de", "it", "es", "pt", "zh", "ja", "ar", "ru", "hi"];

    private static readonly Dictionary<string, string[]> Table = new()
    {
        ["MCPSoftMaker Setup"] = ["MCPSoftMaker Setup", "Installation de MCPSoftMaker", "MCPSoftMaker-Einrichtung", "Installazione di MCPSoftMaker", "Instalación de MCPSoftMaker", "Instalação do MCPSoftMaker", "MCPSoftMaker 安装", "MCPSoftMaker セットアップ", "إعداد MCPSoftMaker", "Установка MCPSoftMaker", "MCPSoftMaker सेटअप"],
        ["Design programs and have Claude Code write them."] = ["Design programs and have Claude Code write them.", "Concevez des programmes et laissez Claude Code les écrire.", "Entwerfen Sie Programme und lassen Sie sie von Claude Code schreiben.", "Progetta programmi e lascia che Claude Code li scriva.", "Diseña programas y deja que Claude Code los escriba.", "Desenhe programas e deixe o Claude Code escrevê-los.", "设计程序，让 Claude Code 为你编写。", "プログラムを設計し、Claude Code に書かせましょう。", "صمّم البرامج ودَع Claude Code يكتبها.", "Проектируйте программы, а Claude Code напишет их.", "प्रोग्राम डिज़ाइन करें और Claude Code से उन्हें लिखवाएँ."],
        ["What would you like to do?"] = ["What would you like to do?", "Que voulez-vous faire ?", "Was möchten Sie tun?", "Cosa vuoi fare?", "¿Qué deseas hacer?", "O que deseja fazer?", "你想做什么？", "何をしますか？", "ماذا تريد أن تفعل؟", "Что вы хотите сделать?", "आप क्या करना चाहते हैं?"],
        ["Install"] = ["Install", "Installer", "Installieren", "Installa", "Instalar", "Instalar", "安装", "インストール", "تثبيت", "Установить", "स्थापित करें"],
        ["Repair"] = ["Repair", "Réparer", "Reparieren", "Ripara", "Reparar", "Reparar", "修复", "修復", "إصلاح", "Восстановить", "मरम्मत"],
        ["Uninstall"] = ["Uninstall", "Désinstaller", "Deinstallieren", "Disinstalla", "Desinstalar", "Desinstalar", "卸载", "アンインストール", "إلغاء التثبيت", "Удалить", "अनइंस्टॉल"],
        ["Install MCPSoftMaker on this computer."] = ["Install MCPSoftMaker on this computer.", "Installer MCPSoftMaker sur cet ordinateur.", "MCPSoftMaker auf diesem Computer installieren.", "Installa MCPSoftMaker su questo computer.", "Instalar MCPSoftMaker en este equipo.", "Instalar o MCPSoftMaker neste computador.", "在此电脑上安装 MCPSoftMaker。", "このパソコンに MCPSoftMaker をインストールします。", "ثبّت MCPSoftMaker على هذا الحاسوب.", "Установить MCPSoftMaker на этот компьютер.", "इस कंप्यूटर पर MCPSoftMaker स्थापित करें."],
        ["Reinstall the files over the current installation."] = ["Reinstall the files over the current installation.", "Réinstaller les fichiers par-dessus l'installation actuelle.", "Die Dateien über die aktuelle Installation neu installieren.", "Reinstalla i file sopra l'installazione attuale.", "Reinstalar los archivos sobre la instalación actual.", "Reinstalar os ficheiros sobre a instalação atual.", "在当前安装之上重新安装文件。", "現在のインストールにファイルを再インストールします。", "أعد تثبيت الملفات فوق التثبيت الحالي.", "Переустановить файлы поверх текущей установки.", "वर्तमान स्थापना के ऊपर फ़ाइलें पुनः स्थापित करें."],
        ["Remove MCPSoftMaker and its shortcuts from this computer."] = ["Remove MCPSoftMaker and its shortcuts from this computer.", "Retirer MCPSoftMaker et ses raccourcis de cet ordinateur.", "MCPSoftMaker und seine Verknüpfungen von diesem Computer entfernen.", "Rimuovi MCPSoftMaker e i suoi collegamenti da questo computer.", "Quitar MCPSoftMaker y sus accesos directos de este equipo.", "Remover o MCPSoftMaker e os seus atalhos deste computador.", "从此电脑移除 MCPSoftMaker 及其快捷方式。", "このパソコンから MCPSoftMaker とそのショートカットを削除します。", "أزل MCPSoftMaker واختصاراته من هذا الحاسوب.", "Удалить MCPSoftMaker и его ярлыки с этого компьютера.", "इस कंप्यूटर से MCPSoftMaker और उसके शॉर्टकट हटाएँ."],
        ["Install location"] = ["Install location", "Dossier d'installation", "Installationsort", "Percorso di installazione", "Ubicación de instalación", "Local de instalação", "安装位置", "インストール先", "موقع التثبيت", "Папка установки", "स्थापना स्थान"],
        ["Create a desktop shortcut"] = ["Create a desktop shortcut", "Créer un raccourci sur le bureau", "Verknüpfung auf dem Desktop erstellen", "Crea un collegamento sul desktop", "Crear un acceso directo en el escritorio", "Criar um atalho no ambiente de trabalho", "创建桌面快捷方式", "デスクトップにショートカットを作成", "إنشاء اختصار على سطح المكتب", "Создать ярлык на рабочем столе", "डेस्कटॉप शॉर्टकट बनाएँ"],
        ["Add the MCPSoftMaker tools to:"] = ["Add the MCPSoftMaker tools to:", "Ajouter les outils MCPSoftMaker à :", "Die MCPSoftMaker-Werkzeuge hinzufügen zu:", "Aggiungi gli strumenti di MCPSoftMaker a:", "Añadir las herramientas de MCPSoftMaker a:", "Adicionar as ferramentas do MCPSoftMaker a:", "将 MCPSoftMaker 工具添加到：", "MCPSoftMaker のツールを次に追加：", "أضف أدوات MCPSoftMaker إلى:", "Добавить инструменты MCPSoftMaker в:", "MCPSoftMaker उपकरण इनमें जोड़ें:"],
        ["Claude Code"] = ["Claude Code", "Claude Code", "Claude Code", "Claude Code", "Claude Code", "Claude Code", "Claude Code", "Claude Code", "Claude Code", "Claude Code", "Claude Code"],
        ["Claude Desktop"] = ["Claude Desktop", "Claude Desktop", "Claude Desktop", "Claude Desktop", "Claude Desktop", "Claude Desktop", "Claude Desktop", "Claude Desktop", "Claude Desktop", "Claude Desktop", "Claude Desktop"],
        ["Visual Studio Code"] = ["Visual Studio Code", "Visual Studio Code", "Visual Studio Code", "Visual Studio Code", "Visual Studio Code", "Visual Studio Code", "Visual Studio Code", "Visual Studio Code", "Visual Studio Code", "Visual Studio Code", "Visual Studio Code"],
        ["Visual Studio"] = ["Visual Studio", "Visual Studio", "Visual Studio", "Visual Studio", "Visual Studio", "Visual Studio", "Visual Studio", "Visual Studio", "Visual Studio", "Visual Studio", "Visual Studio"],
        ["Back"] = ["Back", "Précédent", "Zurück", "Indietro", "Atrás", "Anterior", "上一步", "戻る", "رجوع", "Назад", "पीछे"],
        ["Next"] = ["Next", "Suivant", "Weiter", "Avanti", "Siguiente", "Seguinte", "下一步", "次へ", "التالي", "Далее", "आगे"],
        ["Cancel"] = ["Cancel", "Annuler", "Abbrechen", "Annulla", "Cancelar", "Cancelar", "取消", "キャンセル", "إلغاء", "Отмена", "रद्द करें"],
        ["Close"] = ["Close", "Fermer", "Schließen", "Chiudi", "Cerrar", "Fechar", "关闭", "閉じる", "إغلاق", "Закрыть", "बंद करें"],
        ["Working..."] = ["Working...", "Travail en cours...", "Vorgang läuft...", "In corso...", "Trabajando...", "A processar...", "正在处理...", "処理中...", "جارٍ العمل...", "Выполняется...", "कार्य जारी है..."],
        ["MCPSoftMaker is installed."] = ["MCPSoftMaker is installed.", "MCPSoftMaker est installé.", "MCPSoftMaker ist installiert.", "MCPSoftMaker è installato.", "MCPSoftMaker está instalado.", "O MCPSoftMaker está instalado.", "MCPSoftMaker 已安装。", "MCPSoftMaker をインストールしました。", "تم تثبيت MCPSoftMaker.", "MCPSoftMaker установлен.", "MCPSoftMaker स्थापित हो गया."],
        ["MCPSoftMaker was repaired."] = ["MCPSoftMaker was repaired.", "MCPSoftMaker a été réparé.", "MCPSoftMaker wurde repariert.", "MCPSoftMaker è stato riparato.", "MCPSoftMaker se ha reparado.", "O MCPSoftMaker foi reparado.", "MCPSoftMaker 已修复。", "MCPSoftMaker を修復しました。", "تم إصلاح MCPSoftMaker.", "MCPSoftMaker восстановлен.", "MCPSoftMaker की मरम्मत हो गई।"],
        ["MCPSoftMaker was removed."] = ["MCPSoftMaker was removed.", "MCPSoftMaker a été désinstallé.", "MCPSoftMaker wurde entfernt.", "MCPSoftMaker è stato rimosso.", "MCPSoftMaker se ha desinstalado.", "O MCPSoftMaker foi removido.", "MCPSoftMaker 已卸载。", "MCPSoftMaker を削除しました。", "تمت إزالة MCPSoftMaker.", "MCPSoftMaker удалён.", "MCPSoftMaker हटा दिया गया।"],
        ["Something went wrong:"] = ["Something went wrong:", "Un problème est survenu :", "Etwas ist schiefgelaufen:", "Qualcosa è andato storto:", "Algo salió mal:", "Algo correu mal:", "出现了问题：", "問題が発生しました：", "حدث خطأ ما:", "Что-то пошло не так:", "कुछ गड़बड़ हो गई:"],
        ["The payload was not found next to this installer."] = ["The payload was not found next to this installer.", "Le contenu à installer est introuvable à côté de cet installateur.", "Die zu installierenden Dateien wurden neben diesem Installationsprogramm nicht gefunden.", "I file da installare non sono stati trovati accanto a questo programma di installazione.", "No se encontró el contenido a instalar junto a este instalador.", "O conteúdo a instalar não foi encontrado junto a este instalador.", "未在此安装程序旁找到要安装的内容。", "インストールする内容がこのインストーラーの隣に見つかりませんでした。", "لم يُعثر على المحتوى المراد تثبيته بجانب هذا المثبِّت.", "Содержимое для установки не найдено рядом с установщиком.", "इस इंस्टॉलर के पास स्थापित करने की सामग्री नहीं मिली।"],
        ["Close MCPSoftMaker and the Claude Code sessions that use it, then try again."] = ["Close MCPSoftMaker and the Claude Code sessions that use it, then try again.", "Fermez MCPSoftMaker et les sessions Claude Code qui l'utilisent, puis réessayez.", "Schließen Sie MCPSoftMaker und die Claude-Code-Sitzungen, die es nutzen, und versuchen Sie es erneut.", "Chiudi MCPSoftMaker e le sessioni di Claude Code che lo usano, poi riprova.", "Cierra MCPSoftMaker y las sesiones de Claude Code que lo usan, y vuelve a intentarlo.", "Feche o MCPSoftMaker e as sessões do Claude Code que o usam e tente novamente.", "请关闭 MCPSoftMaker 以及使用它的 Claude Code 会话，然后重试。", "MCPSoftMaker とそれを使う Claude Code のセッションを閉じてから、もう一度お試しください。", "أغلق MCPSoftMaker وجلسات Claude Code التي تستخدمه ثم حاول مجدداً.", "Закройте MCPSoftMaker и сессии Claude Code, которые его используют, затем повторите.", "MCPSoftMaker और उसका उपयोग करने वाली Claude Code सत्रों को बंद करें, फिर पुनः प्रयास करें।"],
        ["MCPSoftMaker is not installed yet."] = ["MCPSoftMaker is not installed yet.", "MCPSoftMaker n'est pas encore installé.", "MCPSoftMaker ist noch nicht installiert.", "MCPSoftMaker non è ancora installato.", "MCPSoftMaker aún no está instalado.", "O MCPSoftMaker ainda não está instalado.", "MCPSoftMaker 尚未安装。", "MCPSoftMaker はまだインストールされていません。", "MCPSoftMaker غير مثبَّت بعد.", "MCPSoftMaker ещё не установлен.", "MCPSoftMaker अभी स्थापित नहीं है।"],
        ["Welcome"] = ["Welcome", "Bienvenue", "Willkommen", "Benvenuto", "Bienvenido", "Bem-vindo", "欢迎", "ようこそ", "مرحباً", "Добро пожаловать", "स्वागत है"],
        ["Legal notice"] = ["Legal notice", "Mentions légales", "Rechtlicher Hinweis", "Note legali", "Aviso legal", "Aviso legal", "法律声明", "法的通知", "إشعار قانوني", "Правовая информация", "कानूनी सूचना"],
        ["Before you use MCPSoftMaker"] = ["Before you use MCPSoftMaker", "Avant d'utiliser MCPSoftMaker", "Bevor Sie MCPSoftMaker verwenden", "Prima di usare MCPSoftMaker", "Antes de usar MCPSoftMaker", "Antes de usar o MCPSoftMaker", "在使用 MCPSoftMaker 之前", "MCPSoftMaker を使用する前に", "قبل استخدام MCPSoftMaker", "Перед использованием MCPSoftMaker", "MCPSoftMaker का उपयोग करने से पहले"],
        ["MCPSoftMaker is provided \"as is\", without warranty of any kind."] = ["MCPSoftMaker is provided \"as is\", without warranty of any kind.", "MCPSoftMaker est fourni « en l'état », sans aucune garantie.", "MCPSoftMaker wird „wie besehen\" bereitgestellt, ohne jegliche Gewährleistung.", "MCPSoftMaker è fornito \"così com'è\", senza alcuna garanzia.", "MCPSoftMaker se ofrece \"tal cual\", sin garantía de ningún tipo.", "O MCPSoftMaker é fornecido \"tal como está\", sem qualquer garantia.", "MCPSoftMaker 按“原样”提供，不含任何担保。", "MCPSoftMaker は「現状のまま」提供され、いかなる保証もありません。", "يُقدَّم MCPSoftMaker \"كما هو\" دون أي ضمان من أي نوع.", "MCPSoftMaker предоставляется «как есть», без каких-либо гарантий.", "MCPSoftMaker \"जैसा है\" के आधार पर, किसी भी प्रकार की वारंटी के बिना प्रदान किया जाता है."],
        ["To the fullest extent permitted by law, the author declines all responsibility for any damage, data loss or lost profit arising from the use of this software or the code it produces."] = ["To the fullest extent permitted by law, the author declines all responsibility for any damage, data loss or lost profit arising from the use of this software or the code it produces.", "Dans toute la mesure permise par la loi, l'auteur décline toute responsabilité pour tout dommage, perte de données ou perte de profit résultant de l'utilisation de ce logiciel ou du code qu'il produit.", "Im größtmöglichen gesetzlich zulässigen Umfang lehnt der Autor jede Verantwortung für Schäden, Datenverlust oder entgangenen Gewinn ab, die aus der Nutzung dieser Software oder des von ihr erzeugten Codes entstehen.", "Nella misura massima consentita dalla legge, l'autore declina ogni responsabilità per qualsiasi danno, perdita di dati o mancato guadagno derivante dall'uso di questo software o del codice che produce.", "En la máxima medida permitida por la ley, el autor declina toda responsabilidad por cualquier daño, pérdida de datos o lucro cesante derivado del uso de este software o del código que produce.", "Na máxima medida permitida por lei, o autor declina toda a responsabilidade por qualquer dano, perda de dados ou lucro cessante resultante do uso deste software ou do código que produz.", "在法律允许的最大范围内，作者对因使用本软件或其生成的代码而产生的任何损害、数据丢失或利润损失不承担任何责任。", "法律で認められる最大限の範囲で、作者は本ソフトウェアまたはそれが生成するコードの使用から生じる損害、データ損失、逸失利益について一切の責任を負いません。", "إلى أقصى حدّ يسمح به القانون، يُخلي المؤلف مسؤوليته عن أي ضرر أو فقدان بيانات أو خسارة أرباح ناتجة عن استخدام هذا البرنامج أو الشيفرة التي يُنتجها.", "В максимально допустимой законом степени автор снимает с себя всю ответственность за любой ущерб, потерю данных или упущенную выгоду, возникшие из-за использования этой программы или создаваемого ею кода.", "कानून द्वारा अनुमत अधिकतम सीमा तक, लेखक इस सॉफ़्टवेयर या इसके द्वारा उत्पन्न कोड के उपयोग से होने वाली किसी भी क्षति, डेटा हानि या लाभ हानि के लिए समस्त ज़िम्मेदारी अस्वीकार करता है."],
        ["MCPSoftMaker is proprietary software. The code you generate with it belongs to you and is your responsibility."] = ["MCPSoftMaker is proprietary software. The code you generate with it belongs to you and is your responsibility.", "MCPSoftMaker est un logiciel propriétaire. Le code que vous générez avec lui vous appartient et relève de votre responsabilité.", "MCPSoftMaker ist proprietäre Software. Der damit erzeugte Code gehört Ihnen und liegt in Ihrer Verantwortung.", "MCPSoftMaker è software proprietario. Il codice che generi con esso ti appartiene ed è sotto la tua responsabilità.", "MCPSoftMaker es software propietario. El código que generas con él te pertenece y es tu responsabilidad.", "O MCPSoftMaker é software proprietário. O código que gera com ele pertence-lhe e é da sua responsabilidade.", "MCPSoftMaker 是专有软件。你用它生成的代码归你所有，并由你负责。", "MCPSoftMaker はプロプライエタリソフトウェアです。これで生成したコードはあなたに帰属し、あなたの責任となります。", "MCPSoftMaker برنامج مملوك. الشيفرة التي تُنشئها به ملك لك وعلى مسؤوليتك.", "MCPSoftMaker — проприетарное программное обеспечение. Создаваемый вами код принадлежит вам и находится под вашей ответственностью.", "MCPSoftMaker एक स्वामित्व सॉफ़्टवेयर है. इससे आपके द्वारा उत्पन्न कोड आपका है और आपकी ज़िम्मेदारी है."],
        ["I have read and accept the notice above."] = ["I have read and accept the notice above.", "J'ai lu et j'accepte l'avis ci-dessus.", "Ich habe den obigen Hinweis gelesen und akzeptiere ihn.", "Ho letto e accetto l'avviso qui sopra.", "He leído y acepto el aviso anterior.", "Li e aceito o aviso acima.", "我已阅读并接受以上声明。", "上記の通知を読み、同意します。", "لقد قرأت الإشعار أعلاه وأوافق عليه.", "Я прочитал(а) и принимаю уведомление выше.", "मैंने ऊपर दी गई सूचना पढ़ ली है और स्वीकार करता/करती हूँ."]
    };

    public static int IndexOf(string code)
    {
        for (var i = 0; i < Order.Length; i++) if (Order[i] == code) return i;
        return 0;
    }

    private int _index;

    /// <summary>Changes the language of the whole wizard.</summary>
    public Language Current
    {
        get => Languages[_index];
        set
        {
            var index = IndexOf(value.Code);
            if (index == _index) return;
            _index = index;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        }
    }

    public bool RightToLeft => Current.RightToLeft;

    /// <summary>The text in the chosen language, or the English key when a translation is missing.</summary>
    public string this[string english] =>
        Table.TryGetValue(english, out var row) && _index < row.Length && row[_index].Length > 0 ? row[_index] : english;

    public event PropertyChangedEventHandler? PropertyChanged;
}
