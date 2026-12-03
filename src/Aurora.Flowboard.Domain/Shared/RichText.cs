namespace Aurora.Flowboard.Domain.Shared;

/// <summary>
/// Normalizes rich text (Markdown with embedded HTML) without altering its content:
/// drops the leading blank lines and the trailing whitespace, and keeps the indentation
/// of the first line that has content (an indented code block in Markdown).
/// </summary>
internal static class RichText
{
    public static string? Normalize(string? text)
    {
        if (text is null)
        {
            return null;
        }

        int contentStart = 0;
        int index = 0;

        while (index < text.Length && char.IsWhiteSpace(text[index]))
        {
            if (text[index] == '\n')
            {
                contentStart = index + 1;
            }

            index++;
        }

        if (index == text.Length)
        {
            return string.Empty;
        }

        return text[contentStart..].TrimEnd();
    }
}
