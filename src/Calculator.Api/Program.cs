using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using Calculator.Api;
using Calculator.Contracts;
using Calculator.Core;
using Calculator.Engineering;

var builder = WebApplication.CreateBuilder(args);

// Калькулятор з лабораторної роботи № 1: ті самі інтерфейси та їх реалізації
builder.Services.AddSingleton<IBasicCalculator>(
    new BasicCalculator(new Addition(), new Subtraction(), new Multiplication(), new Division()));
builder.Services.AddSingleton<IEngineeringCalculator, EngineeringCalculator>();
builder.Services.AddSingleton<Operations>();
builder.Services.AddHealthChecks();
builder.Services.ConfigureHttpJsonOptions(json =>
{
    json.SerializerOptions.WriteIndented = true;
    json.SerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping; // кирилиця та & без екранування
    json.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

var app = builder.Build();

// Версію задає збірка образу: dotnet publish -p:Version=...
string version = typeof(Operations).Assembly
    .GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;

// Стан застосунку для проб Kubernetes (livenessProbe, readinessProbe)
app.MapHealthChecks("/healthz");

app.MapGet("/", (Operations operations) => new
{
    service = "calculator-api",
    version,
    pod = Environment.MachineName,
    operations = operations.Names,
    example = "/api/divide?a=10&b=4",
});

app.MapGet("/api/{operation}", (string operation, double a, double? b, Operations operations) =>
{
    try
    {
        double? result = operations.Calculate(operation, a, b);
        return result is null
            ? Results.NotFound(new { error = $"Невідома операція: {operation}." })
            : Results.Ok(new { operation, a, b, result });
    }
    catch (Exception ex) when (ex is ArgumentException or ArithmeticException)
    {
        // .NET дописує до тексту «(Parameter 'x')» і значення аргументу - клієнту потрібна лише суть
        return Results.BadRequest(new { error = ex.Message.Split(" (Parameter")[0] });
    }
});

app.Run();
