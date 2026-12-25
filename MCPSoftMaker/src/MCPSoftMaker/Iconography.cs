using System.Collections.Generic;
using Avalonia.Media;
using MCPSoftMaker.Core;

namespace MCPSoftMaker;

/// <summary>
/// Small hand-drawn vector glyphs for the palette, with no outside package. Each is a path on a 24x24 grid.
/// A kind that has no glyph of its own borrows the one of its group; a label without any match keeps no icon.
/// </summary>
public static class Iconography
{
    // The glyph of each group (the category of a control or a step), used when a kind has none of its own.
    private static readonly Dictionary<string, string> Groups = new()
    {
        ["Display"] = "M4,7 H20 M4,12 H16 M4,17 H19",
        ["Input"] = "M3,8 H21 V16 H3 Z M6,10 V14",
        ["Action"] = "M5,3 L5,19 L9,15 L12,21 L14,20 L11,14 L17,14 Z",
        ["Data"] = "M3,5 H21 V19 H3 Z M3,10 H21 M3,14 H21 M9,5 V19",
        ["Structure"] = "M4,5 H20 V19 H4 Z M4,10 H20 M10,10 V19",
        ["Service"] = "M12,4 A8,8 0 1,0 12.01,4 Z M12,8 V12 L15,14",
        ["AI"] = "M12,3 L13.6,9.2 L20,12 L13.6,14.8 L12,21 L10.4,14.8 L4,12 L10.4,9.2 Z",
        ["Finance"] = "M3,18 L9,11 L13,15 L21,6 M15,6 H21 V12",
        ["Science"] = "M10,3 H14 M11,3 V9 L5,18 A2,2 0 0,0 7,21 H17 A2,2 0 0,0 19,18 L13,9 V3 M8,15 H16",
        ["Administration"] = "M6,4 H18 V20 H6 Z M9,9 H15 M9,13 H15 M9,17 H13",
        ["Video and audio"] = "M9,7 L17,12 L9,17 Z M4,5 H20 V19 H4 Z",
        ["Games"] = "M7,9 H17 A4,4 0 0,1 17,17 L15,14 H9 L7,17 A4,4 0 0,1 7,9 Z M9,12 H12 M10.5,10.5 V13.5",
        ["Mobile"] = "M7,3 H17 V21 H7 Z M10,18 H14",
        ["Security"] = "M7,10 V8 A5,5 0 0,1 17,8 V10 M6,10 H18 V20 H6 Z M12,14 V16.5",
        ["Email"] = "M4,6 H20 V18 H4 Z M4,7 L12,13 L20,7",
        ["General"] = "M12,4 A8,8 0 1,0 12,20 A8,8 0 1,0 12,4 M12,8 V12 H16",
        ["Endpoint"] = "M4,12 H9 M15,12 H20 M9,8 H15 V16 H9 Z",
    };

