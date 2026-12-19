using System.Diagnostics;

namespace FileTransferApp.Services
{
    /// <summary>
    /// لاگ تشخیصی مسیر انتقال/اشتراک‌گذاری فایل. در Release، Debug.WriteLine حذف می‌شود؛
    /// این کلاس همان پیام را روی Android در logcat (تگ FTAShare) و روی Windows در فایل
    /// %LOCALAPPDATA%\FileTransferApp\diag.log می‌نویسد تا خطاهای انتقال قابل بررسی باشند.
    /// هیچ دادهٔ حساسی ثبت نمی‌شود (فقط نام/اندازهٔ فایل، کدهای خطا و مقادیر فضای دیسک).
    /// </summary>
    public static class ShareDiag
    {
        public const string Tag = "FTAShare";

        public static void Log(string message) => Write("INFO", message);

        public static void Error(string message) => Write("ERROR", message);

        private static void Write(string level, string message)
        {
#if ANDROID
            try
            {
                if (level == "ERROR") Android.Util.Log.Error(Tag, message);
                else Android.Util.Log.Info(Tag, message);
            }
            catch { }
#endif
#if WINDOWS
            AppendToFile(level, message);
#endif
            Debug.WriteLine($"[{Tag}] {message}");
        }

#if WINDOWS
        private static readonly object _fileLock = new();
        private const long MaxLogBytes = 512 * 1024;

        private static void AppendToFile(string level, string message)
        {
            try
            {
                string dir = System.IO.Path.Combine(
                    System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData),
                    "FileTransferApp");
                System.IO.Directory.CreateDirectory(dir);
                string path = System.IO.Path.Combine(dir, "diag.log");
                lock (_fileLock)
                {
                    try
                    {
                        var info = new System.IO.FileInfo(path);
                        if (info.Exists && info.Length > MaxLogBytes)
                        {
                            string old = System.IO.Path.Combine(dir, "diag.old.log");
                            if (System.IO.File.Exists(old)) System.IO.File.Delete(old);
                            System.IO.File.Move(path, old);
                        }
                    }
                    catch { }
                    string line = $"{System.DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} {level} {message}{System.Environment.NewLine}";
                    System.IO.File.AppendAllText(path, line);
                }
            }
            catch { }
        }
#endif
    }
}
