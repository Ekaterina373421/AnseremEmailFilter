using EmailFilter.Core.Interfaces;
using EmailFilter.Core.Models;
using EmailFilter.Core.Options;

namespace EmailFilter.Core.Services;

/// <summary>
/// Сервис фильтрации и автоматической подстановки адресов в поле Copy.
/// </summary>
public class EmailCopyProcessor : IEmailCopyProcessor
{
    private readonly EmailRulesOptions _options;

    public EmailCopyProcessor(EmailRulesOptions? options = null)
    {
        _options = options ?? new EmailRulesOptions();
    }

    /// <inheritdoc />
    public EmailMessage Process(EmailMessage message)
    {
        List<string> toAddresses = EmailAddressHelper.ParseAddresses(message.To);
        List<string> copyAddresses = EmailAddressHelper.ParseAddresses(message.Copy);

        // Исходный список всех адресов (To + Copy) для анализа доменов и исключений
        List<string> allIncomingAddresses = toAddresses.Concat(copyAddresses).ToList();

        // Рабочий список адресов поля Copy для модификации
        List<string> workingCopy = [.. copyAddresses];

        List<DomainRule> rules = _options.Rules ?? [];

        // Обрабатываем правила для каждого домена отдельно
        foreach (DomainRule rule in rules)
        {
            string? targetDomain = rule.Domain?.Trim();
            if (string.IsNullOrEmpty(targetDomain))
            {
                continue;
            }

            // Проверяем, есть ли хотя бы один адрес с целевым доменом в To или Copy
            bool hasMatchingDomain = allIncomingAddresses.Any(address =>
                string.Equals(EmailAddressHelper.ExtractDomain(address), targetDomain, StringComparison.OrdinalIgnoreCase));

            if (!hasMatchingDomain)
            {
                continue;
            }

            // Очищаем исключения и подстановки от пробелов и null-значений в конфиге
            List<string>? cleanExceptions = (rule.Exceptions ?? []).Where(e => !string.IsNullOrEmpty(e)).Select(e => e.Trim()).ToList();
            List<string>? cleanAdditions = (rule.Additions ?? []).Where(s => !string.IsNullOrEmpty(s)).Select(s => s.Trim()).ToList();

            bool hasException = false;

            // Ищем первое же совпадение
            foreach (string incoming in allIncomingAddresses)
            {
                if (cleanExceptions.Any(exc => string.Equals(incoming, exc, StringComparison.OrdinalIgnoreCase)))
                {
                    hasException = true;
                    break;
                }
            }

            if (hasException)
            {
                // Удаляем совпадения
                _ = workingCopy.RemoveAll(addr =>
                    cleanAdditions.Any(sub => string.Equals(addr, sub, StringComparison.OrdinalIgnoreCase))
                );
            }
            else
            {
                // Добавляем адреса подстановки, если их еще нет ни в To, ни в Copy
                foreach (string? addition in cleanAdditions)
                {
                    bool alreadyInTo = toAddresses.Contains(addition, StringComparer.OrdinalIgnoreCase);
                    bool alreadyInCopy = workingCopy.Contains(addition, StringComparer.OrdinalIgnoreCase);

                    if (!alreadyInTo && !alreadyInCopy)
                    {
                        workingCopy.Add(addition);
                    }
                }
            }
        }

        // Форматируем итоговое поле Copy в соответствии с бизнес-требованиями
        string formattedCopy = EmailAddressHelper.FormatAddresses(workingCopy, _options.AddEndSemicolon);

        // Возвращаем новый иммутабельный объект сообщения
        return message with { Copy = formattedCopy };
    }
}
