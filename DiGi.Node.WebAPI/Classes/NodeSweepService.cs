using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL.Classes;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The hosted timer of the web API (D26, 17 §7.2): every 60 seconds it runs one pass of <see cref="Modify.RunNodeSweepAsync"/>. It adds events only; status stays derived on read. A pass that fails is logged and the next one runs.
    /// </summary>
    public class NodeSweepService : BackgroundService
    {
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;
        private readonly NodeServiceState nodeServiceState;
        private readonly NodeSweepState nodeSweepState;
        private readonly NodeHeartbeatSignal nodeHeartbeatSignal;
        private readonly INodeMailSender nodeMailSender;
        private readonly TimeProvider timeProvider;
        private readonly NodeServerStepQueue nodeServerStepQueue;
        private readonly NodeArtifactDisk nodeArtifactDisk;
        private readonly IUserDirectory? userDirectory;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSweepService"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodeSweepState">Where the times of the passes are kept.</param>
        /// <param name="nodeHeartbeatSignal">The held heartbeats, to read which machines are connected.</param>
        /// <param name="nodeMailSender">The seam to the mail queue.</param>
        /// <param name="timeProvider">The clock.</param>
        /// <param name="nodeServerStepQueue">Where the steps wait that the server itself runs.</param>
        /// <param name="nodeArtifactDisk">The measure of the disk the artifacts lie on.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension.</param>
        public NodeSweepService(
            NodePostgreSQLConverter nodePostgreSQLConverter,
            NodeServiceState nodeServiceState,
            NodeSweepState nodeSweepState,
            NodeHeartbeatSignal nodeHeartbeatSignal,
            INodeMailSender nodeMailSender,
            TimeProvider timeProvider,
            NodeServerStepQueue nodeServerStepQueue,
            NodeArtifactDisk nodeArtifactDisk,
            IUserDirectory? userDirectory = null)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeServiceState = nodeServiceState;
            this.nodeSweepState = nodeSweepState;
            this.nodeHeartbeatSignal = nodeHeartbeatSignal;
            this.nodeMailSender = nodeMailSender;
            this.timeProvider = timeProvider;
            this.nodeServerStepQueue = nodeServerStepQueue;
            this.nodeArtifactDisk = nodeArtifactDisk;
            this.userDirectory = userDirectory;
        }

        /// <summary>
        /// Runs the passes until the host stops.
        /// </summary>
        /// <param name="stoppingToken">The token of the host.</param>
        /// <returns>A task that ends when the host stops.</returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // The start of the host does not wait for the first pass.
            await Task.Yield();

            using PeriodicTimer periodicTimer = new(DiGi.Node.Constants.Duration.SweepInterval, timeProvider);
            do
            {
                try
                {
                    await nodePostgreSQLConverter.RunNodeSweepAsync(nodeServiceState, nodeSweepState, nodeHeartbeatSignal, nodeMailSender, userDirectory, timeProvider, nodeServerStepQueue, nodeArtifactDisk, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception exception)
                {
                    Serilog.Modify.Log(exception, "{Type}: the sweep failed", nameof(NodeSweepService));
                }
            }
            while (await periodicTimer.WaitForNextTickAsync(stoppingToken));
        }
    }
}
