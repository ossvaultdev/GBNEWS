using System.Text;
using MCPSoftMaker.Core.Secure;

namespace MCPSoftMaker.Core;

/// <summary>
/// The homemade obfuscation that MCPSoftMaker can apply to C# source before it is built, with no outside package.
/// It hides plain text string literals behind a call to <c>Protection.Hidden</c>, so the readable text of the
/// program does not appear in the compiled file. It is deliberately careful: it leaves a literal untouched when the
/// place is not safe for a method call (a constant, an attribute or another square-bracket list, a <c>case</c>
/// label, an interpolated, verbatim or raw string). A skipped literal only stays readable; it never breaks the
/// build. Pair it with the hardened Release build and the anti-debug guard of <see cref="Protection"/>.
/// </summary>
public static class Obfuscator
{
    /// <summary>Hides the plain string literals of a C# source. Returns the new source and how many were hidden.</summary>
    /// <param name="securityNamespace">The namespace where the copied <c>Protection</c> class lives in the project.</param>
    public static (string Source, int Hidden) HideStrings(string source, string securityNamespace, byte[] key)
    {
        var output = new StringBuilder(source.Length + 64);
        var hidden = 0;
        var squareDepth = 0;   // Inside [ ... ]: attributes, arrays, indexers, collection expressions. Then skip.
        var lineStart = 0;     // Index in output where the current line began, to read its prefix.
        var i = 0;

        while (i < source.Length)
        {
            var c = source[i];

            // Comments.
            if (c == '/' && i + 1 < source.Length && source[i + 1] == '/')
            {
                while (i < source.Length && source[i] != '\n') output.Append(source[i++]);
                continue;
            }
            if (c == '/' && i + 1 < source.Length && source[i + 1] == '*')
            {
                output.Append(source[i++]); output.Append(source[i++]);
                while (i < source.Length && !(source[i] == '*' && i + 1 < source.Length && source[i + 1] == '/')) output.Append(source[i++]);
                if (i < source.Length) { output.Append(source[i++]); output.Append(source[i++]); }
                continue;
            }

            // Character literal: copy as is.
            if (c == '\'')
            {
                output.Append(source[i++]);
                while (i < source.Length && source[i] != '\'')
                {
                    if (source[i] == '\\' && i + 1 < source.Length) output.Append(source[i++]);
                    output.Append(source[i++]);
                }
                if (i < source.Length) output.Append(source[i++]);
                continue;
            }

            // Raw string literal: """ ... """ (three or more quotes), possibly with $ or $$ before it. Copy as is.
            if (c == '"' && i + 2 < source.Length && source[i + 1] == '"' && source[i + 2] == '"')
            {
                var quotes = 0;
                while (i + quotes < source.Length && source[i + quotes] == '"') quotes++;
                for (var q = 0; q < quotes; q++) output.Append(source[i++]);
                var run = 0;
                while (i < source.Length && run < quotes)
                {
                    run = source[i] == '"' ? run + 1 : 0;
                    output.Append(source[i++]);
                }
                continue;
            }

            // Verbatim or interpolated string: @"...", $"...", $@"...", @$"...". Copy as is (never transformed).
            if (c is '@' or '$' && NextStringForm(source, i, out var formEnd))
            {
                for (; i < formEnd; i++) output.Append(source[i]);
                continue;
            }

            // Plain string literal: a candidate to hide.
            if (c == '"')
            {
                var (text, end, simple) = ReadPlainString(source, i);
                var safe = simple && text.Length > 0 && squareDepth == 0 && SafeContext(output, lineStart) && !FollowedByColon(source, end);
                if (safe)
                {
                    output.Append("global::").Append(securityNamespace).Append(".Protection.Hidden(\"").Append(Encode(text, key)).Append("\")");
                    hidden++;
                }
                else
                {
                    output.Append(source, i, end - i);
                }
                i = end;
                continue;
            }

            if (c == '[') squareDepth++;
            else if (c == ']' && squareDepth > 0) squareDepth--;
            if (c == '\n') lineStart = output.Length + 1;

            output.Append(c);
            i++;
        }

        return (output.ToString(), hidden);
    }

    private static string Encode(string text, byte[] key)
    {
        var data = Encoding.UTF8.GetBytes(text);
        var result = new byte[data.Length];
        for (var j = 0; j < data.Length; j++) result[j] = (byte)(data[j] ^ key[j % key.Length]);
        return Convert.ToBase64String(result);
    }

