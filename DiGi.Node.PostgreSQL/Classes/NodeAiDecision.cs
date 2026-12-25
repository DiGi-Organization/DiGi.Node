using DiGi.Node.Classes;
using DiGi.Node.Enums;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// What the pause switch and the permissions answer for one run an AI model asks for.
    /// </summary>
    public class NodeAiDecision
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAiDecision"/> class.
        /// </summary>
        /// <param name="isPaused">Whether all AI models of the account are paused.</param>
        /// <param name="permission">The answer.</param>
        /// <param name="nodePermissionRule">The rule that gave the answer, or null.</param>
        /// <param name="sharedData">Whether the run, once allowed, may change shared data.</param>
        /// <param name="nodePermissionSettings">The permissions of the subject, or null when they cannot be read.</param>
        public NodeAiDecision(bool isPaused, NodePermission permission, NodePermissionRule? nodePermissionRule, bool sharedData, NodePermissionSettings? nodePermissionSettings)
        {
            IsPaused = isPaused;
            Permission = permission;
            Rule = nodePermissionRule;
            SharedData = sharedData;
            Settings = nodePermissionSettings;
        }

        /// <summary>
        /// Gets whether all AI models of the account are paused.
        /// </summary>
        public bool IsPaused { get; }

        /// <summary>
        /// Gets the answer.
        /// </summary>
        public NodePermission Permission { get; }

        /// <summary>
        /// Gets the rule that gave the answer, or null.
        /// </summary>
        public NodePermissionRule? Rule { get; }

        /// <summary>
        /// Gets whether the run, once allowed, may change shared data.
        /// </summary>
        public bool SharedData { get; }

        /// <summary>
        /// Gets the permissions of the subject, or null when they cannot be read.
        /// </summary>
        public NodePermissionSettings? Settings { get; }
    }
}
