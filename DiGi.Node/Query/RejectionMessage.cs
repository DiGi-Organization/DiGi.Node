using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the first rule a manifest breaks. The publishing route and the tray both use it. It checks neither the signature nor the runtime API nor the capabilities, see <see cref="PackageVerificationResult"/>.
        /// </summary>
        /// <param name="packageManifest">The manifest.</param>
        /// <returns>The broken rule, or null when the manifest keeps them all.</returns>
        public static string? RejectionMessage(this PackageManifest? packageManifest)
        {
            if (packageManifest is null)
            {
                return "The manifest is missing";
            }

            if (string.IsNullOrWhiteSpace(packageManifest.Name) || string.IsNullOrWhiteSpace(packageManifest.Version))
            {
                return "The manifest has no name or version";
            }

            if (packageManifest.Trust is not (Enums.PackageTrust.System or Enums.PackageTrust.User))
            {
                return "The trust level is missing or unknown";
            }

            if (packageManifest.Kind is not (Enums.PackageKind.Step or Enums.PackageKind.Task or Enums.PackageKind.Library or Enums.PackageKind.Tool))
            {
                return "The kind is missing or unknown";
            }

            if (packageManifest.Sandbox is not (Enums.NodeSandboxMode.AppContainer or Enums.NodeSandboxMode.Lpac))
            {
                return "The sandbox is missing or unknown";
            }

            bool hasGpu = packageManifest.Capabilities?.Contains(Constants.Capability.Gpu) == true;
            if (hasGpu && packageManifest.Sandbox == Enums.NodeSandboxMode.Lpac)
            {
                return "The gpu capability does not work in the sandbox Lpac";
            }

            MachineRequirement? minimum = packageManifest.Requirements?.Minimum;
            if (!hasGpu && (minimum?.Gpu == true || minimum?.GpuMemoryMiB is not null))
            {
                return "The manifest requires a GPU without the gpu capability";
            }

            PackageLimits? packageLimits = packageManifest.Limits;
            if (packageLimits?.MemoryMiB is not > 0 || packageLimits.WallClockMinutes is not > 0)
            {
                return "The memory or wall-clock limit is missing";
            }

            if (packageLimits.WallClockMinutes > (packageManifest.Trust == Enums.PackageTrust.System ? Constants.Limit.SystemWallClockMinutes : Constants.Limit.UserWallClockMinutes))
            {
                return "The wall-clock limit is above what the trust level allows";
            }

            if (packageLimits.OutputMiB is <= 0 || (packageManifest.Kind == Enums.PackageKind.Step && packageLimits.OutputMiB is null))
            {
                return "The output limit of a step is missing";
            }

            if (packageLimits.MemoryMaxMiB is int memoryMaxMiB && (packageManifest.Trust != Enums.PackageTrust.System || memoryMaxMiB < packageLimits.MemoryMiB))
            {
                return "The raised memory limit is below the memory limit, or not allowed for the trust level";
            }

            PackageResources? packageResources = packageManifest.Resources;
            if (packageResources?.MinThreads is <= 0 || packageResources?.PreferredThreads is < 0 || packageResources?.Processes is <= 0)
            {
                return "The resources are out of range";
            }

            // Measured: in this sandbox no process can start another one (18 §12.1).
            if (packageResources?.Processes > 1 && packageManifest.Sandbox == Enums.NodeSandboxMode.Lpac)
            {
                return "More than one process does not work in the sandbox Lpac";
            }

            if (packageManifest.Kind != Enums.PackageKind.Step && (packageManifest.Inputs is not null || packageManifest.Outputs is not null || packageManifest.Tools is not null || packageManifest.TypeNames is not null || packageManifest.Map is not null))
            {
                return "Only a step has inputs, outputs, tools, type names and a map";
            }

            foreach (List<PackagePort>? packagePorts in new[] { packageManifest.Inputs, packageManifest.Outputs })
            {
                HashSet<string> names = new(StringComparer.Ordinal);
                foreach (PackagePort packagePort in packagePorts ?? [])
                {
                    if (packagePort.PortRejectionMessage() is string message)
                    {
                        return message;
                    }

                    if (!names.Add(packagePort.Name!))
                    {
                        return "Two inputs or two outputs have the same name";
                    }
                }
            }

            if (packageManifest.Map.MapRejectionMessage(packageManifest.Outputs) is string message_Map)
            {
                return message_Map;
            }

            if (packageManifest.Tools?.Any(x => x?.Split('@') is not { Length: 2 } parts || parts.Any(string.IsNullOrWhiteSpace)) == true)
            {
                return "A tool is not named as name@version";
            }

            if (packageManifest.TypeNames is { } typeNames && (typeNames.Any(x => TypeNames(x) is not { Count: 1 } parts || !string.Equals(parts[0], x, StringComparison.Ordinal)) || typeNames.Distinct(StringComparer.Ordinal).Count() != typeNames.Count))
            {
                return "A type name is missing, listed twice or not a plain full name";
            }

            List<PackageFile> packageFiles = packageManifest.Files ?? [];
            HashSet<string> paths = new(StringComparer.OrdinalIgnoreCase);
            foreach (PackageFile packageFile in packageFiles)
            {
                if (!IsPackagePathValid(packageFile.Path))
                {
                    return "A file path is not allowed";
                }

                if (!paths.Add(packageFile.Path!))
                {
                    return "Two file paths differ only in case or not at all";
                }

                if (packageFile.Size < 0 || packageFile.Sha256?.Length != 64 || packageFile.Sha256.Any(x => x is not ((>= '0' and <= '9') or (>= 'a' and <= 'f'))))
                {
                    return "A file has no valid size or SHA-256";
                }
            }

            bool needsEntryPoint = packageManifest.Kind is Enums.PackageKind.Step or Enums.PackageKind.Task;
            if (!needsEntryPoint)
            {
                return packageManifest.EntryPoint is null ? null : "A library or a tool has no entry point";
            }

            string entryPath = string.Concat(Constants.DirectoryName.Lib, "/", packageManifest.EntryPoint?.Assembly);
            if (string.IsNullOrWhiteSpace(packageManifest.EntryPoint?.Type) || !packageFiles.Any(x => string.Equals(x.Path, entryPath, StringComparison.Ordinal)))
            {
                return "The entry point is missing or not a file of the package";
            }

            return null;
        }

        /// <summary>
        /// Gets the first difference between a package file and its manifest: every listed file must be there once with its size and SHA-256, and nothing else but the manifest itself.
        /// <para>No more bytes of a file are read than the manifest states, so a compressed file cannot fill the memory or the disk.</para>
        /// </summary>
        /// <param name="packageManifest">The manifest, already checked by the other overload.</param>
        /// <param name="bytes">The signed bytes of the manifest.</param>
        /// <param name="stream">The package as a readable and seekable stream, which is left open.</param>
        /// <returns>The difference, or null when there is none.</returns>
        public static string? RejectionMessage(this PackageManifest? packageManifest, byte[]? bytes, Stream? stream)
        {
            if (packageManifest is null || bytes is null || stream is null || !stream.CanRead || !stream.CanSeek)
            {
                return "The package is missing";
            }

            try
            {
                stream.Position = 0;
                using ZipArchive zipArchive = new(stream, ZipArchiveMode.Read, leaveOpen: true);
                using SHA256 sHA256 = SHA256.Create();

                Dictionary<string, PackageFile> packageFiles = (packageManifest.Files ?? []).ToDictionary(x => x.Path ?? string.Empty, StringComparer.Ordinal);
                bool hasManifest = false;
                byte[] buffer = new byte[81920];

                foreach (ZipArchiveEntry zipArchiveEntry in zipArchive.Entries)
                {
                    bool isManifest = !hasManifest && string.Equals(zipArchiveEntry.FullName, Constants.FileName.Manifest, StringComparison.Ordinal);
                    PackageFile? packageFile = null;
                    if (!isManifest && !packageFiles.TryGetValue(zipArchiveEntry.FullName, out packageFile))
                    {
                        return "The package contains a file the manifest does not list, or one twice";
                    }

                    long size = packageFile?.Size ?? bytes.Length;
                    long count = 0;
                    sHA256.Initialize();
                    using (Stream stream_Entry = zipArchiveEntry.Open())
                    {
                        int read;
                        while (count <= size && (read = stream_Entry.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            count += read;
                            sHA256.TransformBlock(buffer, 0, read, null, 0);
                        }
                    }

                    sHA256.TransformFinalBlock(buffer, 0, 0);
                    byte[] hash = sHA256.Hash!;

                    if (packageFile is null)
                    {
                        using SHA256 sHA256_Manifest = SHA256.Create();
                        if (count != size || !hash.SequenceEqual(sHA256_Manifest.ComputeHash(bytes)))
                        {
                            return "The manifest in the package is not the signed one";
                        }

                        hasManifest = true;
                        continue;
                    }

                    if (count != size || !string.Equals(string.Concat(hash.Select(x => x.ToString("x2", System.Globalization.CultureInfo.InvariantCulture))), packageFile.Sha256, StringComparison.Ordinal))
                    {
                        return "A file differs from its size or SHA-256 in the manifest";
                    }

                    packageFiles.Remove(zipArchiveEntry.FullName);
                }

                return hasManifest && packageFiles.Count == 0 ? null : "The package lacks its manifest or a file the manifest lists";
            }
            catch (Exception exception) when (exception is InvalidDataException or IOException or ArgumentException or NotSupportedException)
            {
                return "The package cannot be read";
            }
        }

        /// <summary>
        /// Gets the reason why a release may not be installed over the running version. The signature of the index was checked before (<see cref="TryGetSignedContent"/>).
        /// </summary>
        /// <param name="nodeReleaseIndex">The index of the release.</param>
        /// <param name="version">The installed version.</param>
        /// <returns>The reason, or null when the release may be installed.</returns>
        public static string? RejectionMessage(this NodeReleaseIndex? nodeReleaseIndex, string? version)
        {
            if (nodeReleaseIndex is null)
            {
                return "The index is missing";
            }

            if (!IsVersionNewer(nodeReleaseIndex.Version, version))
            {
                return "The version is not higher than the installed one";
            }

            if (string.IsNullOrWhiteSpace(nodeReleaseIndex.Feed))
            {
                return "The index has no feed";
            }

            if (nodeReleaseIndex.Files is not { Count: > 0 } packageFiles)
            {
                return "The index lists no files";
            }

            // Windows does not tell two names apart that differ only in case, so one would replace the other.
            HashSet<string> paths = new(StringComparer.OrdinalIgnoreCase);
            foreach (PackageFile packageFile in packageFiles)
            {
                if (string.IsNullOrWhiteSpace(packageFile.Path) || packageFile.Size < 0 || packageFile.Sha256 is not { Length: 64 } sha256 || !sha256.All(x => x is (>= '0' and <= '9') or (>= 'a' and <= 'f')))
                {
                    return "The index has a file without a path, size or SHA-256";
                }

                if (!paths.Add(packageFile.Path!))
                {
                    return "The index lists a file twice";
                }
            }

            return null;
        }

        /// <summary>
        /// Gets the reason why a list of server keys may not replace the stored one. The signature of the list was checked before (<see cref="TryGetSignedContent"/>).
        /// </summary>
        /// <param name="packageKeyList">The list.</param>
        /// <param name="serial">The serial of the stored list, or 0 when there is none.</param>
        /// <param name="now">The current time.</param>
        /// <returns>The reason, or null when the list may be stored and used.</returns>
        public static string? RejectionMessage(this PackageKeyList? packageKeyList, int serial, DateTimeOffset now)
        {
            if (packageKeyList is null)
            {
                return "The key list is missing";
            }

            if (packageKeyList.Serial < 1)
            {
                return "The key list has no serial";
            }

            if (packageKeyList.Serial < serial)
            {
                return "The serial is lower than the stored one";
            }

            return packageKeyList.IsValid(now) ? null : "The key list is no longer valid";
        }
    }
}
