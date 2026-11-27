# Mauimazing.AppIcon

[![CI](https://github.com/mauimazing/Mauimazing.AppIcon/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.AppIcon/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Mauimazing.AppIcon.svg)](https://www.nuget.org/packages/Mauimazing.AppIcon)
[![.NET MAUI 10](https://img.shields.io/badge/.NET%20MAUI-10-512BD4.svg)](https://dotnet.microsoft.com/apps/maui)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/mauimazing/Mauimazing.AppIcon/blob/main/LICENSE)

Alternate app icons for .NET MAUI. One `IAppIconSwitcher` API to switch the home screen icon of your app at runtime, for seasonal, themed or premium icons. It works on Android and iOS.

## Features

- **One API for every platform.** Shared code uses `IAppIconSwitcher` and needs no `#if` blocks.
- **Icons declared once.** One `MauimazingAlternateIcon` item in the project file for each icon. The package writes the entries in `Info.plist` and in the Android app manifest for you.
- **Support detection.** `IsSupported` tells you whether the app can change its icon on the device, so you only show an icon picker where it works.
- **Checked names.** `AvailableIcons` lists the icons that the app declares, and `SetIconAsync` only passes those names to the system.
- **Dependency injection or static access.** Register with `UseMauimazingAppIcon()` and inject `IAppIconSwitcher`, or use `AppIconSwitcher.Default`.
- **No third-party dependencies.** The package depends only on .NET MAUI and is MIT licensed.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Installation

```shell
dotnet add package Mauimazing.AppIcon
```

## Getting started

Register the plugin in `MauiProgram.cs`:

```csharp
using Mauimazing.AppIcon;

builder
    .UseMauiApp<App>()
    .UseMauimazingAppIcon();
```

Then [declare your icons](#declare-your-icons), inject `IAppIconSwitcher` wherever you need it, and switch the icon:

```csharp
public class SettingsViewModel(IAppIconSwitcher appIconSwitcher)
{
    public bool ShowIconPicker => appIconSwitcher.IsSupported;

    public IReadOnlyList<string> Icons => appIconSwitcher.AvailableIcons;

    public Task UseIconAsync(string name) => appIconSwitcher.SetIconAsync(name);

    public Task UsePrimaryIconAsync() => appIconSwitcher.SetIconAsync(null);
}
```

If you don't use dependency injection, use the static `AppIconSwitcher.Default` instead:

```csharp
await AppIconSwitcher.Default.SetIconAsync("sunset");
```

## Declare your icons

An app can only switch to icons that are part of the app, so you declare them at build time.

1. Add one `MauimazingAlternateIcon` item for each alternate icon to the project file of your app. The primary icon of the app needs no item.

   ```xml
   <ItemGroup>
       <MauimazingAlternateIcon Include="sunset" />
       <MauimazingAlternateIcon Include="forest" />
   </ItemGroup>
   ```

   A name starts with a lowercase letter and has only lowercase letters, digits and underscores, like the names of .NET MAUI images. Other names fail the build with the error `MMAI0001`.

2. On iOS, add an app icon set with the same name to an asset catalog in `Platforms/iOS`. A 1024×1024 PNG is enough, because the build creates the other sizes:

   ```text
   Platforms/iOS/AppIcons.xcassets/
       Contents.json
       sunset.appiconset/
           Contents.json
           sunset.png
   ```

   `Contents.json` of the catalog:

   ```json
   {
     "info" : { "author" : "xcode", "version" : 1 }
   }
   ```

   `Contents.json` of the icon set:

   ```json
   {
     "images" : [
       { "filename" : "sunset.png", "idiom" : "universal", "platform" : "ios", "size" : "1024x1024" }
     ],
     "info" : { "author" : "xcode", "version" : 1 }
   }
   ```

3. On Android, add an icon resource with the same name to the `mipmap` folders in `Platforms/Android/Resources`. An [adaptive icon](https://developer.android.com/develop/ui/views/launch/icon_design_adaptive) is the usual choice:

   ```text
   Platforms/Android/Resources/
       mipmap-anydpi-v26/
           sunset.xml
       mipmap-mdpi/
           sunset.png
       mipmap-hdpi/
           sunset.png
       ...
   ```

   `sunset.xml`:

   ```xml
   <?xml version="1.0" encoding="utf-8"?>
   <adaptive-icon xmlns:android="http://schemas.android.com/apk/res/android">
       <background android:drawable="@color/sunset_background" />
       <foreground android:drawable="@mipmap/sunset_foreground" />
   </adaptive-icon>
   ```

   The PNG files are the icon on Android 7.1 and older, which has no adaptive icons: 48, 72, 96, 144 and 192 pixels for `mdpi`, `hdpi`, `xhdpi`, `xxhdpi` and `xxxhdpi`. You can leave them out when your app needs Android 8.0 (API 26) or newer.

The package does the rest when you build, so you edit neither `Info.plist` nor `AndroidManifest.xml`:

- **iOS:** it adds the icon sets to the app and lists them in `Info.plist` under `CFBundleAlternateIcons`. When an item has no icon set of the same name, the build fails with "Can't find the AlternateAppIcon".
- **Android:** it moves the home screen entry of your main activity to `activity-alias` elements in the app manifest: one for the primary icon, and one with `android:icon="@mipmap/<name>"` for each alternate icon. `MainLauncher = true` stays on your activity, and intents that name the activity work as before. When an item has no resource of the same name, the build fails with `APT2260` "resource mipmap/<name> not found".

### Build errors

| Error | What happened |
| --- | --- |
| `MMAI0001` | The name of an alternate icon isn't valid |
| `MMAI0002` | Android: the project sets `AndroidManifestMerger` to a value other than `manifestmerger.jar`, which is the default |
| `MMAI0003` | Android: the app has no launcher activity. Set `MainLauncher = true` on your main activity |
| `MMAI0004` | Android: the app has more than one launcher activity |
| `MMAI0005` | Android: the package couldn't move the home screen entry, because it doesn't work with the installed Android SDK. Please [report it](https://github.com/mauimazing/Mauimazing.AppIcon/issues) |

## Switch the icon

`SetIconAsync` takes the name of one of the `AvailableIcons`, or `null` for the primary icon of the app. `CurrentIcon` is the name of the icon that the app shows, or `null` for the primary icon. The system remembers the icon, so it's the same after the app restarts.

```csharp
if (appIconSwitcher.IsSupported && appIconSwitcher.CurrentIcon != "sunset")
{
    await appIconSwitcher.SetIconAsync("sunset");
}
```

- **No change, nothing happens.** When the name is already the current icon, `SetIconAsync` does nothing.
- **Any thread.** You can call `SetIconAsync` and read the properties from any thread.

### On iOS

- **iOS tells the user.** iOS shows an alert for every change, which the app can neither hide nor change. The task completes when the user has closed the alert. Until then, `CurrentIcon` is the icon from before the change.
- **The app has to be active.** iOS only changes the icon of an app that is active in the foreground, so call `SetIconAsync` from something the user does, not while the app starts.
- **One change at a time.** A second call while a change is in progress throws `InvalidOperationException`.

### On Android

- **Android doesn't tell the user.** There is no alert, and the task completes as soon as Android has taken the change.
- **Leaving the primary icon can close the app.** On recent Android versions, a change from the primary icon to an alternate icon closes the app when the user opened it with the primary icon, because Android removes the task of a home screen entry that goes away. Android 17 does this, and Android 9 doesn't. The process keeps running, and the user opens the app again with the new icon. Tell the user before you make this change. A change between alternate icons or back to the primary icon keeps the app open.
- **Removed icons are safe.** When an update of your app no longer declares the icon that a user has chosen, the package goes back to the primary icon after the update. It adds a broadcast receiver for `MY_PACKAGE_REPLACED` to the app manifest for this.
- **Run as before.** `dotnet build -t:Run` starts your main activity, whichever icon the app shows.

### Errors

`SetIconAsync` throws `ArgumentException` straight from the call, before it looks at the `CancellationToken`. Every other error comes through the task that it returns. With `await`, you catch both in the same place.

| Exception | What happened |
| --- | --- |
| `ArgumentException` | The app declares no alternate icon with that name |
| `FeatureNotSupportedException` | The app can't change its icon on this device. `IsSupported` is `false` |
| `InvalidOperationException` | On iOS, another change is still in progress, or the app isn't active in the foreground |
| `AppIconException` | The system couldn't change the icon. The message has the reason that the system gave |
| `OperationCanceledException` | The `CancellationToken` was canceled before the plugin asked the system. A change that the system has started can't be canceled |

## Platform support

| Platform     | Minimum version | Alternate app icons                                                       |
| ------------ | --------------- | ------------------------------------------------------------------------- |
| Android      | API 21          | `activity-alias` entries and `PackageManager.setComponentEnabledSetting`  |
| iOS          | 15.0            | `UIApplication.setAlternateIconName`                                      |
| Mac Catalyst | 15.0            | None                                                                      |
| Windows      | 10.0.17763.0    | None                                                                      |

Check `IAppIconSwitcher.IsSupported` before you show an icon picker:

- **Android and iOS:** `false` until the app declares at least one alternate icon.
- **Mac Catalyst:** `false`, because macOS reports that Mac Catalyst apps can't change their icon.
- **Windows:** always `false`.

## Sample app

The [`samples`](https://github.com/mauimazing/Mauimazing.AppIcon/tree/main/samples) folder has a .NET MAUI app for Android and iOS that uses the plugin and shows what it detects on your device. Clone the repository and run it to try the plugin before you add it to your own app:

```shell
dotnet build samples/Mauimazing.AppIcon.Sample -t:Run -f net10.0-android
dotnet build samples/Mauimazing.AppIcon.Sample -t:Run -f net10.0-ios
```

The [sample README](https://github.com/mauimazing/Mauimazing.AppIcon/blob/main/samples/README.md) lists the requirements and how to pick a device.

## Roadmap

- [x] Declare alternate icons once with a `MauimazingAlternateIcon` MSBuild item
- [x] Switch icons on iOS with `SetIconAsync`
- [x] `CurrentIcon` and `AvailableIcons`
- [x] Sample app with three icons
- [x] Switch icons on Android with generated `activity-alias` entries
- [ ] Generate the icon sizes from an SVG with the .NET MAUI icon pipeline

## Versioning and releases

Mauimazing.AppIcon follows [Semantic Versioning](https://semver.org). Releases are automated with [release-please](https://github.com/googleapis/release-please), and every release comes with release notes on the [releases page](https://github.com/mauimazing/Mauimazing.AppIcon/releases) and in `CHANGELOG.md`.

## Building from source

Requirements: the .NET SDK pinned in `global.json`, the .NET MAUI workload (`dotnet workload install maui`), and for iOS and Mac Catalyst the Xcode version that your workload requires.

```shell
dotnet build Mauimazing.AppIcon.slnx
dotnet test --project tests/Mauimazing.AppIcon.Tests
```

The Windows target only builds on Windows. Platform-specific code uses filename suffixes: `*.android.cs`, `*.ios.cs`, `*.maccatalyst.cs`, `*.macios.cs` (iOS and Mac Catalyst), `*.windows.cs` and `*.net.cs` (platform-neutral `net10.0`, used by the unit tests).

## Contributing

Contributions are welcome. PRs are squash-merged and the PR title becomes the commit message, so PR titles must follow [Conventional Commits](https://www.conventionalcommits.org): `feat: …` for new features, `fix: …` for bug fixes, and `feat!: …` for breaking changes. Other types such as `docs:`, `chore:`, `ci:`, `test:` and `refactor:` don't trigger a release.

release-please keeps a release PR with the next version and changelog up to date. Merging that PR publishes the package to NuGet.

## Support

Report bugs and request features in [GitHub Issues](https://github.com/mauimazing/Mauimazing.AppIcon/issues).

## License

[MIT](https://github.com/mauimazing/Mauimazing.AppIcon/blob/main/LICENSE) © mauimazing
