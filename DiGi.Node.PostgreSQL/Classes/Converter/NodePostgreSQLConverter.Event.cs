using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    public partial class NodePostgreSQLConverter
    {
        /// <summary>
        /// Reads the activity feed of an account: its own events, newest first, after a cursor or before one, narrowed by machine, job and category.
        /// </summary>
        /// <param name="userId">The identifier of the account that is told.</param>
        /// <param name="after">The serial after which events are read, or null for the newest ones.</param>
        /// <param name="take">How many events at most, up to <see cref="DiGi.Node.Constants.Limit.MaxTake"/>.</param>
        /// <param name="nodeId">The machine the events are about, or null.</param>
        /// <param name="jobId">The job the events are about, or null.</param>
        /// <param name="nodeEventCategory">The category of the events, or null.</param>
        /// <param name="excludeSecurity">True to leave out the events of severity Security, as for a personal access token.</param>
        /// <param name="before">The <c>OlderCursor</c> of a page, to read the events older than it, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The events with the cursor to continue from and the one of the older events; null without a connection.</returns>
        public async Task<NodeEventsResult?> NodeUserEventsAsync(
            int userId,
            long? after = null,
            int take = DiGi.Node.Constants.Limit.DefaultTake,
            Guid? nodeId = null,
            Guid? jobId = null,
            NodeEventCategory? nodeEventCategory = null,
            bool excludeSecurity = false,
            string? before = null,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeUserEventsAsync(npgsqlConnection, userId, after, take, nodeId, jobId, nodeEventCategory, excludeSecurity, before, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the events about one machine as its tray may show them, oldest first, after a cursor.
        /// </summary>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="after">The serial after which events are read, or null for all.</param>
        /// <param name="take">How many events at most, up to <see cref="DiGi.Node.Constants.Limit.MaxTake"/>.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The events with the cursor to continue from; null without a connection.</returns>
        public async Task<NodeEventsResult?> NodeMachineEventsAsync(Guid nodeId, long? after = null, int take = DiGi.Node.Constants.Limit.DefaultTake, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeMachineEventsAsync(npgsqlConnection, nodeId, after, take, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads what the bell of an account shows: the events that wait, whether one pins the bell and whether the page should keep asking.
        /// </summary>
        /// <param name="userId">The identifier of the account.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The summary; null without a connection.</returns>
        public async Task<NodeEventSummaryResult?> NodeEventSummaryAsync(int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeEventSummaryAsync(npgsqlConnection, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Says whether an account knows the machine and the job a feed is filtered by.
        /// </summary>
        /// <param name="userId">The identifier of the account.</param>
        /// <param name="nodeId">The machine, or null.</param>
        /// <param name="jobId">The job, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when every id given is known to the account, false when one is not; null when it could not be read or without a connection.</returns>
        public async Task<bool?> HasNodeEventSubjectAsync(int userId, Guid? nodeId, Guid? jobId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.HasNodeEventSubjectAsync(npgsqlConnection, userId, nodeId, jobId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Marks events of an account as read, by their ids or up to a time; an id that is not the account's is ignored.
        /// </summary>
        /// <param name="userId">The identifier of the account that reads.</param>
        /// <param name="ids">The ids of the events to mark, or null.</param>
        /// <param name="upTo">The time up to which every event of the account is marked, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of events that were marked; -1 without a connection.</returns>
        public async Task<int> MarkNodeEventsReadAsync(int userId, IEnumerable<Guid>? ids, DateTimeOffset? upTo, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return -1;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.MarkNodeEventsReadAsync(npgsqlConnection, userId, ids, upTo, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the notification preferences that count for an account: the stored ones over the defaults, with the channels that cannot be muted on.
        /// </summary>
        /// <param name="userId">The identifier of the account.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>One preference per category; null without a connection.</returns>
        public async Task<List<NodeNotificationPreference>?> NodeNotificationPreferencesAsync(int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeNotificationPreferencesAsync(npgsqlConnection, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Stores the notification preferences of an account for the categories given and reads back what counts for it afterwards.
        /// </summary>
        /// <param name="userId">The identifier of the account.</param>
        /// <param name="nodeNotificationPreferences">The preferences to store, one per category.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>One preference per category after the change; null without a connection.</returns>
        public async Task<List<NodeNotificationPreference>?> SetNodeNotificationPreferencesAsync(int userId, IEnumerable<NodeNotificationPreference>? nodeNotificationPreferences, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            if (!await DiGi.Node.PostgreSQL.Modify.SetNodeNotificationPreferencesAsync(npgsqlConnection, userId, nodeNotificationPreferences, commandTimeout, cancellationToken))
            {
                return null;
            }

            return await DiGi.Node.PostgreSQL.Query.NodeNotificationPreferencesAsync(npgsqlConnection, userId, commandTimeout, cancellationToken);
        }
    }
}