    // A kind with its own glyph, for the ones a user meets most.
    private static readonly Dictionary<string, string> Kinds = new()
    {
        // Controls.
        ["Label"] = "M4,7 H20 M4,12 H16 M4,17 H19",
        ["Button"] = "M4,8 H20 A2,2 0 0,1 20,16 H4 A2,2 0 0,1 4,8 Z",
        ["TextBox"] = "M3,8 H21 V16 H3 Z M6,10 V14",
        ["PasswordBox"] = "M9,10 A3,3 0 1,0 9,16 A3,3 0 1,0 9,10 M11.5,13 H20 M17,13 V16 M20,13 V16",
        ["TextArea"] = "M3,5 H21 V19 H3 Z M6,9 H18 M6,12 H18 M6,15 H14",
        ["CheckBox"] = "M4,7 H14 V17 H4 Z M6,12 L9,15 L13,9 M17,9 H21",
        ["RadioButton"] = "M4,12 A7,7 0 1,0 18,12 A7,7 0 1,0 4,12 M9,12 A2.5,2.5 0 1,0 14,12 A2.5,2.5 0 1,0 9,12",
        ["ComboBox"] = "M3,8 H21 V16 H3 Z M16,11 L18,13 L20,11",
        ["ListBox"] = "M4,6 H20 M4,10 H20 M4,14 H20 M4,18 H20",
        ["DataGrid"] = "M3,5 H21 V19 H3 Z M3,10 H21 M3,14 H21 M9,5 V19 M15,5 V19",
        ["TreeView"] = "M5,5 H12 M5,5 V19 M5,12 H12 M5,19 H12 M15,4 H20 V8 H15 Z M15,10 H20 V14 H15 Z M15,17 H20 V21 H15 Z",
        ["DatePicker"] = "M5,6 H19 V20 H5 Z M5,10 H19 M9,4 V8 M15,4 V8",
        ["Slider"] = "M3,12 H21 M10,12 A2.6,2.6 0 1,0 10.01,12 Z",
        ["ProgressBar"] = "M3,10 H21 V14 H3 Z M3,10 H12 V14 H3 Z",
        ["Image"] = "M4,5 H20 V19 H4 Z M8,13 L11,16 L14,12 L20,18 M8.5,9.5 A1.5,1.5 0 1,0 8.51,9.5",
        ["Chart"] = "M4,4 V20 H20 M8,20 V13 M12,20 V8 M16,20 V15",
        ["TextViewer"] = "M5,4 H19 V20 H5 Z M8,8 H16 M8,12 H16 M8,16 H13",
        ["Panel"] = "M4,5 H20 V19 H4 Z",
        ["Tabs"] = "M4,8 H10 V5 H16 V8 H20 M4,8 V19 H20",
        ["FileViewer"] = "M7,3 H14 L17,6 V21 H7 Z M14,3 V6 H17",
        ["Menu"] = "M4,7 H20 M4,12 H20 M4,17 H20",
        ["StatusBar"] = "M3,15 H21 V19 H3 Z M5,17 H10",
        ["Link"] = "M9,15 L15,9 M8.5,11 A3,3 0 0,0 8.5,17 L11,14.5 M15.5,9.5 A3,3 0 0,0 15.5,7 L13,9.5",
        ["FileDialog"] = "M4,7 H10 L12,9 H20 V19 H4 Z",
        ["Scheduler"] = "M12,4 A8,8 0 1,0 12.01,4 Z M12,8 V12 L15,14",
        ["WebRequest"] = "M12,4 A8,8 0 1,0 12,20 A8,8 0 1,0 12,4 M4,12 H20 M12,4 C8.5,7 8.5,17 12,20 C15.5,17 15.5,7 12,4",
        ["AiModel"] = "M12,3 L13.6,9.2 L20,12 L13.6,14.8 L12,21 L10.4,14.8 L4,12 L10.4,9.2 Z",
        ["AiChat"] = "M4,6 H20 V16 H10 L6,20 V16 H4 Z M8,11 H16 M8,13.5 H13",
        // Steps.
        ["Event"] = "M13,3 L6,13 H11 L10,21 L18,10 H13 Z",
        ["Read value"] = "M3,12 H13 M10,9 L13,12 L10,15 M17,6 V18",
        ["Set value"] = "M21,12 H11 M14,9 L11,12 L14,15 M7,6 V18",
        ["Open screen"] = "M4,5 H20 V19 H4 Z M4,9 H20 M11,13 L14,16 M14,13 L11,16",
        ["Close screen"] = "M6,6 L18,18 M18,6 L6,18",
        ["Read data"] = "M6,6 A6,2.4 0 1,0 18,6 A6,2.4 0 1,0 6,6 V16 A6,2.4 0 0,0 18,16 V6 M6,11 A6,2.4 0 0,0 18,11",
        ["Write data"] = "M6,6 A6,2.4 0 1,0 18,6 V14 M6,6 V14 A6,2.4 0 0,0 14,16 M16,21 L21,16 L19,14 L14,19 Z",
        ["Delete data"] = "M6,7 H18 M9,7 V5 H15 V7 M8,7 V20 H16 V7 M10.5,10 V17 M13.5,10 V17",
        ["Condition"] = "M12,3 L21,12 L12,21 L3,12 Z",
        ["Loop"] = "M7,8 A7,7 0 1,1 5.2,13.5 M7,8 H11 M7,8 V4.5",
        ["Calculate"] = "M6,3 H18 V21 H6 Z M8,6 H16 V9 H8 Z M9,13 H9.5 M12,13 H12.5 M15,13 H15.5 M9,17 H9.5 M12,17 H12.5",
        ["Call API"] = "M8,4 C5,4 7,12 4,12 C7,12 5,20 8,20 M16,4 C19,4 17,12 20,12 C17,12 19,20 16,20",
        ["Ask model"] = "M4,6 H20 V16 H10 L6,20 V16 H4 Z M12,8 L13,11 L16,12 L13,13 L12,15 L11,13 L8,12 L11,11 Z",
        ["Run agent"] = "M12,3 L13.6,9.2 L20,12 L13.6,14.8 L12,21 L10.4,14.8 L4,12 L10.4,9.2 Z",
        ["Show message"] = "M4,6 H20 V16 H10 L6,20 V16 H4 Z",
        ["Instruction"] = "M5,19 L5,15 L16,4 L20,8 L9,19 Z M14,6 L18,10",
        // Security steps.
        ["Encrypt data"] = "M7,10 V8 A5,5 0 0,1 17,8 V10 M6,10 H18 V20 H6 Z M12,14 V16.5",
        ["Decrypt data"] = "M7,10 V8 A5,5 0 0,1 16.5,6 M6,10 H18 V20 H6 Z M12,14 V16.5",
        ["Hash data"] = "M9,4 L7,20 M17,4 L15,20 M4,9 H20 M4,15 H20",
        ["Sign data"] = "M4,16 C8,16 8,9 12,9 C16,9 14,16 20,12 M4,20 H20",
        ["Check signature"] = "M12,3 L19,6 V11 C19,16 16,19 12,21 C8,19 5,16 5,11 V6 Z M9,12 L11,14 L15,10",
        ["Exchange key"] = "M4,9 H20 M17,6 L20,9 L17,12 M20,15 H4 M7,12 L4,15 L7,18",
        ["Key from password"] = "M9,9 A4,4 0 1,0 9,17 A4,4 0 0,0 12.7,14 H20 V17 M17,14 V17",
        ["Start TCP server"] = "M4,5 H20 V10 H4 Z M4,13 H20 V18 H4 Z M7,7.5 H7.5 M7,15.5 H7.5 M11,7.5 H17 M11,15.5 H17",
        ["Connect over TCP"] = "M3,12 H9 M9,9.5 V14.5 H12 V9.5 M12,12 H15 M15,8 H20 V16 H15 Z",
        ["Send over TCP"] = "M4,12 L20,4 L14,20 L11,13 Z",
        ["Receive over TCP"] = "M12,4 V15 M7,10 L12,15 L17,10 M5,20 H19",
        // Email steps.
        ["Open mailbox"] = "M4,9 L12,4 L20,9 M4,9 V19 H20 V9 M4,9 L12,14 L20,9",
        ["Fetch email"] = "M4,6 H20 V15 H4 Z M4,6 L12,11 L20,6 M12,16 V21 M9,18 L12,21 L15,18",
        ["Compose email"] = "M4,6 H20 V12 M4,6 L12,11 L20,6 M4,6 V17 H11 M14,20 L19,15 L21,17 L16,22 H14 Z",
        ["Deliver email"] = "M3,7 H15 V15 H3 Z M3,7 L9,11 L15,7 M17,11 H22 M19,8 L22,11 L19,14",
        ["Parse email"] = "M4,6 H20 V18 H4 Z M4,6 L12,13 L20,6 M8,16 H16",
        ["Filter email"] = "M4,5 H20 L14,12 V19 L10,17 V12 Z",
        ["Start email server"] = "M4,5 H20 V10 H4 Z M4,12 H20 V17 H4 Z M7,7.5 H7.5 M7,14.5 H7.5 M11,7.5 L14,9 L17,7.5",
        ["Receive email"] = "M12,3 V13 M8,9 L12,13 L16,9 M4,15 H20 V20 H4 Z",
        // Screens.
        ["Window"] = "M4,5 H20 V19 H4 Z M4,9 H20 M6.5,7 H7",
        ["MDI container"] = "M4,5 H20 V19 H4 Z M4,9 H20 M9,12 H18 V17 H9 Z",
        ["MDI child"] = "M8,8 H18 V18 H8 Z M8,11 H18",
        ["Workspace"] = "M4,5 H20 V19 H4 Z M4,9 H20 M9,9 V19",
        ["Dialog"] = "M6,7 H18 V17 H6 Z M6,10 H18 M14,13 H16",
        ["Modal"] = "M6,7 H18 V17 H6 Z M6,10 H18 M14,13 H16",
        ["Page"] = "M7,3 H14 L17,6 V21 H7 Z M14,3 V6 H17 M9,11 H15 M9,15 H15",
        ["Layout"] = "M4,4 H20 V20 H4 Z M4,9 H20 M9,9 V20",
        ["Partial"] = "M5,9 H19 V15 H5 Z",
        ["Resource"] = "M4,12 H9 M15,12 H20 M9,8 H15 V16 H9 Z",
        ["Screen"] = "M7,3 H17 V21 H7 Z M10,18 H14",
        ["Tab"] = "M4,8 H10 V5 H16 V8 H20 M4,8 V19 H20",
        // Storage.
        ["SQLite"] = "M6,6 A6,2.4 0 1,0 18,6 A6,2.4 0 1,0 6,6 V16 A6,2.4 0 0,0 18,16 V6 M6,11 A6,2.4 0 0,0 18,11",
        ["PostgreSQL"] = "M6,6 A6,2.4 0 1,0 18,6 A6,2.4 0 1,0 6,6 V16 A6,2.4 0 0,0 18,16 V6 M6,11 A6,2.4 0 0,0 18,11",
        ["SQL Server"] = "M6,6 A6,2.4 0 1,0 18,6 A6,2.4 0 1,0 6,6 V16 A6,2.4 0 0,0 18,16 V6 M6,11 A6,2.4 0 0,0 18,11",
        ["MySQL"] = "M6,6 A6,2.4 0 1,0 18,6 A6,2.4 0 1,0 6,6 V16 A6,2.4 0 0,0 18,16 V6 M6,11 A6,2.4 0 0,0 18,11",
        ["JSON file"] = "M7,3 H14 L17,6 V21 H7 Z M14,3 V6 H17 M10,11 C8,11 10,14 8,14 C10,14 8,17 10,17 M14,11 C16,11 14,14 16,14 C14,14 16,17 14,17",
        ["CSV file"] = "M7,3 H14 L17,6 V21 H7 Z M14,3 V6 H17 M9,12 H15 M9,15 H15 M12,12 V18",
        ["XML file"] = "M7,3 H14 L17,6 V21 H7 Z M14,3 V6 H17 M10,11 L8,14 L10,17 M14,11 L16,14 L14,17",
    };

    private static readonly Dictionary<string, StreamGeometry?> Cache = new();

    /// <summary>The glyph for a kind, or null when there is nothing fitting (the label then stands alone).</summary>
    public static StreamGeometry? For(string kind)
    {
        if (string.IsNullOrEmpty(kind)) return null;
        if (Cache.TryGetValue(kind, out var cached)) return cached;
        var data = Kinds.TryGetValue(kind, out var own) ? own
            : Groups.TryGetValue(Catalog.CategoryOf(kind), out var group) ? group
            : null;
        var geometry = data is null ? null : StreamGeometry.Parse(data);
        Cache[kind] = geometry;
        return geometry;
    }
}
