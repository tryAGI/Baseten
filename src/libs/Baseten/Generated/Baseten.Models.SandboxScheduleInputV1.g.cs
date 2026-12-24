
#nullable enable

namespace Baseten
{
    /// <summary>
    /// The command a schedule runs in the sandbox.
    /// </summary>
    public sealed partial class SandboxScheduleInputV1
    {
        /// <summary>
        /// Shell command to run.<br/>
        /// Example: python train.py --epochs 10
        /// </summary>
        /// <example>python train.py --epochs 10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("command")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Command { get; set; }

        /// <summary>
        /// Name of the process each run starts, suffixed with the run's id. Defaults to the schedule's id.<br/>
        /// Example: training-job
        /// </summary>
        /// <example>training-job</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Environment variables of the process, with unique names. Every value is treated as a secret whatever secret says; it is stored encrypted and returned as "****" with secret true. On update, a variable sent back with the value "****" keeps its stored value.<br/>
        /// Example: [{"name":"EPOCHS","value":"10"}]
        /// </summary>
        /// <example>[{"name":"EPOCHS","value":"10"}]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("envs")]
        public global::System.Collections.Generic.IList<global::Baseten.SandboxEnvV1>? Envs { get; set; }

        /// <summary>
        /// Working directory of the command.<br/>
        /// Example: /app
        /// </summary>
        /// <example>/app</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("working_dir")]
        public string? WorkingDir { get; set; }

        /// <summary>
        /// Keep the sandbox from going on standby while the process runs. Defaults to true.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("keep_alive")]
        public bool? KeepAlive { get; set; }

        /// <summary>
        /// Process timeout in seconds. Defaults to 600; 0 means no timeout.<br/>
        /// Example: 3600
        /// </summary>
        /// <example>3600</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout")]
        public int? Timeout { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxScheduleInputV1" /> class.
        /// </summary>
        /// <param name="command">
        /// Shell command to run.<br/>
        /// Example: python train.py --epochs 10
        /// </param>
        /// <param name="name">
        /// Name of the process each run starts, suffixed with the run's id. Defaults to the schedule's id.<br/>
        /// Example: training-job
        /// </param>
        /// <param name="envs">
        /// Environment variables of the process, with unique names. Every value is treated as a secret whatever secret says; it is stored encrypted and returned as "****" with secret true. On update, a variable sent back with the value "****" keeps its stored value.<br/>
        /// Example: [{"name":"EPOCHS","value":"10"}]
        /// </param>
        /// <param name="workingDir">
        /// Working directory of the command.<br/>
        /// Example: /app
        /// </param>
        /// <param name="keepAlive">
        /// Keep the sandbox from going on standby while the process runs. Defaults to true.<br/>
        /// Example: true
        /// </param>
        /// <param name="timeout">
        /// Process timeout in seconds. Defaults to 600; 0 means no timeout.<br/>
        /// Example: 3600
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxScheduleInputV1(
            string command,
            string? name,
            global::System.Collections.Generic.IList<global::Baseten.SandboxEnvV1>? envs,
            string? workingDir,
            bool? keepAlive,
            int? timeout)
        {
            this.Command = command ?? throw new global::System.ArgumentNullException(nameof(command));
            this.Name = name;
            this.Envs = envs;
            this.WorkingDir = workingDir;
            this.KeepAlive = keepAlive;
            this.Timeout = timeout;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxScheduleInputV1" /> class.
        /// </summary>
        public SandboxScheduleInputV1()
        {
        }

    }
}