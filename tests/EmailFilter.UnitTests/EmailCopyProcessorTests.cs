using EmailFilter.Core.Models;
using EmailFilter.Core.Options;
using EmailFilter.Core.Services;

namespace EmailFilter.UnitTests;

public class EmailCopyProcessorTests
{
    private readonly EmailRulesOptions _defaultOptions;
    private readonly EmailCopyProcessor _processor;

    public EmailCopyProcessorTests()
    {
        // Конфигурируем правила в соответствии с ТЗ
        _defaultOptions = new EmailRulesOptions
        {
            AddEndSemicolon = false,
            Rules =
            [
                new DomainRule
                {
                    Domain = "tbank.ru",
                    Exceptions = ["i.ivanov@tbank.ru"],
                    Additions =
                    [
                        "t.tbankovich@tbank.ru",
                        "v.veronickovna@tbank.ru"
                    ]
                },
                new DomainRule
                {
                    Domain = "alfa.com",
                    Exceptions =
                    [
                        "s.sergeev@alfa.com",
                        "a.andreev@alfa.com"
                    ],
                    Additions =
                    [
                        "v.vladislavovich@alfa.com"
                    ]
                },
                new DomainRule
                {
                    Domain = "vtb.ru",
                    Exceptions = [],
                    Additions =
                    [
                        "a.aleksandrov@vtb.ru"
                    ]
                }
            ]
        };

        _processor = new EmailCopyProcessor(_defaultOptions);
    }

    [Fact]
    public void Process_Example1_WhenDomainMatchesAndNoExceptions_ShouldAddSubstitutionToCopy()
    {
        // Пример 1 из ТЗ
        var email = new EmailMessage
        {
            To = "q.qweshnikov@batut.com; w.petrov@alfa.com;",
            Copy = "f.patit@buisness.com"
        };

        EmailMessage result = _processor.Process(email);

        Assert.Equal("f.patit@buisness.com; v.vladislavovich@alfa.com", result.Copy);
    }

    [Fact]
    public void Process_Example2_WhenExceptionPresent_ShouldNotAddSubstitution()
    {
        // Пример 2 из ТЗ
        var email = new EmailMessage
        {
            To = "t.kogni@acl.com",
            Copy = "i.ivanov@tbank.ru"
        };
        EmailMessage result = _processor.Process(email);
        Assert.Equal("i.ivanov@tbank.ru", result.Copy);
    }

    [Fact]
    public void Process_Example3_WhenExceptionPresent_ShouldRemoveSubstitutionsFromCopy()
    {
        // Пример 3 из ТЗ
        var email = new EmailMessage
        {
            To = "t.kogni@acl.com; i.ivanov@tbank.ru",
            Copy = "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru"
        };
        EmailMessage result = _processor.Process(email);
        Assert.Equal("e.gras@tbank.ru", result.Copy);
    }

    [Fact]
    public void Process_Example4_WhenNoMatchingDomains_ShouldLeaveCopyUnchanged()
    {
        // Пример 4 из ТЗ
        var email = new EmailMessage
        {
            To = "z.xcy@email.com",
            Copy = "p.rivet@email.com"
        };
        EmailMessage result = _processor.Process(email);
        Assert.Equal("p.rivet@email.com", result.Copy);
    }

    [Fact]
    public void Process_MultipleDomainsInOneEmail_ShouldIsolateDomainRules()
    {
        // В письме есть исключение для T-Bank и валидный адрес Alfa
        // Исключение T-Bank НЕ должно блокировать добавление для Alfa
        var email = new EmailMessage
        {
            To = "i.ivanov@tbank.ru; w.petrov@alfa.com",
            Copy = "custom@other.com"
        };
        EmailMessage result = _processor.Process(email);
        Assert.Equal("custom@other.com; v.vladislavovich@alfa.com", result.Copy);
    }

