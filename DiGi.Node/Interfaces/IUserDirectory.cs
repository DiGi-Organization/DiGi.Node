using DiGi.Node.Classes;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Interfaces
{
    /// <summary>
    /// The only way DiGi.Node reads accounts. It is implemented outside DiGi.Node, over the user database, so DiGi.Node never holds the connection to it.
    /// </summary>
    public interface IUserDirectory
    {
        /// <summary>
        /// Gets the account with an email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <param name="commandTimeout">The timeout of a database command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer, holding no account when there is no such account; null when the accounts could not be read, which says nothing about any account.</returns>
        Task<NodeUserResult?> TryGetUserAsync(string? email, int commandTimeout = 30, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the account with an identifier.
        /// </summary>
        /// <param name="userId">The identifier of the account.</param>
        /// <param name="commandTimeout">The timeout of a database command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer, holding no account when there is no such account; null when the accounts could not be read, which says nothing about any account.</returns>
        Task<NodeUserResult?> TryGetUserAsync(int userId, int commandTimeout = 30, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets those of the identifiers that belong to an existing account. This is the only answer from which an account is taken to be gone.
        /// </summary>
        /// <param name="userIds">The identifiers.</param>
        /// <param name="commandTimeout">The timeout of a database command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The existing identifiers, empty when none exists; null when they could not be read, which says nothing about any account.</returns>
        Task<List<int>?> ExistingUserIdsAsync(IEnumerable<int>? userIds, int commandTimeout = 30, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the answer whether an account may write shared data.
        /// </summary>
        /// <param name="userId">The identifier of the account.</param>
        /// <param name="commandTimeout">The timeout of a database command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the account may; false when it may not, does not exist or could not be read.</returns>
        Task<bool> IsSharedDataWriterAsync(int userId, int commandTimeout = 30, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the active personal access tokens of the node scopes: not revoked and not expired. A token itself is never part of the answer.
        /// </summary>
        /// <param name="userId">The account, or null for every account.</param>
        /// <param name="commandTimeout">The timeout of a database command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The tokens, empty when there is none; null when they could not be read, which says nothing about any token.</returns>
        Task<List<NodeAccessToken>?> NodeAccessTokensAsync(int? userId = null, int commandTimeout = 30, CancellationToken cancellationToken = default);
    }
}
