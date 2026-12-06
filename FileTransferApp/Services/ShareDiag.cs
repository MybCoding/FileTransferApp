using System.Diagnostics;

namespace FileTransferApp.Services
{
    /// <summary>
    /// لاگ تشخیصی مسیر اشتراک‌گذاری فایل. در Release، Debug.WriteLine حذف می‌شود؛
    /// این کلاس همان پیام را روی Android در logcat هم می‌نویسد تا مسیر Share
    /// قابل بررسی باشد. هیچ دادهٔ حساسی ثبت نمی‌شود (فقط نام/مسیر فایل و خطاها).
    /// </summary>
    public static class ShareDiag
    {
        public const string Tag = "FTAShare";

        public static void Log(string message)
        {
#if ANDROID
            try { Android.Util.Log.Info(Tag, message); } catch { }
#endif
            Debug.WriteLine($"[{Tag}] {message}");
        }

        public static void Error(string message)
        {
#if ANDROID
            try { Android.Util.Log.Error(Tag, message); } catch { }
#endif
            Debug.WriteLine($"[{Tag}] {message}");
        }
    }
}
