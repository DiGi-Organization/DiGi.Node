using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// One machine an account may use, with the account's own grant on it and what the machine holds now: the input of the machine list, the fit routes and the head start (04 §3.4, §6).
    /// </summary>
    public class NodeUserMachineResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserMachineResult"/> class.
        /// </summary>
        /// <param name="node">The machine as the server holds it, with everything its owner may see.</param>
        /// <param name="role">The role of the account on the machine.</param>
        /// <param name="isDefault">Whether it is the account's default machine (D58).</param>
        /// <param name="allowUserPackages">Whether the account's own scripts may run on it.</param>
        /// <param name="allowWrite">Whether the account allowed a script to write on it.</param>
        /// <param name="queuedJobs">The queued jobs that name the machine.</param>
        /// <param name="nodeJobs">The jobs the machine holds, interrupted ones included.</param>
        /// <param name="reservedThreads">The threads of the budget the running jobs hold.</param>
        /// <param name="reservedMemoryMiB">The memory of the budget the running jobs hold in MiB.</param>
        public NodeUserMachineResult(
            DiGi.Node.Classes.Node node,
            NodeAccessRole role,
            bool isDefault,
            bool allowUserPackages,
            bool allowWrite,
            int queuedJobs,
            List<NodeJob>? nodeJobs,
            int reservedThreads,
            int reservedMemoryMiB)
        {
            Node = node;
            Role = role;
            IsDefault = isDefault;
            AllowUserPackages = allowUserPackages;
            AllowWrite = allowWrite;
            QueuedJobs = queuedJobs;
            NodeJobs = nodeJobs ?? [];
            ReservedThreads = reservedThreads;
            ReservedMemoryMiB = reservedMemoryMiB;
        }

        /// <summary>
        /// Gets the machine as the server holds it, with everything its owner may see.
        /// </summary>
        public DiGi.Node.Classes.Node Node { get; }

        /// <summary>
        /// Gets the role of the account on the machine.
        /// </summary>
        public NodeAccessRole Role { get; }

        /// <summary>
        /// Gets the answer whether it is the account's default machine.
        /// </summary>
        public bool IsDefault { get; }

        /// <summary>
        /// Gets the answer whether the account's own scripts may run on the machine.
        /// </summary>
        public bool AllowUserPackages { get; }

        /// <summary>
        /// Gets the answer whether the account allowed a script to write on the machine.
        /// </summary>
        public bool AllowWrite { get; }

        /// <summary>
        /// Gets the number of queued jobs that name the machine.
        /// </summary>
        public int QueuedJobs { get; }

        /// <summary>
        /// Gets the jobs the machine holds, interrupted ones included.
        /// </summary>
        public List<NodeJob> NodeJobs { get; }

        /// <summary>
        /// Gets the number of jobs the machine runs now: claimed, running or waiting for a cancellation.
        /// </summary>
        public int RunningJobCount => NodeJobs.FindAll(x => x.Status is NodeJobStatus.Claimed or NodeJobStatus.Running or NodeJobStatus.CancelRequested).Count;

        /// <summary>
        /// Gets the threads of the budget the running jobs hold.
        /// </summary>
        public int ReservedThreads { get; }

        /// <summary>
        /// Gets the memory of the budget the running jobs hold in MiB.
        /// </summary>
        public int ReservedMemoryMiB { get; }
    }
}
