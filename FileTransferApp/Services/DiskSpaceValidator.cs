using System;
using System.IO;

namespace FileTransferApp.Services
{
    public static class DiskSpaceValidator
    {
        // Android sets this to a StatFs-based provider (exact cache partition).
        public static Func<long>? CacheFreeSpaceProvider { get; set; }

        // Android sets this to a StatFs-based provider (shared/external storage).
        public static Func<long>? SharedStorageFreeSpaceProvider { get; set; }

        // Windows sets this to the final Downloads folder path.
        public static Func<string>? FinalDownloadPathProvider { get; set; }

        // How many copies the platform writes into the final storage location.
        // Android writes two (public MediaStore/SAF copy + app-private fallback copy),
        // Windows writes one. The free-space gate must require all of them.
        public static int FinalStorageCopyCount { get; set; } = 1;

        public static long GetAvailableFreeSpace(string? directoryPath)
        {
            if (string.IsNullOrWhiteSpace(directoryPath)) return -1;
            try
            {
                string? root = Path.GetPathRoot(directoryPath);
                if (string.IsNullOrEmpty(root)) return -1;
                var drive = new DriveInfo(root);
                return drive.IsReady ? drive.AvailableFreeSpace : -1;
            }
            catch
            {
                return -1;
            }
        }

        public static long GetCacheFreeSpace(string fallbackDirectory)
        {
            try
            {
                if (CacheFreeSpaceProvider != null)
                {
                    long value = CacheFreeSpaceProvider();
                    if (value >= 0) return value;
                }
            }
            catch { }

            return GetAvailableFreeSpace(fallbackDirectory);
        }

        public static bool HasSufficientSpace(string directoryPath, long requiredBytes, out long availableBytes)
        {
            availableBytes = GetAvailableFreeSpace(directoryPath);
            if (availableBytes < 0) return false;
            return requiredBytes <= availableBytes;
        }

        public static bool TryComputeRequiredSpace(long fileSize, long safetyMargin, out long requiredBytes)
            => TryComputeRequiredSpace(fileSize, safetyMargin, 1, out requiredBytes);

        public static bool TryComputeRequiredSpace(long fileSize, long safetyMargin, int copyCount, out long requiredBytes)
        {
            requiredBytes = 0;
            if (fileSize < 0 || safetyMargin < 0) return false;
            if (copyCount < 1) copyCount = 1;

            // fileSize * copyCount must not overflow before adding the margin.
            if (fileSize > long.MaxValue / copyCount) return false;
            long copiesBytes = fileSize * copyCount;

            if (copiesBytes > long.MaxValue - safetyMargin) return false;
            requiredBytes = copiesBytes + safetyMargin;
            return true;
        }

        /// <summary>Smallest reserve kept free on a receiver, even for a tiny file.</summary>
        public const long ReserveFloorBytes = 64L * 1024 * 1024; // 64 MB

        /// <summary>
        /// Space required to receive one file: every copy the platform will write plus a
        /// safety reserve. The reserve grows with the file (2x the copies) and is clamped
        /// between 64 MB and <paramref name="maxReserve"/> (the configured 1 GB margin), so
        /// small files can still be received on a nearly full disk while large files keep
        /// a real margin. Returns false only on arithmetic overflow / negative input.
        /// </summary>
        public static bool TryComputeReceiveRequiredSpace(long fileSize, long maxReserve, int copyCount, out long requiredBytes, out long reserveBytes)
        {
            requiredBytes = 0;
            reserveBytes = 0;
            if (fileSize < 0 || maxReserve < 0) return false;
            if (copyCount < 1) copyCount = 1;

            if (fileSize > long.MaxValue / copyCount) return false;
            long copiesBytes = fileSize * copyCount;

            long floor = Math.Min(maxReserve, ReserveFloorBytes);
            long scaled = copiesBytes > long.MaxValue / 2 ? long.MaxValue : copiesBytes * 2;
            long wanted = Math.Max(floor, scaled);
            reserveBytes = Math.Min(maxReserve, wanted);

            if (copiesBytes > long.MaxValue - reserveBytes) return false;
            requiredBytes = copiesBytes + reserveBytes;
            return true;
        }

        public static long GetFinalStorageFreeSpace()
        {
            try
            {
                if (FinalDownloadPathProvider != null)
                {
                    string path = FinalDownloadPathProvider();
                    if (!string.IsNullOrWhiteSpace(path))
                    {
                        long free = GetAvailableFreeSpace(path);
                        if (free >= 0) return free;
                    }
                }

                if (SharedStorageFreeSpaceProvider != null)
                    return SharedStorageFreeSpaceProvider();
            }
            catch { }

            return -1;
        }
    }
}
