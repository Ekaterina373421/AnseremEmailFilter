using EmailFilter.Core.Models;
using EmailFilter.Core.Options;
using EmailFilter.Core.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
WebApplication app = builder.Build();

// Считываем правила из appsettings.json и создаем процессор
EmailRulesOptions options = builder.Configuration.GetSection("EmailRulesConfiguration").Get<EmailRulesOptions>() ?? new EmailRulesOptions();
EmailCopyProcessor processor = new(options);

// Раздача статики
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/api/emails/process-copy", (EmailMessage email) => processor.Process(email));
app.MapGet("/api/emails/rules", () => options.Rules);

app.Run();