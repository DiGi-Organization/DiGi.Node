using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The signed description of a package. The file manifest.json is its canonical form.
    /// <para>The canonical form leaves out null values. A member added later must therefore be nullable, or the packages signed before it no longer verify.</para>
    /// </summary>
    public class PackageManifest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Version))]
        private readonly string? version;

        [JsonInclude, JsonPropertyName(nameof(Trust))]
        private readonly PackageTrust trust;

        [JsonInclude, JsonPropertyName(nameof(Kind))]
        private readonly PackageKind kind;

        [JsonInclude, JsonPropertyName(nameof(RuntimeApi))]
        private readonly int runtimeApi;

        [JsonInclude, JsonPropertyName(nameof(TargetFramework))]
        private readonly string? targetFramework;

        [JsonInclude, JsonPropertyName(nameof(Frameworks))]
        private readonly List<string>? frameworks;

        [JsonInclude, JsonPropertyName(nameof(EntryPoint))]
        private readonly PackageEntryPoint? entryPoint;

        [JsonInclude, JsonPropertyName(nameof(Capabilities))]
        private readonly List<string>? capabilities;

        [JsonInclude, JsonPropertyName(nameof(Sandbox))]
        private readonly NodeSandboxMode sandbox;

        [JsonInclude, JsonPropertyName(nameof(ParametersJson))]
        private readonly string? parametersJson;

        [JsonInclude, JsonPropertyName(nameof(Files))]
        private readonly List<PackageFile>? files;

        [JsonInclude, JsonPropertyName(nameof(Execution))]
        private readonly PackageExecution? execution;

        [JsonInclude, JsonPropertyName(nameof(Requirements))]
        private readonly PackageRequirements? requirements;

        [JsonInclude, JsonPropertyName(nameof(Resources))]
        private readonly PackageResources? resources;

        [JsonInclude, JsonPropertyName(nameof(Limits))]
        private readonly PackageLimits? limits;

        [JsonInclude, JsonPropertyName(nameof(SolverVersion))]
        private readonly int? solverVersion;

        [JsonInclude, JsonPropertyName(nameof(Inputs))]
        private readonly List<PackagePort>? inputs;

        [JsonInclude, JsonPropertyName(nameof(Outputs))]
        private readonly List<PackagePort>? outputs;

        [JsonInclude, JsonPropertyName(nameof(Tools))]
        private readonly List<string>? tools;

        [JsonInclude, JsonPropertyName(nameof(TypeNames))]
        private readonly List<string>? typeNames;

        [JsonInclude, JsonPropertyName(nameof(Map))]
        private readonly PackageMap? map;

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageManifest"/> class.
        /// </summary>
        /// <param name="name">The name of the package.</param>
        /// <param name="version">The version of the package.</param>
        /// <param name="packageTrust">The trust level, which decides the key that must have signed the package.</param>
        /// <param name="packageKind">The kind of the package.</param>
        /// <param name="runtimeApi">The runtime API version the package needs.</param>
        /// <param name="targetFramework">The target framework.</param>
        /// <param name="frameworks">The shared frameworks the package uses.</param>
        /// <param name="packageEntryPoint">The entry point; required for a step and a task.</param>
        /// <param name="capabilities">The capabilities the package asks for.</param>
        /// <param name="nodeSandboxMode">The sandbox the package runs in.</param>
        /// <param name="parametersJson">The JSON Schema of the parameters as text. It is text because a JSON object member is lost in a round trip.</param>
        /// <param name="packageFiles">The files of the package.</param>
        /// <param name="packageExecution">The execution rules.</param>
        /// <param name="packageRequirements">The machine requirements.</param>
        /// <param name="packageResources">The reserved resources.</param>
        /// <param name="packageLimits">The limits.</param>
        /// <param name="solverVersion">The version of the solver whose results a server step checks, or null for a package no step checks.</param>
        /// <param name="packagePorts_Input">The inputs of a step, or null.</param>
        /// <param name="packagePorts_Output">The outputs of a step, or null.</param>
        /// <param name="tools">The tool packages a step needs, each as name@version, or null.</param>
        /// <param name="typeNames">The full names of the types that may stand inside the objects a step gives, written by the packaging step from the assemblies of the package, or null.</param>
        /// <param name="packageMap">The results on a map, or null.</param>
        public PackageManifest(
            string? name,
            string? version,
            PackageTrust packageTrust,
            PackageKind packageKind,
            int runtimeApi,
            string? targetFramework,
            IEnumerable<string>? frameworks,
            PackageEntryPoint? packageEntryPoint,
            IEnumerable<string>? capabilities,
            NodeSandboxMode nodeSandboxMode,
            string? parametersJson,
            IEnumerable<PackageFile>? packageFiles,
            PackageExecution? packageExecution,
            PackageRequirements? packageRequirements,
            PackageResources? packageResources,
            PackageLimits? packageLimits,
            int? solverVersion = null,
            IEnumerable<PackagePort>? packagePorts_Input = null,
            IEnumerable<PackagePort>? packagePorts_Output = null,
            IEnumerable<string>? tools = null,
            IEnumerable<string>? typeNames = null,
            PackageMap? packageMap = null)
            : base()
        {
            this.name = name;
            this.version = version;
            trust = packageTrust;
            kind = packageKind;
            this.runtimeApi = runtimeApi;
            this.targetFramework = targetFramework;
            this.frameworks = frameworks is null ? null : [.. frameworks];
            entryPoint = Core.Query.Clone(packageEntryPoint);
            this.capabilities = capabilities is null ? null : [.. capabilities];
            sandbox = nodeSandboxMode;
            this.parametersJson = parametersJson;
            files = Core.Query.CloneAndFilterNulls(packageFiles);
            execution = Core.Query.Clone(packageExecution);
            requirements = Core.Query.Clone(packageRequirements);
            resources = Core.Query.Clone(packageResources);
            limits = Core.Query.Clone(packageLimits);
            this.solverVersion = solverVersion;
            inputs = Core.Query.CloneAndFilterNulls(packagePorts_Input);
            outputs = Core.Query.CloneAndFilterNulls(packagePorts_Output);
            this.tools = tools is null ? null : [.. tools];
            this.typeNames = typeNames is null ? null : [.. typeNames];
            map = Core.Query.Clone(packageMap);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageManifest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="packageManifest">The instance to copy, or null for an empty instance.</param>
        public PackageManifest(PackageManifest? packageManifest)
            : base(packageManifest)
        {
            if (packageManifest is not null)
            {
                name = packageManifest.name;
                version = packageManifest.version;
                trust = packageManifest.trust;
                kind = packageManifest.kind;
                runtimeApi = packageManifest.runtimeApi;
                targetFramework = packageManifest.targetFramework;
                frameworks = packageManifest.frameworks is null ? null : [.. packageManifest.frameworks];
                entryPoint = Core.Query.Clone(packageManifest.entryPoint);
                capabilities = packageManifest.capabilities is null ? null : [.. packageManifest.capabilities];
                sandbox = packageManifest.sandbox;
                parametersJson = packageManifest.parametersJson;
                files = Core.Query.CloneAndFilterNulls(packageManifest.files);
                execution = Core.Query.Clone(packageManifest.execution);
                requirements = Core.Query.Clone(packageManifest.requirements);
                resources = Core.Query.Clone(packageManifest.resources);
                limits = Core.Query.Clone(packageManifest.limits);
                solverVersion = packageManifest.solverVersion;
                inputs = Core.Query.CloneAndFilterNulls(packageManifest.inputs);
                outputs = Core.Query.CloneAndFilterNulls(packageManifest.outputs);
                tools = packageManifest.tools is null ? null : [.. packageManifest.tools];
                typeNames = packageManifest.typeNames is null ? null : [.. packageManifest.typeNames];
                map = Core.Query.Clone(packageManifest.map);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageManifest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public PackageManifest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name of the package.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the version of the package.
        /// </summary>
        [JsonIgnore]
        public string? Version => version;

        /// <summary>
        /// Gets the trust level, which decides the key that must have signed the package.
        /// </summary>
        [JsonIgnore]
        public PackageTrust Trust => trust;

        /// <summary>
        /// Gets the kind of the package.
        /// </summary>
        [JsonIgnore]
        public PackageKind Kind => kind;

        /// <summary>
        /// Gets the runtime API version the package needs.
        /// </summary>
        [JsonIgnore]
        public int RuntimeApi => runtimeApi;

        /// <summary>
        /// Gets the target framework.
        /// </summary>
        [JsonIgnore]
        public string? TargetFramework => targetFramework;

        /// <summary>
        /// Gets the shared frameworks the package uses.
        /// </summary>
        [JsonIgnore]
        public List<string>? Frameworks => frameworks is null ? null : [.. frameworks];

        /// <summary>
        /// Gets the entry point; required for a step and a task.
        /// </summary>
        [JsonIgnore]
        public PackageEntryPoint? EntryPoint => Core.Query.Clone(entryPoint);

        /// <summary>
        /// Gets the capabilities the package asks for.
        /// </summary>
        [JsonIgnore]
        public List<string>? Capabilities => capabilities is null ? null : [.. capabilities];

        /// <summary>
        /// Gets the sandbox the package runs in.
        /// </summary>
        [JsonIgnore]
        public NodeSandboxMode Sandbox => sandbox;

        /// <summary>
        /// Gets the JSON Schema of the parameters as text. It is text because a JSON object member is lost in a round trip.
        /// </summary>
        [JsonIgnore]
        public string? ParametersJson => parametersJson;

        /// <summary>
        /// Gets the files of the package.
        /// </summary>
        [JsonIgnore]
        public List<PackageFile>? Files => Core.Query.CloneAndFilterNulls(files);

        /// <summary>
        /// Gets the execution rules.
        /// </summary>
        [JsonIgnore]
        public PackageExecution? Execution => Core.Query.Clone(execution);

        /// <summary>
        /// Gets the machine requirements.
        /// </summary>
        [JsonIgnore]
        public PackageRequirements? Requirements => Core.Query.Clone(requirements);

        /// <summary>
        /// Gets the reserved resources.
        /// </summary>
        [JsonIgnore]
        public PackageResources? Resources => Core.Query.Clone(resources);

        /// <summary>
        /// Gets the limits.
        /// </summary>
        [JsonIgnore]
        public PackageLimits? Limits => Core.Query.Clone(limits);

        /// <summary>
        /// Gets the version of the solver whose results a server step checks, or null for a package no step checks (D102, 06 §5.1). The server disables a package made for another solver version than its own.
        /// </summary>
        [JsonIgnore]
        public int? SolverVersion => solverVersion;

        /// <summary>
        /// Gets the inputs of a step, or null (18 §3.2).
        /// </summary>
        [JsonIgnore]
        public List<PackagePort>? Inputs => Core.Query.CloneAndFilterNulls(inputs);

        /// <summary>
        /// Gets the outputs of a step, or null (18 §3.2).
        /// </summary>
        [JsonIgnore]
        public List<PackagePort>? Outputs => Core.Query.CloneAndFilterNulls(outputs);

        /// <summary>
        /// Gets the tool packages a step needs, each as name@version, or null (18 §6).
        /// </summary>
        [JsonIgnore]
        public List<string>? Tools => tools is null ? null : [.. tools];

        /// <summary>
        /// Gets the full names of the types that may stand inside the objects a step gives (18 §4.4). The server checks an upload against these names and never loads the package. A generic type stands there as its definition, and its arguments as names of their own. Null allows only the types the outputs name.
        /// </summary>
        [JsonIgnore]
        public List<string>? TypeNames => typeNames is null ? null : [.. typeNames];

        /// <summary>
        /// Gets a copy of the results of a step on a map (25 §5.2), or null when the package has none. Like the other lists of a step it is left out of the JSON then, so a package signed before it still verifies.
        /// </summary>
        [JsonIgnore]
        public PackageMap? Map => Core.Query.Clone(map);
    }
}
