using DiGi.Node.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The mail sender of phase 1: it takes nothing, so <c>node.event.emailed_at</c> stays <c>NULL</c> (D40).
    /// </summary>
    public class NodeNullMailSender : INodeMailSender
    {
        /// <summary>
        /// Takes no event.
        /// </summary>
        /// <param name="nodeUser">The account and its address.</param>
        /// <param name="nodeEvents">The events that are not mailed yet.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>Null.</returns>
        public Task<List<Guid>?> SendAsync(NodeUser nodeUser, List<NodeEvent> nodeEvents, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<List<Guid>?>(null);
        }
    }
}
