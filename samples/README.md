# Mauimazing.AppIcon sample app

A small .NET MAUI app for Android and iOS that shows how to use Mauimazing.AppIcon and what it detects on your device. Use it to try the plugin before you add it to your own app, or to test changes to the library. It references the library source, so every change under `src/` shows up the next time you run it.

## What it shows

- **Icon switching support:** whether the app can change its icon on the device (`IAppIconSwitcher.IsSupported`), with a reason when it can't.
- **Icons:** the primary icon and the three alternate icons that the app declares (`AvailableIcons`), which one the app shows (`CurrentIcon`), and a button for each that switches to it (`SetIconAsync`).
- **API:** the calls the app makes and what they return on this device: the injected `IAppIconSwitcher`, the static `AppIconSwitcher.Default`, and a check that both return the same instance.
- **Device:** platform, OS version, model, idiom and whether it runs on a physical device or an emulator/simulator.

The interesting code is in these places:

| File | What it does |
| ---- | ------------ |
| [`Mauimazing.AppIcon.Sample.csproj`](Mauimazing.AppIcon.Sample/Mauimazing.AppIcon.Sample.csproj) | Declares the alternate icons `forest`, `midnight` and `sunset` with `MauimazingAlternateIcon` items. Each item has a `File` and a `Color`, and the package makes the icon in every size for Android and iOS from them. On Android, a `ForegroundScale` keeps the turtle inside the part of an adaptive icon that the home screen shows |
| [`Resources/AppIcon/appiconfg.svg`](Mauimazing.AppIcon.Sample/Resources/AppIcon/appiconfg.svg) | Is the `File` of all three alternate icons: the foreground of the primary icon, which each icon puts on another background colour |
| [`MauiProgram.cs`](Mauimazing.AppIcon.Sample/MauiProgram.cs) | Registers the plugin with `UseMauimazingAppIcon()` |
| [`MainViewModel.cs`](Mauimazing.AppIcon.Sample/MainViewModel.cs) | Gets `IAppIconSwitcher` injected, lists the icons and switches between them |

On Android, open the app with its home screen icon to see what your users get: on recent Android versions, the change from the primary icon to an alternate icon closes the app, and the home screen shows the new icon. When you start the app with `dotnet build -t:Run`, it stays open, because the command starts the main activity and not the home screen entry.

## Requirements

- The .NET SDK pinned in [`global.json`](../global.json) and the MAUI workload: `dotnet workload install maui`
- **Android:** the Android SDK, plus an emulator or a phone with USB debugging enabled
- **iOS:** a Mac with the Xcode version your MAUI workload requires

## Run it

Run these commands from the repository root. You can also open `Mauimazing.AppIcon.slnx` in Visual Studio, Rider or VS Code, pick `Mauimazing.AppIcon.Sample` as the startup project, and choose a device.

### Android

Start an emulator or connect a phone, then run:

```shell
dotnet build samples/Mauimazing.AppIcon.Sample -t:Run -f net10.0-android
```

If more than one device is connected, choose one with `adb devices` and add `-p:AdbTarget=-s%20<serial>`.

### iOS Simulator

```shell
dotnet build samples/Mauimazing.AppIcon.Sample -t:Run -f net10.0-ios
```

The app opens in the default simulator. To pick a different one, find its UDID with `xcrun simctl list devices` and add `-p:_DeviceName=:v2:udid=<UDID>`.

## Troubleshooting

- **Android: `XA0137` (`run-as` failed) or "Activity class does not exist".** Unlock the emulator or phone and run again. Android doesn't create app data or start new apps until the device has been unlocked once after boot.
- **iOS: "This version of .NET for iOS requires Xcode …".** Your Xcode doesn't match the installed iOS workload. Install the Xcode version from the message, or update the workload with `dotnet workload update`.

## Using the plugin in your own app

The sample uses a project reference so it always builds against the latest library source, and imports the build targets of the package by hand at the end of its project file. In your own app, install the NuGet package instead, which brings the build targets along:

```shell
dotnet add package Com.Mauimazing.AppIcon
```

Then follow [Installation](../README.md#installation) and [Usage](../README.md#usage) in the main README.
