namespace Company.Telemetry;

public static class CompanyOpenTelemetry
{
    public const string CompanyOtelEnabledEnvironmentVariable = "COMPANY_OTEL_ENABLED";

    public static bool IsCompanyOtelEnabled()
        => bool.TryParse(Environment.GetEnvironmentVariable(CompanyOtelEnabledEnvironmentVariable), out var companyOtelEnabled) && companyOtelEnabled;
}
