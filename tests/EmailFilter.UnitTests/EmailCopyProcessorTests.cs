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
        EmailMessage email = new()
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
        EmailMessage email = new()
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
        EmailMessage email = new()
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
        EmailMessage email = new()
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
        EmailMessage email = new()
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
        EmailMessage email = new()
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
        EmailMessage email = new()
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
        EmailMessage email = new()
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
        EmailMessage email = new()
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
        EmailMessage email = new()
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
        EmailMessage email = new()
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
        EmailRulesOptions options = new()
        {
            AddEndSemicolon = true,
            Rules = _defaultOptions.Rules
        };
        EmailCopyProcessor processor = new(options);
        EmailMessage email = new()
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
        EmailMessage originalEmail = new()
        {
            To = "w.petrov@alfa.com",
            Copy = originalCopy
        };
        EmailMessage result = _processor.Process(originalEmail);
        Assert.Equal(originalCopy, originalEmail.Copy);
        Assert.NotEqual(originalCopy, result.Copy);
    }
}
