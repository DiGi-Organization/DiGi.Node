using DiGi.Node.PostgreSQL.Classes;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// Brings workflows forward in the background, one after the other, as soon as one was started or one of its jobs ended (18 §5.3).
    /// </summary>
    public class NodeWorkflowService : BackgroundService
    {
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;
        private readonly NodeServiceState nodeServiceState;
        private readonly NodeHeartbeatSignal nodeHeartbeatSignal;
        private readonly NodeWorkflowSignal nodeWorkflowSignal;
        private readonly TimeProvider timeProvider;
        private readonly NodeServerStepQueue nodeServerStepQueue;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowService"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodeHeartbeatSignal">The held heartbeats, woken when jobs were made or cancelled.</param>
        /// <param name="nodeWorkflowSignal">The notes about workflows that may go on.</param>
        /// <param name="timeProvider">The clock.</param>
        /// <param name="nodeServerStepQueue">Where the steps wait that the server itself runs.</param>
        public NodeWorkflowService(NodePostgreSQLConverter nodePostgreSQLConverter, NodeServiceState nodeServiceState, NodeHeartbeatSignal nodeHeartbeatSignal, NodeWorkflowSignal nodeWorkflowSignal, TimeProvider timeProvider, NodeServerStepQueue nodeServerStepQueue)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeServiceState = nodeServiceState;
            this.nodeHeartbeatSignal = nodeHeartbeatSignal;
            this.nodeWorkflowSignal = nodeWorkflowSignal;
            this.timeProvider = timeProvider;
            this.nodeServerStepQueue = nodeServerStepQueue;
        }

        /// <summary>
        /// Works through the notes until the host stops.
        /// </summary>
        /// <param name="stoppingToken">The token of the host.</param>
        /// <returns>A task that ends when the host stops.</returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Yield();

            await foreach ((Guid id, bool isJob) in nodeWorkflowSignal.ReadAllAsync(stoppingToken))
            {
                try
                {
                    Guid? workflowId = isJob ? await nodePostgreSQLConverter.NodeJobWorkflowIdAsync(id, cancellationToken: stoppingToken) : id;
                    if (workflowId is not null)
                    {
                        await nodePostgreSQLConverter.RunNodeWorkflowAsync(nodeServiceState, nodeHeartbeatSignal, nodeServerStepQueue, timeProvider, workflowId.Value, stoppingToken);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception exception)
                {
                    // The timer tries again.
                    Serilog.Modify.Log(exception, "{Type}: a workflow could not be advanced", nameof(NodeWorkflowService));
                }
            }
        }
    }
}
