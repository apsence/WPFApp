using System.Text.Json;

namespace Chipher.Resources;

public sealed class AppMetadata
{
    public string Name { get; set; } = "";
    public string Version { get; set; } = "";
    public string Description { get; set; } = "";
    public AppLinks Links { get; set; } = new();
}

public sealed class AppLinks
{
    public string Project { get; set; } = "";
    public string Docs { get; set; } = "";
    public string Support { get; set; } = "";
}
