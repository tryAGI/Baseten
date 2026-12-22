#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal static partial class CreateTeamsByTeamIdLlmModelsCommandApiCommand
{
    private static Argument<string> TeamId { get; } = new(
        name: @"team-id")
    {
        Description = @"This is a missing parameter that was added automatically. Please check the OpenAPI spec.",
    };

    private static Option<object> Resources { get; } = new(
        name: @"--resources")
    {
        Description = @"Resources allocated to the model",
        Required = true,
    };

    private static Option<object?> LlmConfig { get; } = new(
        name: @"--llm-config")
    {
        Description = @"Configuration specific to the LLM model",
    };

    private static Option<object?> EnvironmentVariables { get; } = new(
        name: @"--environment-variables")
    {
        Description = @"Environment variables for the model",
    };

    private static Option<object?> ModelMetadata { get; } = new(
        name: @"--model-metadata")
    {
        Description = @"Model metadata persisted into model_config",
    };

    private static Option<object?> AdditionalAutoscalingConfig { get; } = new(
        name: @"--additional-autoscaling-config")
    {
        Description = @"Additional autoscaling configuration (e.g. target in-flight tokens)",
    };

    private static Option<object?> Metadata { get; } = new(
        name: @"--metadata")
    {
        Description = @"User-defined metadata for the deployment",
    };

    private static Option<global::System.Collections.Generic.IList<object>?> Weights { get; } = new(
        name: @"--weights")
    {
        Description = @"Weight configurations for BDN model weight distribution",
    };

    private static Option<object?> Bdn { get; } = new(
        name: @"--bdn")
    {
        Description = @"BDN configuration: read-only sealed volume mounts, and Hot Load at /bdn on worker pods",
    };

    private static Option<global::Baseten.EgressRestrictionsV1?> EgressRestrictions { get; } = new(
        name: @"--egress-restrictions")
    {
        Description = @"Restricts this deployment's egress to the specified FQDNs and IP addresses; an empty block allows none. Requires the organization to have egress restrictions enabled.",
    };

    private static Option<global::Baseten.LLMRuntimeV1?> Runtime { get; } = new(
        name: @"--runtime")
    {
        Description = @"Runtime configuration for the deployment",
    };

    private static Option<global::Baseten.AnyOf<object, global::System.Collections.Generic.IList<string>>?> Secrets { get; } = new(
        name: @"--secrets")
    {
        Description = @"Names of the secrets the deployment declares, as in a Truss config. Values are ignored. A custom engine build pulls the engine image with the DOCKER_REGISTRY_<host> secrets named here.",
    };

    private static Option<global::System.Collections.Generic.IList<string>?> RuntimeSecrets { get; } = new(
        name: @"--runtime-secrets")
    {
        Description = @"Names of the secrets the deployment's pods may read, as in a Truss config. When set, the pods get only these and hf_access_token. A custom engine build pulls the engine image with the DOCKER_REGISTRY_<host> secrets named here. Can't be set with secrets.",
    };
    private static readonly CreateLLMModelRequestV1OptionSet CreateLLMModelRequestV1OptionSetOptions = CreateLLMModelRequestV1OptionSet.Create();

    private static readonly UpdateAutoscalingSettingsV1OptionSet AutoscalingSettingsOptions = UpdateAutoscalingSettingsV1OptionSet.Create(@"autoscaling-settings");

    private static readonly LLMMetricsEndpointRequestV1OptionSet MetricsEndpointOptions = LLMMetricsEndpointRequestV1OptionSet.Create(@"metrics-endpoint");
      private static Option<string?> Input { get; } = new(@"--input")
      {
          Description = "Load request JSON from a file path, '-' for stdin, or an inline JSON object/array string.",
      };

      private static Option<string?> RequestJson { get; } = new(@"--request-json")
      {
          Description = "Request body as JSON.",
          Hidden = true,
      };

      private static Option<string?> RequestFile { get; } = new(@"--request-file")
      {
          Description = "Path to a JSON request file, or '-' for stdin.",
          Hidden = true,
      };

                    private static string FormatResponse(ParseResult parseResult, global::Baseten.LLMModelHandleV1 value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
                    {
                        string? text = null;
                        CustomizeResponseText(parseResult, value, ref text);
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            return text;
                        }

                        var hints = new Dictionary<string, CliFormatHint>(StringComparer.OrdinalIgnoreCase)
                        {
                        };
                        CustomizeResponseFormatHints(hints);
                        return CliRuntime.FormatHumanReadable(value, context, truncateLongStrings, hints);
                    }

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Baseten.LLMModelHandleV1 value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-teams-by-team-id-llm-models", @"Creates a new BIS-LLM deployment");
                        command.Arguments.Add(TeamId);
                        command.Options.Add(Resources);
                        command.Options.Add(LlmConfig);
                        command.Options.Add(EnvironmentVariables);
                        command.Options.Add(ModelMetadata);
                        command.Options.Add(AdditionalAutoscalingConfig);
                        command.Options.Add(Metadata);
                        command.Options.Add(Weights);
                        command.Options.Add(Bdn);
                        command.Options.Add(EgressRestrictions);
                        command.Options.Add(Runtime);
                        command.Options.Add(Secrets);
                        command.Options.Add(RuntimeSecrets);                        command.Options.Add(CreateLLMModelRequestV1OptionSetOptions.DeploymentName);
                        command.Options.Add(CreateLLMModelRequestV1OptionSetOptions.Region);
                        command.Options.Add(CreateLLMModelRequestV1OptionSetOptions.LlmVersion);
                        command.Options.Add(CreateLLMModelRequestV1OptionSetOptions.NameOption);                        command.Options.Add(AutoscalingSettingsOptions.MinReplica);
                        command.Options.Add(AutoscalingSettingsOptions.MaxReplica);
                        command.Options.Add(AutoscalingSettingsOptions.AutoscalingWindow);
                        command.Options.Add(AutoscalingSettingsOptions.ScaleDownDelay);
                        command.Options.Add(AutoscalingSettingsOptions.ConcurrencyTarget);
                        command.Options.Add(AutoscalingSettingsOptions.TargetUtilizationPercentage);
                        command.Options.Add(AutoscalingSettingsOptions.TargetInFlightTokens);
                        command.Options.Add(AutoscalingSettingsOptions.MaxScaleDownRate);                        command.Options.Add(MetricsEndpointOptions.DisableScraping);
          command.Options.Add(Input);
          command.Options.Add(RequestJson);
          command.Options.Add(RequestFile);
          command.Validators.Add(result =>
          {
              var hasInput = result.GetResult(Input) is not null;
              var hasRequestJson = result.GetResult(RequestJson) is not null;
              var hasRequestFile = result.GetResult(RequestFile) is not null;
              var specifiedCount = (hasInput ? 1 : 0) + (hasRequestJson ? 1 : 0) + (hasRequestFile ? 1 : 0);
              if (specifiedCount > 1)
              {
                  result.AddError(@"Specify at most one of --input, --request-json, or --request-file.");
              }
          });

        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::Baseten.CreateLLMModelRequestV1>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::Baseten.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var teamId = parseResult.GetRequiredValue(TeamId);
                        var resources = parseResult.GetRequiredValue(Resources);
                        var llmConfig = CliRuntime.WasSpecified(parseResult, LlmConfig) ? parseResult.GetValue(LlmConfig) : (__requestBase is { } __LlmConfigBaseValue ? __LlmConfigBaseValue.LlmConfig : default);
                        var environmentVariables = CliRuntime.WasSpecified(parseResult, EnvironmentVariables) ? parseResult.GetValue(EnvironmentVariables) : (__requestBase is { } __EnvironmentVariablesBaseValue ? __EnvironmentVariablesBaseValue.EnvironmentVariables : default);
                        var modelMetadata = CliRuntime.WasSpecified(parseResult, ModelMetadata) ? parseResult.GetValue(ModelMetadata) : (__requestBase is { } __ModelMetadataBaseValue ? __ModelMetadataBaseValue.ModelMetadata : default);
                        var additionalAutoscalingConfig = CliRuntime.WasSpecified(parseResult, AdditionalAutoscalingConfig) ? parseResult.GetValue(AdditionalAutoscalingConfig) : (__requestBase is { } __AdditionalAutoscalingConfigBaseValue ? __AdditionalAutoscalingConfigBaseValue.AdditionalAutoscalingConfig : default);
                        var metadata = CliRuntime.WasSpecified(parseResult, Metadata) ? parseResult.GetValue(Metadata) : (__requestBase is { } __MetadataBaseValue ? __MetadataBaseValue.Metadata : default);
                        var weights = CliRuntime.WasSpecified(parseResult, Weights) ? parseResult.GetValue(Weights) : (__requestBase is { } __WeightsBaseValue ? __WeightsBaseValue.Weights : default);
                        var bdn = CliRuntime.WasSpecified(parseResult, Bdn) ? parseResult.GetValue(Bdn) : (__requestBase is { } __BdnBaseValue ? __BdnBaseValue.Bdn : default);
                        var egressRestrictions = CliRuntime.WasSpecified(parseResult, EgressRestrictions) ? parseResult.GetValue(EgressRestrictions) : (__requestBase is { } __EgressRestrictionsBaseValue ? __EgressRestrictionsBaseValue.EgressRestrictions : default);
                        var runtime = CliRuntime.WasSpecified(parseResult, Runtime) ? parseResult.GetValue(Runtime) : (__requestBase is { } __RuntimeBaseValue ? __RuntimeBaseValue.Runtime : default);
                        var secrets = CliRuntime.WasSpecified(parseResult, Secrets) ? parseResult.GetValue(Secrets) : (__requestBase is { } __SecretsBaseValue ? __SecretsBaseValue.Secrets : default);
                        var runtimeSecrets = CliRuntime.WasSpecified(parseResult, RuntimeSecrets) ? parseResult.GetValue(RuntimeSecrets) : (__requestBase is { } __RuntimeSecretsBaseValue ? __RuntimeSecretsBaseValue.RuntimeSecrets : default);                        var deploymentName = CliRuntime.WasSpecified(parseResult, CreateLLMModelRequestV1OptionSetOptions.DeploymentName) ? parseResult.GetValue(CreateLLMModelRequestV1OptionSetOptions.DeploymentName) : (__requestBase is { } __DeploymentNameBaseValue ? __DeploymentNameBaseValue.DeploymentName : default);
                        var region = CliRuntime.WasSpecified(parseResult, CreateLLMModelRequestV1OptionSetOptions.Region) ? parseResult.GetValue(CreateLLMModelRequestV1OptionSetOptions.Region) : (__requestBase is { } __RegionBaseValue ? __RegionBaseValue.Region : default);
                        var llmVersion = CliRuntime.WasSpecified(parseResult, CreateLLMModelRequestV1OptionSetOptions.LlmVersion) ? parseResult.GetValue(CreateLLMModelRequestV1OptionSetOptions.LlmVersion) : (__requestBase is { } __LlmVersionBaseValue ? __LlmVersionBaseValue.LlmVersion : default);
                        var name = parseResult.GetRequiredValue(CreateLLMModelRequestV1OptionSetOptions.NameOption);

                        var __AutoscalingSettingsBase = __requestBase is { } __AutoscalingSettingsBaseValue ? __AutoscalingSettingsBaseValue.AutoscalingSettings : default;                        var autoscalingSettingsMinReplica = CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.MinReplica) ? parseResult.GetValue(AutoscalingSettingsOptions.MinReplica) : (__AutoscalingSettingsBase is { } __AutoscalingSettingsminReplicaBaseValue ? __AutoscalingSettingsminReplicaBaseValue.MinReplica : default);
                        var autoscalingSettingsMaxReplica = CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.MaxReplica) ? parseResult.GetValue(AutoscalingSettingsOptions.MaxReplica) : (__AutoscalingSettingsBase is { } __AutoscalingSettingsmaxReplicaBaseValue ? __AutoscalingSettingsmaxReplicaBaseValue.MaxReplica : default);
                        var autoscalingSettingsAutoscalingWindow = CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.AutoscalingWindow) ? parseResult.GetValue(AutoscalingSettingsOptions.AutoscalingWindow) : (__AutoscalingSettingsBase is { } __AutoscalingSettingsautoscalingWindowBaseValue ? __AutoscalingSettingsautoscalingWindowBaseValue.AutoscalingWindow : default);
                        var autoscalingSettingsScaleDownDelay = CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.ScaleDownDelay) ? parseResult.GetValue(AutoscalingSettingsOptions.ScaleDownDelay) : (__AutoscalingSettingsBase is { } __AutoscalingSettingsscaleDownDelayBaseValue ? __AutoscalingSettingsscaleDownDelayBaseValue.ScaleDownDelay : default);
                        var autoscalingSettingsConcurrencyTarget = CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.ConcurrencyTarget) ? parseResult.GetValue(AutoscalingSettingsOptions.ConcurrencyTarget) : (__AutoscalingSettingsBase is { } __AutoscalingSettingsconcurrencyTargetBaseValue ? __AutoscalingSettingsconcurrencyTargetBaseValue.ConcurrencyTarget : default);
                        var autoscalingSettingsTargetUtilizationPercentage = CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.TargetUtilizationPercentage) ? parseResult.GetValue(AutoscalingSettingsOptions.TargetUtilizationPercentage) : (__AutoscalingSettingsBase is { } __AutoscalingSettingstargetUtilizationPercentageBaseValue ? __AutoscalingSettingstargetUtilizationPercentageBaseValue.TargetUtilizationPercentage : default);
                        var autoscalingSettingsTargetInFlightTokens = CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.TargetInFlightTokens) ? parseResult.GetValue(AutoscalingSettingsOptions.TargetInFlightTokens) : (__AutoscalingSettingsBase is { } __AutoscalingSettingstargetInFlightTokensBaseValue ? __AutoscalingSettingstargetInFlightTokensBaseValue.TargetInFlightTokens : default);
                        var autoscalingSettingsMaxScaleDownRate = CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.MaxScaleDownRate) ? parseResult.GetValue(AutoscalingSettingsOptions.MaxScaleDownRate) : (__AutoscalingSettingsBase is { } __AutoscalingSettingsmaxScaleDownRateBaseValue ? __AutoscalingSettingsmaxScaleDownRateBaseValue.MaxScaleDownRate : default);
                        var __AutoscalingSettingsSpecified = CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.MinReplica) || CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.MaxReplica) || CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.AutoscalingWindow) || CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.ScaleDownDelay) || CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.ConcurrencyTarget) || CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.TargetUtilizationPercentage) || CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.TargetInFlightTokens) || CliRuntime.WasSpecified(parseResult, AutoscalingSettingsOptions.MaxScaleDownRate);
                        var autoscalingSettings =
                            __AutoscalingSettingsSpecified || __AutoscalingSettingsBase is not null
                                ? new global::Baseten.UpdateAutoscalingSettingsV1
                                {
	                                MinReplica = autoscalingSettingsMinReplica,
                                MaxReplica = autoscalingSettingsMaxReplica,
                                AutoscalingWindow = autoscalingSettingsAutoscalingWindow,
                                ScaleDownDelay = autoscalingSettingsScaleDownDelay,
                                ConcurrencyTarget = autoscalingSettingsConcurrencyTarget,
                                TargetUtilizationPercentage = autoscalingSettingsTargetUtilizationPercentage,
                                TargetInFlightTokens = autoscalingSettingsTargetInFlightTokens,
                                MaxScaleDownRate = autoscalingSettingsMaxScaleDownRate,

                                }
                                : __AutoscalingSettingsBase;

                        var __MetricsEndpointBase = __requestBase is { } __MetricsEndpointBaseValue ? __MetricsEndpointBaseValue.MetricsEndpoint : default;                        var metricsEndpointDisableScraping = CliRuntime.WasSpecified(parseResult, MetricsEndpointOptions.DisableScraping) ? parseResult.GetValue(MetricsEndpointOptions.DisableScraping) : (__MetricsEndpointBase is { } __MetricsEndpointdisableScrapingBaseValue ? __MetricsEndpointdisableScrapingBaseValue.DisableScraping : default);
                        var __MetricsEndpointSpecified = CliRuntime.WasSpecified(parseResult, MetricsEndpointOptions.DisableScraping);
                        var metricsEndpoint =
                            __MetricsEndpointSpecified || __MetricsEndpointBase is not null
                                ? new global::Baseten.LLMMetricsEndpointRequestV1
                                {
	                                DisableScraping = metricsEndpointDisableScraping,

                                }
                                : __MetricsEndpointBase;
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.CreateTeamsByTeamIdLlmModelsAsync(
                                    teamId: teamId,
                                    resources: resources,
                                    llmConfig: llmConfig,
                                    environmentVariables: environmentVariables,
                                    modelMetadata: modelMetadata,
                                    additionalAutoscalingConfig: additionalAutoscalingConfig,
                                    metadata: metadata,
                                    weights: weights,
                                    bdn: bdn,
                                    egressRestrictions: egressRestrictions,
                                    runtime: runtime,
                                    secrets: secrets,
                                    runtimeSecrets: runtimeSecrets,
                                    deploymentName: deploymentName,
                                    region: region,
                                    llmVersion: llmVersion,
                                    name: name,
                                    autoscalingSettings: autoscalingSettings,
                                    metricsEndpoint: metricsEndpoint,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::Baseten.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}