    [Fact]
    public void Process_WhenVtbDomainWithoutExceptions_ShouldAddSubstitution()
    {
        // Проверка правила для vtb.ru (где нет исключений)
        var email = new EmailMessage
        {
            To = "client@vtb.ru",
            Copy = ""
        };
        EmailMessage result = _processor.Process(email);
        Assert.Equal("a.aleksandrov@vtb.ru", result.Copy);
    }

    [Fact]
    public void Process_WhenTBankDomainWithoutExceptions_ShouldAddAllSubstitutions()
    {
        // Проверка добавления сразу двух адресов подстановки для T-Bank
        var email = new EmailMessage
        {
            To = "user@tbank.ru",
            Copy = ""
        };
        EmailMessage result = _processor.Process(email);
        Assert.Equal("t.tbankovich@tbank.ru; v.veronickovna@tbank.ru", result.Copy);
    }

    [Fact]
    public void Process_WhenSubstitutionAlreadyPresentInToField_ShouldNotDuplicateInCopy()
    {
        // Если адрес подстановки уже есть в To, он не должен добавляться в Copy
        var email = new EmailMessage
        {
            To = "v.vladislavovich@alfa.com; w.petrov@alfa.com",
            Copy = "manager@test.com"
        };
        EmailMessage result = _processor.Process(email);
        Assert.Equal("manager@test.com", result.Copy);
    }

    [Fact]
    public void Process_WhenSubstitutionAlreadyPresentInCopyField_ShouldNotDuplicateInCopy()
    {
        // Если адрес подстановки уже есть в Copy, дублироваться не должен
        var email = new EmailMessage
        {
            To = "w.petrov@alfa.com",
            Copy = "v.vladislavovich@alfa.com"
        };
        EmailMessage result = _processor.Process(email);
        Assert.Equal("v.vladislavovich@alfa.com", result.Copy);
    }

    [Fact]
    public void Process_ShouldBeCaseInsensitive()
    {
        // Проверка нечувствительности к верхнему регистру
        var email = new EmailMessage
        {
            To = "W.PETROV@ALFA.COM",
            Copy = "OTHER@DOMAIN.COM"
        };
        EmailMessage result = _processor.Process(email);
        Assert.Equal("OTHER@DOMAIN.COM; v.vladislavovich@alfa.com", result.Copy);
    }

    [Fact]
    public void Process_WhenMessyInputWithSpacesAndSemicolons_ShouldCleanAndFormatProperly()
    {
        // Проверка устойчивости к лишним пробелам и точкам с запятой
        var email = new EmailMessage
        {
            To = "  w.petrov@alfa.com ; ;  ",
            Copy = "  first@test.com ;  second@test.com ; "
        };
        EmailMessage result = _processor.Process(email);
        Assert.Equal("first@test.com; second@test.com; v.vladislavovich@alfa.com", result.Copy);
    }

    [Fact]
    public void Process_WhenAppendTrailingSemicolonIsTrue_ShouldAddTrailingSemicolon()
    {
        // Проверка флага добавления завершающей ';'
        var options = new EmailRulesOptions
        {
            AddEndSemicolon = true,
            Rules = _defaultOptions.Rules
        };
        var processor = new EmailCopyProcessor(options);
        var email = new EmailMessage
        {
            To = "w.petrov@alfa.com",
            Copy = "user@test.com"
        };
        EmailMessage result = processor.Process(email);
        Assert.Equal("user@test.com; v.vladislavovich@alfa.com;", result.Copy);
    }

    [Fact]
    public void Process_ShouldNotMutateOriginalEmailRecord()
    {
        // Проверка иммутабельности
        const string originalCopy = "original@copy.com";
        var originalEmail = new EmailMessage
        {
            To = "w.petrov@alfa.com",
            Copy = originalCopy
        };
        EmailMessage result = _processor.Process(originalEmail);
        Assert.Equal(originalCopy, originalEmail.Copy);
        Assert.NotEqual(originalCopy, result.Copy);
    }
}
