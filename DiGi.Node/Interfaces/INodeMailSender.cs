using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Interfaces
{
    /// <summary>
    /// The seam to the mail queue (D40, 17 §7.2): it takes the events of an account that may be mailed. Combining, limits and retries happen behind it. Until the mail service exists, a sender that takes nothing is registered.
    /// </summary>
    public interface INodeMailSender
    {
        /// <summary>
        /// Takes the pending events of one account over into the mail queue.
        /// </summary>
        /// <param name="nodeUser">The account and its address.</param>
        /// <param name="nodeEvents">The events that are not mailed yet, oldest first.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The events the sender took, which are not handed to it again; null or empty for none.</returns>
        Task<List<Guid>?> SendAsync(NodeUser nodeUser, List<NodeEvent> nodeEvents, CancellationToken cancellationToken = default);
    }
}
