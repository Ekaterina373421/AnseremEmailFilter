namespace EmailFilter.Core.Options;

/// <summary>
/// Бизнес-правило фильтрации и подстановки конкретного домена.
/// </summary>
public class DomainRule
{
    /// <summary>
    /// Целевой домен.
    /// </summary>
    public string Domain { get; set; } = string.Empty;

    /// <summary>
    /// Список адресов-исключений.
    /// Если адрес присутствует в To или Copy, подстановка для данного домена блокируется, а адреса подстановки удаляются из Copy.
    /// </summary>
    public List<string> Exceptions { get; set; } = [];

    /// <summary>
    /// Список адресов для подставновки в поле Copy при выполнении бизнес-правила.
    /// </summary>
    public List<string> Additions { get; set; } = [];
}
