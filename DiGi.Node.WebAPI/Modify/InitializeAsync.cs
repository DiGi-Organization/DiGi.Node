using DiGi.GIS.PostgreSQL.Classes;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Interfaces;
using DiGi.Node.WebAPI.Classes;
using DiGi.Node.WebAPI.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Registers the services of the DiGi Node web API: the settings of <c>Node.json</c> and <c>NodeAdmin.json</c>, the startup grace, the client address rule, the database converter and the timer of the sweeps.
        /// <para>Found by reflection by DiGi.WebAPI.WindowsService (a type named <c>Modify</c> with a public static <c>InitializeAsync(IServiceCollection)</c>). A service registered before is kept.</para>
        /// </summary>
        /// <param name="serviceCollection">The service collection of the host.</param>
        /// <returns>A task that completes when the services are registered.</returns>
        public static async Task InitializeAsync(this IServiceCollection serviceCollection)
        {
            if (serviceCollection is null)
            {
                return;
            }

            // Everything is read beside this extension, never beside the host: the service host loads every extension
            // into one load context, and its base directory is not an extension folder (DiGi-Organization/DiGi.User.WebAPI#12).
            string? directory_Extension = Path.GetDirectoryName(typeof(Modify).Assembly.Location);

            serviceCollection.TryAddSingleton(TimeProvider.System);
            serviceCollection.TryAddSingleton(DiGi.WebAPI.Create.ClientAddressOptions());
            serviceCollection.TryAddSingleton(new NodeStartupGrace());
            // The converter and the accounts are asked when the state is first needed, after every extension has registered its own, and
            // the operator alarms (D92) are written through them.
            serviceCollection.TryAddSingleton(serviceProvider => new NodeServiceState(directory_Extension, serviceProvider.GetRequiredService<NodeStartupGrace>(), serviceProvider.GetRequiredService<TimeProvider>(), serviceProvider.GetService<NodePostgreSQLConverter>(), serviceProvider.GetService<IUserDirectory>()));
            serviceCollection.TryAddSingleton(Create.NodeAdminConfiguration(directory_Extension));

            // The in-memory counters and challenges of the node protocol (D8): one host process, no persistence.
            serviceCollection.TryAddSingleton(serviceProvider => new NodePairingLimiter(serviceProvider.GetRequiredService<DiGi.WebAPI.Classes.ClientAddressOptions>(), serviceProvider.GetRequiredService<TimeProvider>()));
            serviceCollection.TryAddSingleton(serviceProvider => new NodeSessionLimiter(serviceProvider.GetRequiredService<DiGi.WebAPI.Classes.ClientAddressOptions>(), serviceProvider.GetRequiredService<TimeProvider>()));
            serviceCollection.TryAddSingleton(serviceProvider => new NodeSessionChallengeStore(serviceProvider.GetRequiredService<TimeProvider>()));
            serviceCollection.TryAddSingleton(serviceProvider => new NodeEstimateLimiter(serviceProvider.GetRequiredService<TimeProvider>()));
            serviceCollection.TryAddSingleton(new NodeHeartbeatSignal());
            serviceCollection.TryAddSingleton(serviceProvider => new NodeSettingCache(serviceProvider.GetRequiredService<TimeProvider>()));

            // The measure of the disk the artifacts lie on (18 §4.6).
            serviceCollection.TryAddSingleton(new NodeArtifactDisk());
            serviceCollection.TryAddSingleton(serviceProvider => new NodeResultOverviewCache(serviceProvider.GetRequiredService<TimeProvider>()));

            // The timer of the sweeps and timely events (D26). Phase 1 sends no mail (D40).
            serviceCollection.TryAddSingleton<INodeMailSender, NodeNullMailSender>();
            serviceCollection.TryAddSingleton(serviceProvider => new NodeSweepState(serviceProvider.GetRequiredService<TimeProvider>()));
            serviceCollection.AddHostedService<NodeSweepService>();

            // Workflows go on as soon as one of their jobs ended; the timer brings forward what a restart lost.
            serviceCollection.TryAddSingleton(new NodeWorkflowSignal());
            serviceCollection.AddHostedService<NodeWorkflowService>();

            // The steps the server itself runs, one at a time (18 §7, D88). An extension may add its own.
            serviceCollection.AddSingleton<INodeServerStep, NodeResultServerStep>();

            // The steps that read GIS data use the converters the extension gis registered, so this one needs no connection of its own to
            // that database. Without them the steps end with a reason and everything else goes on.
            serviceCollection.AddSingleton<INodeServerStep>(serviceProvider => new NodeEPWServerStep(
                serviceProvider.GetRequiredService<NodePostgreSQLConverter>(),
                serviceProvider.GetRequiredService<NodeServiceState>(),
                serviceProvider.GetRequiredService<NodeArtifactDisk>(),
                serviceProvider.GetService<Building2DPostgreSQLConverter>(),
                serviceProvider.GetService<EPWFilePostgreSQLConverter>()));
            serviceCollection.AddSingleton<INodeServerStep>(serviceProvider => new NodeBuildingTilesServerStep(
                serviceProvider.GetRequiredService<NodePostgreSQLConverter>(),
                serviceProvider.GetRequiredService<NodeServiceState>(),
                serviceProvider.GetRequiredService<NodeArtifactDisk>(),
                serviceProvider.GetService<Building2DPostgreSQLConverter>(),
                serviceProvider.GetService<BuildingModelPostgreSQLConverter>(),
                serviceProvider.GetService<BuildingSolarRadiationPostgreSQLConverter>(),
                serviceProvider.GetService<EPWFilePostgreSQLConverter>(),
                serviceProvider.GetRequiredService<NodeResultOverviewCache>()));
            serviceCollection.AddSingleton<INodeServerStep>(serviceProvider => new NodeStoreSolarRadiationServerStep(
                serviceProvider.GetRequiredService<NodePostgreSQLConverter>(),
                serviceProvider.GetRequiredService<NodeServiceState>(),
                serviceProvider.GetService<BuildingSolarRadiationPostgreSQLConverter>(),
                serviceProvider.GetService<IUserDirectory>()));
            serviceCollection.TryAddSingleton(serviceProvider => new NodeServerStepQueue(serviceProvider.GetServices<INodeServerStep>(), serviceProvider.GetRequiredService<TimeProvider>()));
            serviceCollection.AddHostedService<NodeServerStepService>();

            NodePostgreSQLConverter? nodePostgreSQLConverter = PostgreSQL.Create.NodePostgreSQLConverterManager(directory_Extension)?.GetPostgreSQLConverters<INodePostgreSQLConverter>()?.OfType<NodePostgreSQLConverter>().FirstOrDefault();
            if (nodePostgreSQLConverter is null)
            {
                // A controller is activated per request, so without a registration every route would answer 500. A
                // converter without connection data makes every operation answer "unavailable" instead.
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "No {Type} configured. Place {FileName} in {Directory}. The node routes answer 503 until it is present.", nameof(NodePostgreSQLConverter), PostgreSQL.Constants.FileName.PostgreSQL_Main, directory_Extension ?? string.Empty);
                nodePostgreSQLConverter = new NodePostgreSQLConverter(null);
            }

            serviceCollection.TryAddSingleton(nodePostgreSQLConverter);

            await Task.CompletedTask;
        }
    }
}
