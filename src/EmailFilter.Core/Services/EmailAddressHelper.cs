namespace EmailFilter.Core.Services;

/// <summary>
/// Класс для парсинга, валидации и форматирования почтовых адресов.
/// </summary>
public static class EmailAddressHelper
{
    private static readonly char[] EmailSeparators = [';'];

    /// <summary>
    /// Парсит строку с адресами, разделенными ';'.
    /// </summary>
    /// <param name="input">Сырая строка из полей To/Copy</param>
    /// <returns>Список адресов.</returns>
    public static List<string> ParseAddresses(string? input)
    {
        return string.IsNullOrEmpty(input)
            ? []
            : input.Split(EmailSeparators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
    }

    /// <summary>
    /// Форматирует список email-адресов в строку в соответствии с бизнес-требованиями.
    /// </summary>
    /// <param name="addresses">Коллекция адресов для форматирования.</param>
    /// <returns>Отформатированная строка адресов.</returns>
    public static string FormatAddresses(List<string>? addresses, bool addEndSemicolon = true)
    {
        if (addresses == null)
        {
            return string.Empty;
        }

        List<string>? list = addresses.Where(a => !string.IsNullOrEmpty(a)).Select(a => a.Trim()).ToList();

        if (list.Count == 0)
        {
            return string.Empty;
        }

        // Если адрес в поле один, то он записывается как адрес без пробелов и дополнительных знаков
        if (list.Count == 1)
        {
            return list[0];
        }

        // Если адресов два и более: объединяем через "; "
        string joined = string.Join("; ", list);

        return addEndSemicolon ? $"{joined};" : joined;
    }

    public static string ExtractDomain(string? email)
    {
        if (string.IsNullOrEmpty(email))
        {
            return string.Empty;
        }

        int atIndex = email.LastIndexOf('@');
        return atIndex < 0 || atIndex == email.Length - 1 ? string.Empty : email[(atIndex + 1)..].Trim().ToLowerInvariant();
    }
}
