using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The pieces of the answer to a claim of a job (04 §4.1) that the job row does not carry: the package of the job, its execution rules, the limits and the reservation of the job, the owner as the claiming machine sees it, and the capabilities of the manifest.
    /// <para>Each piece is null when no row carries it.</para>
    /// </summary>
    public class NodeJobClaimDetails
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobClaimDetails"/> class.
        /// </summary>
        /// <param name="package">The package the job runs, or null when its row is missing.</param>
        /// <param name="execution">The execution rules of the package, or null when its row is missing.</param>
        /// <param name="limits">The limits of the job, or null when no row carries them.</param>
        /// <param name="reservation">What the job reserves of the machine budget, or null.</param>
        /// <param name="jobOwner">The account the job belongs to, as the claiming machine sees it, or null when the machine has no access row for that account.</param>
        /// <param name="capabilities">What the job may do, or null when the manifest declares none.</param>
        public NodeJobClaimDetails(DiGi.Node.Classes.NodePackageReference? package, DiGi.Node.Classes.PackageExecution? execution, DiGi.Node.Classes.NodeJobLimits? limits, DiGi.Node.Classes.NodeJobReservation? reservation, DiGi.Node.Classes.NodeJobOwner? jobOwner, IEnumerable<string>? capabilities)
        {
            Package = package;
            Execution = execution;
            Limits = limits;
            Reservation = reservation;
            JobOwner = jobOwner;
            Capabilities = capabilities is null ? null : [.. capabilities];
        }

        /// <summary>
        /// Gets the package the job runs: the SHA-256 of the ZIP, the trust level and the entry point of the manifest.
        /// </summary>
        public DiGi.Node.Classes.NodePackageReference? Package { get; }

        /// <summary>
        /// Gets the execution rules of the package: how often the job may run and whether it saves checkpoints.
        /// </summary>
        public DiGi.Node.Classes.PackageExecution? Execution { get; }

        /// <summary>
        /// Gets the limits of the job: its wall clock, memory, processor share and output.
        /// </summary>
        public DiGi.Node.Classes.NodeJobLimits? Limits { get; }

        /// <summary>
        /// Gets what the job reserves of the machine budget.
        /// </summary>
        public DiGi.Node.Classes.NodeJobReservation? Reservation { get; }

        /// <summary>
        /// Gets the account the job belongs to, as the claiming machine sees it: whether it owns the machine, its masked e-mail address, and its access grant.
        /// </summary>
        public DiGi.Node.Classes.NodeJobOwner? JobOwner { get; }

        /// <summary>
        /// Gets what the job may do: the capabilities of the manifest.
        /// </summary>
        public List<string>? Capabilities { get; }
    }
}
