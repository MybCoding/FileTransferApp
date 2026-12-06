# FileTransferApp v1.1.3 — Release Report

Release: https://github.com/MybCoding/FileTransferApp/releases/tag/FileTransferApp-v1.1.3
Site: https://mybcoding.github.io/FileTransferApp/

## Main Fix — «ذخیره» روی فایل دریافتی (Android)

روی گوشی، دکمهٔ **Save** برای بعضی فایل‌های دریافتی با پیام
«این فایل قابل ذخیره نیست / خطا در ذخیره فایل» شکست می‌خورد.

علت: مسیر ذخیره‌شده در `MessageModel.FilePath` یک مسیر نسبی/URI از MediaStore بود
(مثل `Download/FileTransferApp/...`)، پس `File.Exists` شکست می‌خورد و دستور ذخیره
قبل از هر کاری رد می‌شد.

اصلاح:
- پس از دریافت، همیشه یک نسخهٔ واقعی از فایل در پوشهٔ خصوصی اپ نگه داشته می‌شود و
  همان مسیر مطلق در `FilePath` قرار می‌گیرد.
- اگر ساخت آن نسخه ممکن نباشد، فایل موقت دریافت دیگر حذف نمی‌شود و به‌عنوان مسیر
  معتبر باقی می‌ماند.
- نتیجه: Open و Save روی هر فایل دریافتی (jpg / pdf / exe / zip / …) کار می‌کند.

## سایر تغییرات این نسخه

- **ذخیره‌سازی اندروید**: ذخیره در `Download/FileTransferApp/<فرستنده>/<دسته>`
  با MediaStore + SAF و پشتیبان داخلی اپ؛ نام‌گذاری امن و محدودسازی طول نام فایل.
- **بررسی فضای دیسک** قبل و در حین دریافت فایل (`DiskSpaceValidator`) تا ارسال روی
  حافظهٔ پر نصفه نماند.
- **دریافت قابل ادامه** (`IncomingTransferGuard`): انتقال‌های نیمه‌کاره در فایل‌های
  `.part` نگه داشته می‌شوند و بعد از قطع اتصال از همان‌جا ادامه پیدا می‌کنند
  (ویندوز و اندروید).
- **ویندوز**: پشتیبانی از «Send to / Open with» هنگام باز شدن اپ با یک فایل، و
  جلوگیری از ارسال اشتباه مسیر خود برنامه یا میانبرها.
- **جفت‌سازی/اتصال**: پایداری بیشتر در پیدا کردن دستگاه و reconnect.

## Build Outputs (`dist/`)

| File | Size (B) |
|---|---|
| `FileTransferApp-1.1.3-android-release.apk` | 55,134,955 |
| `FileTransferApp-1.1.3-android-release.apk.idsig` | 439,818 |
| `FileTransferApp-Setup-1.1.3.exe` | 33,667,350 |
| `FileTransferApp-Windows-v1.1.3.zip` | 47,517,317 |

## Verification

- **Android APK**: package `com.yazdani.filetransferapp`, `versionName=1.1.3`,
  `versionCode=5`, `targetSdk=34`, `minSdk=21`.
- **Signature**: same release key as v1.1.0–v1.1.2 —
  SHA-256 `40768c38630e93cba4149318d8cf605b6fcacac8e49609c3ffeb75efe66b134e`
  (نصب با `adb install -r` روی نسخهٔ قبلی بدون حذف داده‌ها انجام و تأیید شد).
- **Windows**: `dotnet publish -c Release -p:Platform=x64 -p:RuntimeIdentifier=win-x64`
  بدون خطا؛ نصب‌کننده با Inno Setup 6 ساخته شد.
- **تست دستی روی گوشی Galaxy A71**: دریافت jpg، pdf و exe از ویندوز و زدن Save —
  هر سه در `Download/FileTransferApp/BIME-ASIA1/...` ذخیره شدند.
