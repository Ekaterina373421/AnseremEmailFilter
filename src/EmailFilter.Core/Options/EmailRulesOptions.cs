namespace EmailFilter.Core.Options;

/// <summary>
/// Конфигурация бизнес-правил обработки почтовых адресов.
/// </summary>
public class EmailRulesOptions
{
    /// <summary>
    /// Набор правил для поддерживаемых доменов.
    /// </summary>
    public List<DomainRule> Rules { get; set; } = [];

    /// <summary>
    /// Флаг форматирования: добавлять ли ';' (если в поле 2 и более адресов)
    /// </summary>
    public bool AddEndSemicolon { get; set; } = false;
}
