using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// Runs the work of one server step on a few threads of below-normal priority, because the production database runs on the same machine (18 §7, D88).
    /// </summary>
    public sealed class NodeServerStepScheduler : TaskScheduler, IDisposable
    {
        private readonly BlockingCollection<Task> tasks = [];

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeServerStepScheduler"/> class and starts its threads.
        /// </summary>
        /// <param name="threadCount">The number of threads, which is the number of processors the step can use.</param>
        public NodeServerStepScheduler(int threadCount)
        {
            MaximumConcurrencyLevel = Math.Max(1, threadCount);
            for (int i = 0; i < MaximumConcurrencyLevel; i++)
            {
                Thread thread = new(Run)
                {
                    IsBackground = true,
                    Name = nameof(NodeServerStepScheduler),
                    Priority = ThreadPriority.BelowNormal,
                };
                thread.Start();
            }
        }

        /// <summary>
        /// Gets the number of threads.
        /// </summary>
        public override int MaximumConcurrencyLevel { get; }

        /// <summary>
        /// Lets the threads end once they have done what waits.
        /// </summary>
        public void Dispose()
        {
            tasks.CompleteAdding();
        }

        /// <summary>
        /// Gets the tasks that wait, for a debugger.
        /// </summary>
        /// <returns>The tasks.</returns>
        protected override IEnumerable<Task> GetScheduledTasks()
        {
            return tasks.ToArray();
        }

        /// <summary>
        /// Lets a task wait for a thread.
        /// </summary>
        /// <param name="task">The task.</param>
        protected override void QueueTask(Task task)
        {
            tasks.Add(task);
        }

        /// <summary>
        /// Runs a task at once when a thread of this scheduler asks for it.
        /// </summary>
        /// <param name="task">The task.</param>
        /// <param name="taskWasPreviouslyQueued">True when it waits already.</param>
        /// <returns>True when it ran.</returns>
        protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
        {
            return Current == this && TryExecuteTask(task);
        }

        private void Run()
        {
            foreach (Task task in tasks.GetConsumingEnumerable())
            {
                TryExecuteTask(task);
            }
        }
    }
}
