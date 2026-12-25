using DiGi.GIS.Classes;
using DiGi.Node.WebAPI.Classes;
using DiGi.Node.WebAPI.Enums;
using System;
using System.Collections.Generic;

namespace DiGi.Node.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Compares the result of a machine for one building and radius with the server's own, and adds what it finds to the comparison of that machine (07 §6.2).
        /// </summary>
        /// <param name="nodeSolarComparison">The comparison of the machine.</param>
        /// <param name="buildingSolarRadiationResult_Node">The result of the machine.</param>
        /// <param name="buildingSolarRadiationResult_Server">The result of the server, or null when the server's solve gave none.</param>
        /// <param name="nodeSolarTolerances">The limits.</param>
        public static void CompareNodeSolarResults(this NodeSolarComparison nodeSolarComparison, BuildingSolarRadiationResult buildingSolarRadiationResult_Node, BuildingSolarRadiationResult? buildingSolarRadiationResult_Server, NodeSolarTolerances nodeSolarTolerances)
        {
            int countyId = buildingSolarRadiationResult_Node.CountyId;
            string? reference = buildingSolarRadiationResult_Node.Reference;
            double radius = buildingSolarRadiationResult_Node.Radius;

            Dictionary<string, SurfaceSolarRadiation> surfaceSolarRadiations_Server = new(StringComparer.Ordinal);
            foreach (SurfaceSolarRadiation surfaceSolarRadiation in buildingSolarRadiationResult_Server?.SurfaceSolarRadiations ?? [])
            {
                if (surfaceSolarRadiation.Reference is string surfaceReference)
                {
                    surfaceSolarRadiations_Server[surfaceReference] = surfaceSolarRadiation;
                }
            }

            List<SurfaceSolarRadiation> surfaceSolarRadiations_Node = buildingSolarRadiationResult_Node.SurfaceSolarRadiations ?? [];
            if (surfaceSolarRadiations_Server.Count == 0 || surfaceSolarRadiations_Node.Count != surfaceSolarRadiations_Server.Count)
            {
                Refuse(null, NodeSolarQuantity.SurfaceSet, surfaceSolarRadiations_Node.Count, surfaceSolarRadiations_Server.Count, 0);
                return;
            }

            double energy_Node = 0;
            double energy_Server = 0;
            foreach (SurfaceSolarRadiation surfaceSolarRadiation_Node in surfaceSolarRadiations_Node)
            {
                string? surfaceReference = surfaceSolarRadiation_Node.Reference;
                if (surfaceReference is null || !surfaceSolarRadiations_Server.TryGetValue(surfaceReference, out SurfaceSolarRadiation? surfaceSolarRadiation_Server))
                {
                    Refuse(surfaceReference, NodeSolarQuantity.SurfaceSet, null, null, 0);
                    continue;
                }

                byte[] bytes_Node = surfaceSolarRadiation_Node.ShadingFactors ?? [];
                byte[] bytes_Server = surfaceSolarRadiation_Server.ShadingFactors ?? [];
                if (bytes_Node.Length != bytes_Server.Length)
                {
                    Refuse(surfaceReference, NodeSolarQuantity.SurfaceSet, bytes_Node.Length, bytes_Server.Length, 0);
                    continue;
                }

                for (int i = 0; i < bytes_Node.Length; i++)
                {
                    int steps = Math.Abs(bytes_Node[i] - bytes_Server[i]);
                    Count(NodeSolarQuantity.ShadingFactor, steps > 0, surfaceReference, bytes_Node[i] / (double)byte.MaxValue, bytes_Server[i] / (double)byte.MaxValue, 0);
                    if (steps > nodeSolarTolerances.ShadingFactorSteps)
                    {
                        Refuse(surfaceReference, NodeSolarQuantity.ShadingFactor, bytes_Node[i] / (double)byte.MaxValue, bytes_Server[i] / (double)byte.MaxValue, nodeSolarTolerances.ShadingFactorSteps / (double)byte.MaxValue);
                    }
                }

                Visibility(surfaceSolarRadiation_Node.SkyVisibility, surfaceSolarRadiation_Server.SkyVisibility);
                Visibility(surfaceSolarRadiation_Node.GroundVisibility, surfaceSolarRadiation_Server.GroundVisibility);
                SurfaceValue(surfaceSolarRadiation_Node.Irradiation, surfaceSolarRadiation_Server.Irradiation);
                SurfaceValue(surfaceSolarRadiation_Node.IrradiationUnshaded, surfaceSolarRadiation_Server.IrradiationUnshaded);
                SurfaceValue(surfaceSolarRadiation_Node.Beam, surfaceSolarRadiation_Server.Beam);
                SurfaceValue(surfaceSolarRadiation_Node.Diffuse, surfaceSolarRadiation_Server.Diffuse);
                SurfaceValue(surfaceSolarRadiation_Node.Ground, surfaceSolarRadiation_Server.Ground);
                SurfaceValue(surfaceSolarRadiation_Node.Energy, surfaceSolarRadiation_Server.Energy);
                SurfaceValue(surfaceSolarRadiation_Node.Area, surfaceSolarRadiation_Server.Area);

                energy_Node += surfaceSolarRadiation_Node.Energy;
                energy_Server += surfaceSolarRadiation_Server.Energy;

                void Visibility(double value_Node, double value_Server)
                {
                    double difference = Math.Abs(value_Node - value_Server);
                    Count(NodeSolarQuantity.Visibility, difference > nodeSolarTolerances.Visibility_Percentile, surfaceReference, value_Node, value_Server, nodeSolarTolerances.Visibility_Percentile);
                    if (!(difference <= nodeSolarTolerances.Visibility_Maximum))
                    {
                        Refuse(surfaceReference, NodeSolarQuantity.Visibility, value_Node, value_Server, nodeSolarTolerances.Visibility_Maximum);
                    }
                }

                void SurfaceValue(double value_Node, double value_Server)
                {
                    double difference = Relative(value_Node, value_Server);
                    Count(NodeSolarQuantity.SurfaceValue, difference > nodeSolarTolerances.SurfaceValue_Percentile, surfaceReference, value_Node, value_Server, nodeSolarTolerances.SurfaceValue_Percentile);
                    if (!(difference <= nodeSolarTolerances.SurfaceValue_Maximum))
                    {
                        Refuse(surfaceReference, NodeSolarQuantity.SurfaceValue, value_Node, value_Server, nodeSolarTolerances.SurfaceValue_Maximum);
                    }
                }
            }

            Count(NodeSolarQuantity.BuildingEnergy, false, null, energy_Node, energy_Server, 0);
            if (!(Relative(energy_Node, energy_Server) <= nodeSolarTolerances.BuildingEnergy_Maximum))
            {
                Refuse(null, NodeSolarQuantity.BuildingEnergy, energy_Node, energy_Server, nodeSolarTolerances.BuildingEnergy_Maximum);
            }

            double Relative(double value_Node, double value_Server)
            {
                double difference = Math.Abs(value_Node - value_Server);
                return difference <= nodeSolarTolerances.NearZero ? 0 : difference / Math.Max(Math.Abs(value_Node), Math.Abs(value_Server));
            }

            void Count(NodeSolarQuantity nodeSolarQuantity, bool isExceeded, string? surfaceReference, double value_Node, double value_Server, double limit)
            {
                nodeSolarComparison.Counts[nodeSolarQuantity] = (nodeSolarComparison.Counts.TryGetValue(nodeSolarQuantity, out long count) ? count : 0) + 1;
                if (isExceeded)
                {
                    nodeSolarComparison.Counts_Exceeded[nodeSolarQuantity] = (nodeSolarComparison.Counts_Exceeded.TryGetValue(nodeSolarQuantity, out long count_Exceeded) ? count_Exceeded : 0) + 1;
                    // The first value is kept also within the hard limit, so a percentile disagreement has something to show.
                    if (nodeSolarComparison.Differences.Count == 0)
                    {
                        nodeSolarComparison.Differences.Add(new NodeSolarDifference(countyId, reference, radius, surfaceReference, nodeSolarQuantity, value_Node, value_Server, limit));
                    }
                }
            }

            void Refuse(string? surfaceReference, NodeSolarQuantity nodeSolarQuantity, double? value_Node, double? value_Server, double limit)
            {
                nodeSolarComparison.Count_Refused++;
                if (nodeSolarComparison.Differences.Count < 20)
                {
                    nodeSolarComparison.Differences.Add(new NodeSolarDifference(countyId, reference, radius, surfaceReference, nodeSolarQuantity, value_Node, value_Server, limit));
                }
            }
        }
    }
}
