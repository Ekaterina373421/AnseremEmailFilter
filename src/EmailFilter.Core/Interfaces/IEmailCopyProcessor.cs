using EmailFilter.Core.Models;

namespace EmailFilter.Core.Interfaces;

/// <summary>
/// Контракт сервиса фильтрации и подстановки адресов в поле Copy.
/// </summary>
public interface IEmailCopyProcessor
{
    /// <summary>
    /// Обрабатывает email-сообщение согласно бизнес-правилам доменов.
    /// </summary>
    /// <param name="message">Исходное сообщение</param>
    /// <returns>Новое сообщение с изменненным полем Copy.</returns>
    EmailMessage Process(EmailMessage message);
}
