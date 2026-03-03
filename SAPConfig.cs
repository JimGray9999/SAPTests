using Microsoft.Extensions.Configuration;

namespace SAPTests.Config;

/// <summary>
/// Loads and provides access to SAP trial configuration settings.
/// Secrets (username, password) are read from, in order of precedence:
/// 1. Environment variables (e.g. SAP__Username, SAP__Password — double underscore for nesting)
/// 2. .NET User Secrets (dotnet user-secrets set "SAP:Username" "..." from project dir)
/// 3. appsettings.json (use only for non-secret defaults; keep appsettings.json out of git if it has secrets)
/// </summary>
public static class SAPConfig
{
    private static readonly IConfiguration _config;

    static SAPConfig()
    {
        _config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddUserSecrets(System.Reflection.Assembly.GetExecutingAssembly(), optional: true)
            .AddEnvironmentVariables()
            .Build();
    }

    public static string TrialUrl => _config["SAP:TrialUrl"] ?? "";
    public static string Username => _config["SAP:Username"] ?? "";
    public static string Password => _config["SAP:Password"] ?? "";
    public static string FioriLaunchpadPath => _config["SAP:FioriLaunchpadPath"] ?? "";
    public static int DefaultTimeout => int.Parse(_config["Browser:DefaultTimeout"] ?? "30000");
    public static bool ScreenshotOnFailure => bool.Parse(_config["Browser:ScreenshotOnFailure"] ?? "true");
}
