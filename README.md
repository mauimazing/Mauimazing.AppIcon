# Mauimazing.AppIcon

[![CI](https://github.com/mauimazing/Mauimazing.AppIcon/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.AppIcon/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Mauimazing.AppIcon.svg)](https://www.nuget.org/packages/Mauimazing.AppIcon)
[![.NET MAUI 10](https://img.shields.io/badge/.NET%20MAUI-10-512BD4.svg)](https://dotnet.microsoft.com/apps/maui)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/mauimazing/Mauimazing.AppIcon/blob/main/LICENSE)

Alternate app icons for .NET MAUI. One `IAppIconSwitcher` API to switch the home screen icon of your app at runtime, for seasonal, themed or premium icons, on Android and iOS.

## Features

- **One API for every platform.** Shared code uses `IAppIconSwitcher` and needs no `#if` blocks.
- **Support detection.** `IsSupported` tells you whether the app can change its icon on the device, so you only show an icon picker where it works.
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

Then inject `IAppIconSwitcher` wherever you need it:

```csharp
public class SettingsViewModel(IAppIconSwitcher appIconSwitcher)
{
    public bool ShowIconPicker => appIconSwitcher.IsSupported;
}
```

If you don't use dependency injection, use the static `AppIconSwitcher.Default` instead.

## Platform support

| Platform     | Minimum version | Alternate app icons                  |
| ------------ | --------------- | ------------------------------------ |
| Android      | API 21          | Launcher entries (`activity-alias`)  |
| iOS          | 15.0            | `UIApplication.setAlternateIconName` |
| Mac Catalyst | 15.0            | None                                 |
| Windows      | 10.0.17763.0    | None                                 |

Check `IAppIconSwitcher.IsSupported` before you show an icon picker:

- **iOS:** `false` until the app declares at least one alternate icon.
- **Android:** always `true`.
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

- [ ] Declare alternate icons once with a `MauimazingAlternateIcon` MSBuild item
- [ ] Switch icons on iOS with `SetIconAsync`
- [ ] Switch icons on Android with generated `activity-alias` entries
- [ ] `CurrentIcon` and `AvailableIcons`
- [ ] Sample app with three icons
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
