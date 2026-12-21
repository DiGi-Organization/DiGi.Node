using DiGi.Node.PostgreSQL.Classes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Ends the open operator alarm of a key (17 §3.6, D92), so that the condition may raise it again.
        /// <para>It never fails the caller: an alarm that could not be ended is logged and answers false.</para>
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="key">What the alarm is about, one of <see cref="DiGi.Node.Constants.AlarmKey"/>.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when an open alarm was ended; false when there was none or it could not be ended.</returns>
        public static async Task<bool> CloseNodeOperatorAlarmAsync(this NodePostgreSQLConverter? nodePostgreSQLConverter, string? key, CancellationToken cancellationToken = default)
        {
            if (nodePostgreSQLConverter is null)
            {
                return false;
            }

            try
            {
                return await nodePostgreSQLConverter.CloseNodeAlarmAsync(key, cancellationToken: cancellationToken) > 0;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Method}: the operator alarm {Key} could not be ended: {Exception}", nameof(CloseNodeOperatorAlarmAsync), key ?? string.Empty, exception.GetType().Name);
                return false;
            }
        }
    }
}
