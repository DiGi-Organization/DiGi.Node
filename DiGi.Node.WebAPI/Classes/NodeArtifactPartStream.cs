using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// Passes the body of a part through to its reader and on the way writes it to a file, counts it and hashes it, so a part is received, stored and unpacked in one pass without being kept in memory (18 §4.2).
    /// </summary>
    public sealed class NodeArtifactPartStream : Stream
    {
        private readonly Stream stream_Source;

        private readonly Stream stream_Target;

        private readonly long maxBytes;

        private readonly IncrementalHash incrementalHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);

        private uint lastBytes;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactPartStream"/> class.
        /// </summary>
        /// <param name="stream_Source">The body, which is left open.</param>
        /// <param name="stream_Target">The file, which is left open.</param>
        /// <param name="maxBytes">The most bytes that are taken.</param>
        public NodeArtifactPartStream(Stream stream_Source, Stream stream_Target, long maxBytes)
        {
            this.stream_Source = stream_Source;
            this.stream_Target = stream_Target;
            this.maxBytes = maxBytes;
        }

        /// <summary>
        /// Gets the number of bytes that passed.
        /// </summary>
        public long Count { get; private set; }

        /// <summary>
        /// Gets the last four bytes as a number. In a complete gzip stream they are its uncompressed size (RFC 1952 §2.3.1).
        /// </summary>
        public uint LastBytes => lastBytes;

        /// <summary>
        /// Gets the answer whether there was more than allowed; reading ends there.
        /// </summary>
        public bool IsTooLarge { get; private set; }

        /// <inheritdoc/>
        public override bool CanRead => true;

        /// <inheritdoc/>
        public override bool CanSeek => false;

        /// <inheritdoc/>
        public override bool CanWrite => false;

        /// <inheritdoc/>
        public override long Length => throw new NotSupportedException();

        /// <inheritdoc/>
        public override long Position { get => Count; set => throw new NotSupportedException(); }

        /// <summary>
        /// Gets the SHA-256 of the bytes that passed. It ends the hash, so it is asked once.
        /// </summary>
        /// <returns>The hash as lower-case hexadecimal digits.</returns>
        public string Sha256()
        {
            return System.Convert.ToHexStringLower(incrementalHash.GetHashAndReset());
        }

        /// <inheritdoc/>
        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            if (IsTooLarge)
            {
                return 0;
            }

            int result = await stream_Source.ReadAsync(buffer, cancellationToken);
            if (Count + result > maxBytes)
            {
                IsTooLarge = true;
                return 0;
            }

            ReadOnlyMemory<byte> readOnlyMemory = buffer[..result];
            Count += result;
            incrementalHash.AppendData(readOnlyMemory.Span);
            foreach (byte @byte in readOnlyMemory.Span[Math.Max(0, result - 4)..])
            {
                lastBytes = (lastBytes >> 8) | ((uint)@byte << 24);
            }

            await stream_Target.WriteAsync(readOnlyMemory, cancellationToken);
            return result;
        }

        /// <inheritdoc/>
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            return ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();
        }

        /// <inheritdoc/>
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        /// <inheritdoc/>
        public override void Flush()
        {
        }

        /// <inheritdoc/>
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        /// <inheritdoc/>
        public override void SetLength(long value) => throw new NotSupportedException();

        /// <inheritdoc/>
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                incrementalHash.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
