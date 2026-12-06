using System;
using System.IO;
using System.Text;
using System.Threading;

namespace FileTransferApp.Services
{
    public static class IncomingTransferGuard
    {
        private static SemaphoreSlim _slotGate =
            new(TransferLimits.MaxConcurrentIncomingTransfers, TransferLimits.MaxConcurrentIncomingTransfers);

        // Partial transfers live here as "<peer>_<size>_<name>.part" so a dropped
        // connection can be continued instead of starting from zero.
        private const string PartialDirectoryName = "incoming";
        private const string PartialExtension = ".part";
        private const int MaxSegmentLength = 80;

        public static void Configure(int maxConcurrentTransfers)
        {
            if (maxConcurrentTransfers < 1) maxConcurrentTransfers = 1;
            var old = _slotGate;
            _slotGate = new SemaphoreSlim(maxConcurrentTransfers, maxConcurrentTransfers);
            try { old?.Dispose(); } catch { }
        }

        // Atomic Check + Reserve (no race between concurrent connections).
        public static bool TryReserveSlot() => _slotGate.Wait(0);

        public static void ReleaseSlot()
        {
            try { _slotGate.Release(); } catch (SemaphoreFullException) { }
        }

        public static string CreateTempPath(string cacheDirectory, string fileName)
            => Path.Combine(cacheDirectory, $"{Guid.NewGuid():N}_{fileName}");

        /// <summary>
        /// Deterministic path for an incoming transfer. The same peer sending the same
        /// file (same size) gets the same path, which is what makes resume possible.
        /// The name is sanitized so peer-supplied characters cannot break the path.
        /// </summary>
        public static string CreateResumeTempPath(string cacheDirectory, string peerKey, string fileName, long fileSize)
        {
            string directory = Path.Combine(cacheDirectory, PartialDirectoryName);
            Directory.CreateDirectory(directory);

            string safeName = SanitizeSegment(Path.GetFileName(fileName) ?? string.Empty);
            if (string.IsNullOrEmpty(safeName)) safeName = "file";

            string safeKey = SanitizeSegment(peerKey ?? string.Empty);
            if (string.IsNullOrEmpty(safeKey)) safeKey = "peer";

            long size = fileSize < 0 ? 0 : fileSize;
            return Path.Combine(directory, $"{safeKey}_{size}_{safeName}{PartialExtension}");
        }

        /// <summary>Removes partial files that were never resumed.</summary>
        public static void CleanupStalePartialFiles(string cacheDirectory, TimeSpan maxAge)
        {
            try
            {
                string directory = Path.Combine(cacheDirectory, PartialDirectoryName);
                if (!Directory.Exists(directory)) return;

                DateTime cutoffUtc = DateTime.UtcNow - maxAge;
                foreach (var file in Directory.EnumerateFiles(directory, "*" + PartialExtension))
                {
                    try
                    {
                        if (File.GetLastWriteTimeUtc(file) < cutoffUtc)
                            File.Delete(file);
                    }
                    catch { }
                }
            }
            catch { }
        }

        private static string SanitizeSegment(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;

            var invalid = Path.GetInvalidFileNameChars();
            var builder = new StringBuilder(value.Length);
            foreach (char ch in value)
            {
                builder.Append(Array.IndexOf(invalid, ch) >= 0 ? '_' : ch);
            }

            string result = builder.ToString().Trim().TrimEnd('.');
            return result.Length > MaxSegmentLength ? result.Substring(0, MaxSegmentLength) : result;
        }
    }
}