    /// <summary>Reads a plain "..." literal. Returns its text (with escapes resolved), the index past it, and whether it is simple enough to hide.</summary>
    private static (string Text, int End, bool Simple) ReadPlainString(string source, int start)
    {
        var text = new StringBuilder();
        var simple = true;
        var i = start + 1;
        while (i < source.Length && source[i] != '"')
        {
            var c = source[i];
            if (c is '\n' or '\r') return ("", FindEnd(source, start), false); // Not a valid single-line literal.
            if (c == '\\' && i + 1 < source.Length)
            {
                var next = source[i + 1];
                switch (next)
                {
                    case 'n': text.Append('\n'); break;
                    case 'r': text.Append('\r'); break;
                    case 't': text.Append('\t'); break;
                    case '\\': text.Append('\\'); break;
                    case '"': text.Append('"'); break;
                    case '0': text.Append('\0'); break;
                    default: simple = false; break; // \u, \x and the rest: leave this literal alone.
                }
                i += 2;
                continue;
            }
            text.Append(c);
            i++;
        }
        return (text.ToString(), i < source.Length ? i + 1 : i, simple);

        static int FindEnd(string source, int start)
        {
            var i = start + 1;
            while (i < source.Length && source[i] != '"') i++;
            return i < source.Length ? i + 1 : i;
        }
    }

    /// <summary>At a @ or $, finds the end of a verbatim or interpolated string so it can be copied untouched. False when it is not one.</summary>
    private static bool NextStringForm(string source, int start, out int end)
    {
        end = start;
        var i = start;
        var verbatim = false;
        var interpolated = false;
        while (i < source.Length && source[i] is '@' or '$')
        {
            if (source[i] == '@') verbatim = true;
            if (source[i] == '$') interpolated = true;
            i++;
        }
        if (i >= source.Length || source[i] != '"') return false;
        i++; // Past the opening quote.
        var braceDepth = 0;
        while (i < source.Length)
        {
            var c = source[i];
            if (interpolated && c == '{')
            {
                if (i + 1 < source.Length && source[i + 1] == '{') { i += 2; continue; }
                braceDepth++; i++; continue;
            }
            if (interpolated && c == '}')
            {
                if (i + 1 < source.Length && source[i + 1] == '}') { i += 2; continue; }
                if (braceDepth > 0) braceDepth--;
                i++; continue;
            }
            if (braceDepth == 0)
            {
                if (!verbatim && c == '\\') { i += 2; continue; }
                if (c == '"')
                {
                    if (verbatim && i + 1 < source.Length && source[i + 1] == '"') { i += 2; continue; }
                    end = i + 1;
                    return true;
                }
            }
            i++;
        }
        end = i;
        return true;
    }

    /// <summary>Looks at the current line, before the literal, to refuse a constant or a case label.</summary>
    private static bool SafeContext(StringBuilder output, int lineStart)
    {
        var prefix = output.ToString(lineStart, output.Length - lineStart);
        var trimmed = prefix.TrimStart();
        if (trimmed.StartsWith('[')) return false;                 // An attribute.
        if (ContainsWord(prefix, "const")) return false;
        if (ContainsWord(prefix, "case")) return false;
        if (ContainsWord(prefix, "goto")) return false;
        if (prefix.TrimEnd().EndsWith("nameof(", StringComparison.Ordinal)) return false;
        return true;
    }

    private static bool FollowedByColon(string source, int end)
    {
        var i = end;
        while (i < source.Length && (source[i] == ' ' || source[i] == '\t')) i++;
        return i < source.Length && source[i] == ':' && (i + 1 >= source.Length || source[i + 1] != ':');
    }

    private static bool ContainsWord(string text, string word)
    {
        var at = 0;
        while ((at = text.IndexOf(word, at, StringComparison.Ordinal)) >= 0)
        {
            var before = at == 0 || !char.IsLetterOrDigit(text[at - 1]) && text[at - 1] != '_';
            var afterIndex = at + word.Length;
            var after = afterIndex >= text.Length || !char.IsLetterOrDigit(text[afterIndex]) && text[afterIndex] != '_';
            if (before && after) return true;
            at = afterIndex;
        }
        return false;
    }
}
