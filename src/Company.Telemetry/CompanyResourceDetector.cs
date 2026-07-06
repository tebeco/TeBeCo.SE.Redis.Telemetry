using OpenTelemetry.Resources;

namespace Company.Telemetry;

public class CompanyResourceDetector() : IResourceDetector
{
    // OTEL attributes from "Semantic Conventions":
    public const string AttributeEnvironment = "deployment.environment.name";
    public const string AttributeServiceName = "service.name";
    public const string AttributeServiceVersion = "service.version";

    public Resource Detect()
        => new Resource([
            new KeyValuePair<string, object>(AttributeEnvironment, "my-env"),
            new KeyValuePair<string, object>(AttributeServiceName, "my-app-name"),
            new KeyValuePair<string, object>(AttributeServiceVersion, "1.2.3"),
        ]);
}
