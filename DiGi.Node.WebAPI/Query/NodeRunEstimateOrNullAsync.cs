using DiGi.Node.Classes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the estimate to store with a run that is being started. It must never keep the run from starting: after 15 s, or on a failure, the run goes without one.
        /// </summary>
        /// <param name="func">Makes the estimate.</param>
        /// <param name="cancellationToken">The token of the request.</param>
        /// <returns>The estimate, or null.</returns>
        public static async Task<NodeRunEstimate?> NodeRunEstimateOrNullAsync(Func<CancellationToken, Task<NodeRunEstimate?>> func, CancellationToken cancellationToken = default)
        {
            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(15));

            try
            {
                return await func(cancellationTokenSource.Token);
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                Serilog.Modify.Log(exception, "{Method}: a run starts without an estimate", nameof(NodeRunEstimateOrNullAsync));
                return null;
            }
        }
    }
}
