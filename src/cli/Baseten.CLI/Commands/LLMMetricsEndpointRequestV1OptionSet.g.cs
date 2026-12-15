#nullable enable

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal sealed record LLMMetricsEndpointRequestV1OptionSet(
    Option<bool?> DisableScraping)
{
    public static LLMMetricsEndpointRequestV1OptionSet Create(string? prefix = null)
    {
        var normalizedPrefix = string.IsNullOrWhiteSpace(prefix)
            ? string.Empty
            : prefix.Trim().Trim('-') + "-";
        return new LLMMetricsEndpointRequestV1OptionSet(
                        DisableScraping: CliRuntime.CreateNullableBoolOption(name: $"--{normalizedPrefix}disable-scraping", description: @"If true, stops exporting metrics scraped from this deployment's pods. Platform metrics, its metrics in Baseten, and its autoscaling are unaffected.")
        );
    }
}