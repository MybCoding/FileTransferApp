# FileTransferApp v1.1.4 — Release Report

Release: https://github.com/MybCoding/FileTransferApp/releases/tag/v1.1.4
Site: https://mybcoding.github.io/FileTransferApp/

## رفع کرش هنگام اشتراک‌گذاری از گالری (Android)

**مشکل:** وقتی برنامه باز بود و از داخل گالری (Share) فایل یا عکس را به FileTransferApp
می‌فرستادیم، برنامه کرش می‌کرد.

**علت:** `LaunchMode = SingleTop` فقط وقتی مانع ساخت نمونهٔ دوم Activity می‌شود که اپ
بالای صفحه باشد. هنگام Share از گالری، اپ در پس‌زمینه است، پس اندروید یک نمونهٔ دوم از
`MainActivity` می‌ساخت و MAUI در `OnPostCreate` با خطای
`System.InvalidOperationException: Window was already created` کرش می‌کرد.

**رفع:** `LaunchMode` به `SingleTask` تغییر کرد؛ اکنون همان نمونهٔ موجود اپ بالا می‌آید و
فایل از طریق `OnNewIntent` تحویل داده می‌شود.

**تست:** با گالری واقعی گوشی Galaxy A71 انجام شد:
- اپ بسته/باز، Share از گالری → بدون کرش، همان PID، دیالوگ «Incoming shared files» و
  ارسال با `final ACK=True`.
- اپ روی صفحهٔ چت باز، Share → ارسال مستقیم به همان دستگاه بدون پرسش و بدون کرش.

## رفع کرش نسخهٔ ویندوز ۱.۱.۳

نسخهٔ ۱.۱.۳ ویندوز هنگام اجرا بلافاصله بسته می‌شد (کد `0xC000027B`). علت: فایل
`Microsoft.Graphics.Canvas.dll` (Win2D که SkiaSharp روی WinUI به آن نیاز دارد) در خروجی
publish نیفتاده بود. فرایند انتشار ویندوز اصلاح شد (publish بدون `RuntimeIdentifier`)
و اکنون پکیج ۳۶۴ فایل کامل دارد و اجرای برنامه از پوشهٔ publish تست شد.

## سایر تغییرات (از ۱.۱.۳)

- رفع خطای دکمهٔ **Save** روی فایل‌های دریافتی اندروید.
- ذخیره‌سازی عمومی (MediaStore/SAF) + نسخهٔ پشتیبان داخلی و مسیر مطلق واقعی برای
  Open/Save.
- بررسی فضای دیسک و انتقال قابل ادامه با فایل‌های `.part`.

## Build Outputs (`dist/`)

| File | Size (B) |
|---|---|
| `FileTransferApp-1.1.4-android-release.apk` | 55,134,955 |
| `FileTransferApp-1.1.4-android-release.apk.idsig` | 439,818 |
| `FileTransferApp-Setup-1.1.4.exe` | 34,055,139 |
| `FileTransferApp-Windows-v1.1.4.zip` | 48,101,887 |

## Verification

- **Android APK**: `com.yazdani.filetransferapp`, `versionName=1.1.4`, `versionCode=6`,
  `targetSdk=34`, `minSdk=21`؛ امضا همان کلید نسخه‌های قبل
  (SHA-256 `40768c38630e93cba4149318d8cf605b6fcacac8e49609c3ffeb75efe66b134e`).
- **Windows**: publish و اجرای واقعی exe تست شد؛ نصب‌کننده با Inno Setup 6 ساخته شد.
