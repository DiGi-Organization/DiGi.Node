using DiGi.Node.Classes;
using DiGi.Node.Enums;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// Who asks for a run or a cancel, derived from the credential and never from the body (19 §7).
    /// </summary>
    public class NodeRunCaller
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunCaller"/> class.
        /// </summary>
        /// <param name="nodeUserResult">The account, holding none without a credential; null when it cannot be read.</param>
        /// <param name="nodeJobCreator">The user, the AI Assistant or an access token; null for an unknown value of the subject header.</param>
        /// <param name="accessTokenIdentity">The access token, or null for a session.</param>
        public NodeRunCaller(NodeUserResult? nodeUserResult, NodeJobCreator? nodeJobCreator, DiGi.WebAPI.Classes.AccessTokenIdentity? accessTokenIdentity)
        {
            NodeUserResult = nodeUserResult;
            CreatedBy = nodeJobCreator;
            AccessTokenIdentity = accessTokenIdentity;
        }

        /// <summary>
        /// Gets the account, holding none without a credential; null when it cannot be read.
        /// </summary>
        public NodeUserResult? NodeUserResult { get; }

        /// <summary>
        /// Gets who asks; null for an unknown value of the subject header.
        /// </summary>
        public NodeJobCreator? CreatedBy { get; }

        /// <summary>
        /// Gets the access token, or null for a session.
        /// </summary>
        public DiGi.WebAPI.Classes.AccessTokenIdentity? AccessTokenIdentity { get; }
    }
}
