using System;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The job of a workflow that produced an artifact a server step was given: which machine ran it, with which values and from which inputs. A sink trusts this and never what the artifact says about itself (07 §6).
    /// </summary>
    public class NodeServerStepSourceResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeServerStepSourceResult"/> class.
        /// </summary>
        /// <param name="sha256">The produced artifact.</param>
        /// <param name="jobId">The job of the workflow that holds it.</param>
        /// <param name="nodeId">The machine that computed it, or null when it is not known.</param>
        /// <param name="inputJson">What the job was given, as stored.</param>
        /// <param name="sha256s_Input">The artifacts the job took.</param>
        /// <param name="solverVersion">The solver version the script of the job declares, or null.</param>
        /// <param name="email">The e-mail of the account that started the workflow.</param>
        public NodeServerStepSourceResult(string sha256, Guid jobId, Guid? nodeId, string inputJson, IReadOnlyList<string> sha256s_Input, int? solverVersion, string email)
        {
            Email = email;
            Sha256 = sha256;
            JobId = jobId;
            NodeId = nodeId;
            InputJson = inputJson;
            Sha256s_Input = sha256s_Input;
            SolverVersion = solverVersion;
        }

        /// <summary>
        /// Gets the e-mail of the account that started the workflow.
        /// </summary>
        public string Email { get; }

        /// <summary>
        /// Gets what the job was given, as stored: a <c>NodeStepRequest</c>.
        /// </summary>
        public string InputJson { get; }

        /// <summary>
        /// Gets the job of the workflow that holds the artifact.
        /// </summary>
        public Guid JobId { get; }

        /// <summary>
        /// Gets the machine that computed the artifact. For a result taken from an earlier run it is the machine of that run; null when that run is no longer known.
        /// </summary>
        public Guid? NodeId { get; }

        /// <summary>
        /// Gets the produced artifact.
        /// </summary>
        public string Sha256 { get; }

        /// <summary>
        /// Gets the artifacts the job took.
        /// </summary>
        public IReadOnlyList<string> Sha256s_Input { get; }

        /// <summary>
        /// Gets the solver version the script of the job declares, or null when it declares none.
        /// </summary>
        public int? SolverVersion { get; }
    }
}
