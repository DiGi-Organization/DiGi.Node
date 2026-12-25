using DiGi.Node.PostgreSQL.Classes;
using System.Collections.Generic;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// One result artifact of a batch that passed the checks of its elements: where it came from, and which of its results may be compared and stored. The values stay in the artifact, so a large batch does not have to fit in memory.
    /// </summary>
    public class NodeSolarBatchItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSolarBatchItem"/> class.
        /// </summary>
        /// <param name="nodeServerStepSourceResult">The job that produced the artifact.</param>
        /// <param name="sha256_Tile">The tile of the server that the job solved.</param>
        /// <param name="sha256_EPWFile">The weather file of the server that the job solved with.</param>
        public NodeSolarBatchItem(NodeServerStepSourceResult nodeServerStepSourceResult, string sha256_Tile, string sha256_EPWFile)
        {
            Source = nodeServerStepSourceResult;
            Sha256_Tile = sha256_Tile;
            Sha256_EPWFile = sha256_EPWFile;
        }

        /// <summary>
        /// Gets the results that passed the checks: for the place of each in the artifact, its building and radius.
        /// </summary>
        public Dictionary<int, (string Reference, double Radius)> Results { get; } = [];

        /// <summary>
        /// Gets the weather file of the server that the job solved with.
        /// </summary>
        public string Sha256_EPWFile { get; }

        /// <summary>
        /// Gets the tile of the server that the job solved.
        /// </summary>
        public string Sha256_Tile { get; }

        /// <summary>
        /// Gets the job that produced the artifact.
        /// </summary>
        public NodeServerStepSourceResult Source { get; }
    }
}
