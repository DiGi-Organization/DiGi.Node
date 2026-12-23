using DiGi.Node.WebAPI.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The server steps that wait (18 §7). The accounts take turns, so one with much work does not hold up the others, and only so many wait for each.
    /// <para>It is kept in memory alone. A step of a workflow that is lost with the process comes back with the timer, and an upload when it is committed again.</para>
    /// </summary>
    public class NodeServerStepQueue
    {
        private readonly TimeProvider timeProvider;
        private readonly Lock @lock = new();
        private readonly Channel<bool> channel = Channel.CreateUnbounded<bool>();
        private readonly Queue<int> userIds = new();
        private readonly Dictionary<int, Queue<NodeServerStepItem>> nodeServerStepItems_Waiting = [];
        private readonly Dictionary<string, (NodeServerStepItem NodeServerStepItem, DateTimeOffset? EndedAt)> nodeServerStepItems = new(StringComparer.Ordinal);

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeServerStepQueue"/> class.
        /// </summary>
        /// <param name="nodeServerSteps">The steps this server can run in a workflow.</param>
        /// <param name="timeProvider">The clock.</param>
        public NodeServerStepQueue(IEnumerable<INodeServerStep> nodeServerSteps, TimeProvider timeProvider)
        {
            this.timeProvider = timeProvider;
            NodeServerSteps = [.. nodeServerSteps];
        }

        /// <summary>
        /// Gets the steps this server can run in a workflow.
        /// </summary>
        public IReadOnlyList<INodeServerStep> NodeServerSteps { get; }

        /// <summary>
        /// Gets or sets how long a request waits for the answer about its upload before it is told to ask again. The tunnel gives up after 100 s without an answer (16 §8).
        /// </summary>
        public TimeSpan AnswerTimeout { get; set; } = TimeSpan.FromSeconds(60);

        /// <summary>
        /// Lets a step wait for its turn. One that waits, runs or whose answer nobody has read yet is given back instead of a second one.
        /// </summary>
        /// <param name="nodeServerStepItem">The step.</param>
        /// <param name="maxWaiting">How many may wait for the account.</param>
        /// <returns>The step that waits, or null when too many wait for the account already.</returns>
        public NodeServerStepItem? Enqueue(NodeServerStepItem nodeServerStepItem, long maxWaiting)
        {
            lock (@lock)
            {
                DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow() - DiGi.Node.Constants.Duration.ServerStepAnswer;
                foreach (string key in nodeServerStepItems.Where(x => x.Value.EndedAt < dateTimeOffset).Select(x => x.Key).ToList())
                {
                    nodeServerStepItems.Remove(key);
                }

                // The id of an upload is not secret enough to give its answer to another account.
                if (nodeServerStepItems.TryGetValue(nodeServerStepItem.Key, out (NodeServerStepItem NodeServerStepItem, DateTimeOffset? EndedAt) known) && known.NodeServerStepItem.UserId == nodeServerStepItem.UserId)
                {
                    return known.NodeServerStepItem;
                }

                if (!nodeServerStepItems_Waiting.TryGetValue(nodeServerStepItem.UserId, out Queue<NodeServerStepItem>? queue))
                {
                    queue = new Queue<NodeServerStepItem>();
                    nodeServerStepItems_Waiting[nodeServerStepItem.UserId] = queue;
                    userIds.Enqueue(nodeServerStepItem.UserId);
                }

                // An account with a queue has something waiting, so an empty new queue is always filled here.
                if (queue.Count > 0 && queue.Count >= maxWaiting)
                {
                    return null;
                }

                queue.Enqueue(nodeServerStepItem);
                nodeServerStepItems[nodeServerStepItem.Key] = (nodeServerStepItem, null);
            }

            channel.Writer.TryWrite(true);
            return nodeServerStepItem;
        }

        /// <summary>
        /// Finds a step that waits or runs, or the check of an upload whose answer nobody has read yet.
        /// </summary>
        /// <param name="key">What tells the step apart.</param>
        /// <param name="userId">The account; the step of another one is not found.</param>
        /// <returns>The step, or null.</returns>
        public NodeServerStepItem? Find(string key, int userId)
        {
            lock (@lock)
            {
                return nodeServerStepItems.TryGetValue(key, out (NodeServerStepItem NodeServerStepItem, DateTimeOffset? EndedAt) known) && known.NodeServerStepItem.UserId == userId ? known.NodeServerStepItem : null;
            }
        }

        /// <summary>
        /// Gives the steps in their turn: one of each account after the other. For one reader, which runs one step at a time and says <see cref="End"/> after each.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The steps.</returns>
        public async IAsyncEnumerable<NodeServerStepItem> ReadAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            // The channel holds one mark for each step that waits.
            await foreach (bool _ in channel.Reader.ReadAllAsync(cancellationToken))
            {
                NodeServerStepItem nodeServerStepItem;
                lock (@lock)
                {
                    int userId = userIds.Dequeue();
                    Queue<NodeServerStepItem> queue = nodeServerStepItems_Waiting[userId];
                    nodeServerStepItem = queue.Dequeue();
                    if (queue.Count == 0)
                    {
                        nodeServerStepItems_Waiting.Remove(userId);
                    }
                    else
                    {
                        userIds.Enqueue(userId);
                    }
                }

                yield return nodeServerStepItem;
            }
        }

        /// <summary>
        /// Says that a step ended. The answer about an upload is kept for a while, for a request that asks again.
        /// </summary>
        /// <param name="nodeServerStepItem">The step.</param>
        public void End(NodeServerStepItem nodeServerStepItem)
        {
            lock (@lock)
            {
                if (nodeServerStepItem.Func is null)
                {
                    nodeServerStepItems.Remove(nodeServerStepItem.Key);
                }
                else if (nodeServerStepItems.ContainsKey(nodeServerStepItem.Key))
                {
                    nodeServerStepItems[nodeServerStepItem.Key] = (nodeServerStepItem, timeProvider.GetUtcNow());
                }
            }
        }

        /// <summary>
        /// Forgets the answer about an upload once it was read, so a commit after a passing fault is a new try.
        /// </summary>
        /// <param name="nodeServerStepItem">The step, which has ended.</param>
        public void Forget(NodeServerStepItem nodeServerStepItem)
        {
            lock (@lock)
            {
                if (nodeServerStepItems.TryGetValue(nodeServerStepItem.Key, out (NodeServerStepItem NodeServerStepItem, DateTimeOffset? EndedAt) known) && ReferenceEquals(known.NodeServerStepItem, nodeServerStepItem))
                {
                    nodeServerStepItems.Remove(nodeServerStepItem.Key);
                }
            }
        }
    }
}
