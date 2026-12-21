using DiGi.Node.Classes;
using DiGi.Node.WebAPI.Classes;
using System;
using System.Collections.Generic;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gives the values the derived status of a machine is read with now (04 §3): the version and build minimums of <c>Node.json</c>, the heartbeat settings and the start of the grace after a restart.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodeSettingResults">The effective settings for everybody.</param>
        /// <param name="now">The time the announced minimum version is judged against.</param>
        /// <returns>The values.</returns>
        public static NodeStatusOptions NodeStatusOptions(this NodeServiceState nodeServiceState, IEnumerable<NodeSettingResult>? nodeSettingResults, DateTimeOffset now)
        {
            NodeConfiguration nodeConfiguration = nodeServiceState.NodeConfiguration;

            NodeStatusOptions result = new()
            {
                MinimumVersion = nodeConfiguration.MinimumVersion(now),
                MinimumWindowsBuild = nodeConfiguration.MinimumWindowsBuild,
                ServerStartedAt = nodeServiceState.StartedAt,
                StartGraceSeconds = (int)DiGi.Node.Constants.Duration.StartGrace.TotalSeconds,
                LeaseSeconds = (int)DiGi.Node.Constants.Duration.Lease.TotalSeconds,
            };

            if (nodeSettingResults is not null)
            {
                foreach (NodeSettingResult nodeSettingResult in nodeSettingResults)
                {
                    switch (nodeSettingResult.Key)
                    {
                        case "heartbeat.maxWaitSeconds":
                            result.MaxWaitSeconds = (int)Math.Clamp(nodeSettingResult.Value, 0, int.MaxValue);
                            break;

                        case "heartbeat.nextSeconds":
                            result.NextHeartbeatSeconds = (int)Math.Clamp(nodeSettingResult.Value, 0, int.MaxValue);
                            break;
                    }
                }
            }

            return result;
        }
    }
}
