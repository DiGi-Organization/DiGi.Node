using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// A server step that waits or runs: a step of a workflow, or the check of what a user uploaded (<c>server.upload</c>).
    /// </summary>
    public class NodeServerStepItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeServerStepItem"/> class for a step of a workflow.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="stepId">The step.</param>
        /// <param name="packageKey">The name and version of the server step.</param>
        public NodeServerStepItem(int userId, Guid workflowId, string stepId, string packageKey)
        {
            UserId = userId;
            Key = $"{workflowId:N}/{stepId}";
            WorkflowId = workflowId;
            StepId = stepId;
            PackageKey = packageKey;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeServerStepItem"/> class for an upload.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="uploadId">The upload.</param>
        /// <param name="func">Checks the upload and gives the answer for the user.</param>
        public NodeServerStepItem(int userId, Guid uploadId, Func<CancellationToken, Task<IActionResult>> func)
        {
            UserId = userId;
            Key = uploadId.ToString("N");
            PackageKey = DiGi.Node.Constants.ServerStep.Upload;
            Timeout = DiGi.Node.Constants.Duration.ServerUpload;
            Func = func;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeServerStepItem"/> class for work a request waits for.
        /// </summary>
        /// <param name="userId">The account that asked for it.</param>
        /// <param name="key">What names the work, so it waits only once.</param>
        /// <param name="packageKey">The name the work counts under when it fails.</param>
        /// <param name="timeout">The longest time it may take.</param>
        /// <param name="func">The work, which answers the request.</param>
        public NodeServerStepItem(int userId, string key, string packageKey, TimeSpan timeout, Func<CancellationToken, Task<IActionResult>> func)
        {
            UserId = userId;
            Key = key;
            PackageKey = packageKey;
            Timeout = timeout;
            Func = func;
        }

        /// <summary>
        /// Gets the account.
        /// </summary>
        public int UserId { get; }

        /// <summary>
        /// Gets what tells the item apart, so the same work never waits twice.
        /// </summary>
        public string Key { get; }

        /// <summary>
        /// Gets the name of the server step, with its version for a step of a workflow.
        /// </summary>
        public string PackageKey { get; }

        /// <summary>
        /// Gets the workflow, or null for an upload.
        /// </summary>
        public Guid? WorkflowId { get; }

        /// <summary>
        /// Gets the step of the workflow, or null for an upload.
        /// </summary>
        public string? StepId { get; }

        /// <summary>
        /// Gets the check of an upload, or null for a step of a workflow.
        /// </summary>
        public Func<CancellationToken, Task<IActionResult>>? Func { get; }

        /// <summary>
        /// Gets the longest time the work of <see cref="Func"/> may take; zero for a step of a workflow, which has its own.
        /// </summary>
        public TimeSpan Timeout { get; }

        /// <summary>
        /// Gets where the answer for the user appears; for a step of a workflow it ends with null.
        /// </summary>
        public TaskCompletionSource<IActionResult?> Completion { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
