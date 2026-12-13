# ASCIIPoker — modern Android

Native .NET 10 for Android port of the original Xamarin.Android application.
The original project and APK are unchanged. This project preserves the existing
C# poker implementation, Tandy typeface, sound effects and launcher artwork.
Legacy Google ads and Xamarin.Essentials were removed; sound preferences use
Android shared preferences. No network permissions are requested.

- Android 6.0+ (API 23), target Android 16 (API 36).
- ARM64 APK, version 2.2.1 (56).
- Package ID: com.asciipoker.asciipoker.
- Open Actions > Android APK > latest successful run > ASCIIPoker-Android-APK;
  extract the ZIP and sideload the APK.
- CI uses a debug signing key for testing. It is not a durable release key;
  uninstall an older differently signed build before installing (this erases
  its local game data). For future releases use a dedicated signing key stored
  in Actions secrets, not the historical keystore committed to this repository.

Local build: install .NET 10, Android workload, Android API 36 SDK and JDK 21,
then run `dotnet build ASCIIPoker.Android/ASCIIPoker.Android.csproj -c Release -t:SignAndroidPackage -r android-arm64`.
The APK is under bin/Release. Device testing remains necessary (layout, audio,
deal/bet/draw/fold, preferences and balance persistence).

## 2.2.1 layout update

Replace display-height allocations with measured-width/height font fitting, equal-weight card rows, intrinsic text heights and a scrollable game area. Betting and action controls stay visible below the game content. The layout recalculates when window size changes. Device validation is still required.
