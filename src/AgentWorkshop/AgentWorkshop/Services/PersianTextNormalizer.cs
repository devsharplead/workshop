using System.Text;

namespace AgentWorkshop.Services;

/// <summary>
/// Normalizes Persian/Arabic text extracted from PDFs. Many RTL PDFs (Chromium,
/// Word, LibreOffice) store glyphs in visual left-to-right order using Arabic
/// presentation forms, which yields reversed, unsearchable text. This helper
/// converts presentation forms to base letters and reconstructs logical order
/// per line while keeping numbers and Latin runs intact.
/// </summary>
public static class PersianTextNormalizer
{
    public static string Normalize(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        var builder = new StringBuilder(text.Length);
        var start = 0;

        for (var i = 0; i <= text.Length; i++)
        {
            if (i == text.Length || text[i] == '\n')
            {
                builder.Append(NormalizeLine(text[start..i]));
                if (i < text.Length)
                    builder.Append('\n');
                start = i + 1;
            }
        }

        return builder.ToString();
    }

    private static string NormalizeLine(string line)
    {
        if (line.Length == 0)
            return line;

        var hasPresentationForm = ContainsPresentationForm(line);

        // Reverse visual-order text BEFORE NFKC so multi-letter ligatures such as
        // lam-alef (U+FEFB) stay intact, then normalize to base letters.
        var text = hasPresentationForm ? VisualToLogical(line) : line;

        text = text.Normalize(NormalizationForm.FormKC);
        text = ApplyPersianLetters(text);
        return NormalizeDigits(text);
    }

    private static bool ContainsPresentationForm(string line)
    {
        foreach (var c in line)
        {
            if ((c >= '\uFB50' && c <= '\uFDFF') ||
                (c >= '\uFE70' && c <= '\uFEFF'))
            {
                return true;
            }
        }

        return false;
    }

    private static string VisualToLogical(string text)
    {
        var runs = new List<(int Category, string Text)>();
        var index = 0;

        while (index < text.Length)
        {
            var category = Category(text[index]);
            var start = index;

            while (index < text.Length && Category(text[index]) == category)
                index++;

            runs.Add((category, text[start..index]));
        }

        var builder = new StringBuilder(text.Length);

        for (var r = runs.Count - 1; r >= 0; r--)
        {
            var (category, runText) = runs[r];

            if (category == 1)
            {
                for (var k = runText.Length - 1; k >= 0; k--)
                    builder.Append(runText[k]);
            }
            else
            {
                builder.Append(runText);
            }
        }

        return builder.ToString();
    }

    // 1 = RTL letter, 2 = LTR letter/digit, 0 = neutral
    private static int Category(char c)
    {
        if (IsDigit(c) || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'))
            return 2;

        if (IsArabicLetter(c))
            return 1;

        return 0;
    }

    private static bool IsDigit(char c) =>
        (c >= '0' && c <= '9') ||
        (c >= '\u0660' && c <= '\u0669') ||
        (c >= '\u06F0' && c <= '\u06F9');

    private static bool IsArabicLetter(char c) =>
        (c >= '\u0620' && c <= '\u064A') ||
        (c >= '\u064B' && c <= '\u065F') ||
        (c >= '\u066E' && c <= '\u06D3') ||
        c == '\u06D5' ||
        (c >= '\u06E5' && c <= '\u06E6') ||
        (c >= '\u06EE' && c <= '\u06EF') ||
        (c >= '\u06FA' && c <= '\u06FC') ||
        c == '\u06FF' ||
        (c >= '\u0750' && c <= '\u077F') ||
        (c >= '\u08A0' && c <= '\u08FF') ||
        (c >= '\uFB50' && c <= '\uFDFF') ||
        (c >= '\uFE70' && c <= '\uFEFF');

    private static string ApplyPersianLetters(string text)
    {
        var chars = text.ToCharArray();

        for (var i = 0; i < chars.Length; i++)
        {
            chars[i] = chars[i] switch
            {
                '\u064A' => '\u06CC', // Arabic yeh -> Farsi yeh
                '\u0643' => '\u06A9', // Arabic kaf -> keheh
                '\u06BE' => '\u0647', // heh doachashmee -> heh
                '\u06C1' => '\u0647', // heh goal -> heh
                '\u06D5' => '\u0647', // ae -> heh
                _ => chars[i]
            };
        }

        return new string(chars);
    }

    private static string NormalizeDigits(string text)
    {
        var chars = text.ToCharArray();

        for (var i = 0; i < chars.Length; i++)
        {
            var c = chars[i];

            if (c >= '\u0660' && c <= '\u0669')
                chars[i] = (char)('\u06F0' + (c - '\u0660'));
        }

        return new string(chars);
    }
}
