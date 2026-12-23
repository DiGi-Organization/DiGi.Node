using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Channels;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// Tells the service that a workflow may go on. A request only leaves the note here and does not wait for the work.
    /// <para>The notes are kept in memory alone. One that is lost with the process is made up for by the timer.</para>
    /// </summary>
    public class NodeWorkflowSignal
    {
        private readonly Channel<(Guid Id, bool IsJob)> channel = Channel.CreateUnbounded<(Guid Id, bool IsJob)>(new UnboundedChannelOptions() { SingleReader = true });
        private readonly HashSet<(Guid Id, bool IsJob)> ids_Pending = [];
        private readonly Lock @lock = new();

        /// <summary>
        /// Says that a workflow was started or may go on.
        /// </summary>
        /// <param name="workflowId">The workflow.</param>
        public void Signal(Guid workflowId)
        {
            Write((workflowId, false));
        }

        /// <summary>
        /// Says that a job ended. Whether it belongs to a workflow is looked up later.
        /// </summary>
        /// <param name="jobId">The job.</param>
        public void SignalJob(Guid jobId)
        {
            Write((jobId, true));
        }

        /// <summary>
        /// Reads the notes in their order, each once however often it was written meanwhile. For one reader.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The id of a workflow, or of a job.</returns>
        public async IAsyncEnumerable<(Guid Id, bool IsJob)> ReadAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach ((Guid Id, bool IsJob) note in channel.Reader.ReadAllAsync(cancellationToken))
            {
                // Taken off before the work, so a note written during it is read again.
                lock (@lock)
                {
                    ids_Pending.Remove(note);
                }

                yield return note;
            }
        }

        private void Write((Guid Id, bool IsJob) note)
        {
            lock (@lock)
            {
                if (ids_Pending.Add(note))
                {
                    channel.Writer.TryWrite(note);
                }
            }
        }
    }
}
