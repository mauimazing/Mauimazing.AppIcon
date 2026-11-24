# Mauimazing.AppIcon sample app

A small .NET MAUI app for Android and iOS that shows how to use Mauimazing.AppIcon and what it detects on your device. Use it to try the plugin before you add it to your own app, or to test changes to the library. It references the library source, so every change under `src/` shows up the next time you run it.

## What it shows

- **Icon switching support:** whether the app can change its icon on the device (`IAppIconSwitcher.IsSupported`), with a reason, for example "iOS only lets an app change its icon when the app declares at least one alternate icon".
- **API:** the calls the app makes and what they return on this device: the injected `IAppIconSwitcher`, the static `AppIconSwitcher.Default`, and a check that both return the same instance.
- **Device:** platform, OS version, model, idiom and whether it runs on a physical device or an emulator/simulator.

The interesting code is in two files:

| File | What it does |
| ---- | ------------ |
| [`MauiProgram.cs`](Mauimazing.AppIcon.Sample/MauiProgram.cs) | Registers the plugin with `UseMauimazingAppIcon()` |
| [`MainViewModel.cs`](Mauimazing.AppIcon.Sample/MainViewModel.cs) | Gets `IAppIconSwitcher` injected and reads `IsSupported` |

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

The sample uses a project reference so it always builds against the latest library source. In your own app, install the NuGet package instead:

```shell
dotnet add package Mauimazing.AppIcon
```

Then follow [Getting started](../README.md#getting-started) in the main README.
