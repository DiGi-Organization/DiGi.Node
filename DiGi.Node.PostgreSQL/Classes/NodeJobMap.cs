using DiGi.Node.Classes;
using System;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// What the server needs to read the map file of a job (25 §5.2): the declaration, the file and the inputs the file may name buildings of.
    /// </summary>
    public class NodeJobMap
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobMap"/> class.
        /// </summary>
        /// <param name="workflowId">The workflow of the job.</param>
        /// <param name="packageMap">The map the signed manifest of the job's package declares.</param>
        /// <param name="sha256">The artifact of the output the map names, or null when the job gave none.</param>
        /// <param name="sha256s_Input">The artifacts of objects the job read.</param>
        public NodeJobMap(Guid workflowId, PackageMap packageMap, string? sha256, IReadOnlyList<string> sha256s_Input)
        {
            WorkflowId = workflowId;
            PackageMap = packageMap;
            Sha256 = sha256;
            Sha256s_Input = sha256s_Input;
        }

        /// <summary>
        /// Gets the workflow of the job.
        /// </summary>
        public Guid WorkflowId { get; }

        /// <summary>
        /// Gets the map the signed manifest declares.
        /// </summary>
        public PackageMap PackageMap { get; }

        /// <summary>
        /// Gets the artifact of the output the map names, or null when the job gave none.
        /// </summary>
        public string? Sha256 { get; }

        /// <summary>
        /// Gets the artifacts of objects the job read.
        /// </summary>
        public IReadOnlyList<string> Sha256s_Input { get; }
    }
}
