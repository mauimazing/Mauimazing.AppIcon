# Mauimazing.AppIcon

[![NuGet](https://img.shields.io/nuget/v/Com.Mauimazing.AppIcon)](https://www.nuget.org/packages/Com.Mauimazing.AppIcon)
[![CI](https://github.com/mauimazing/Mauimazing.AppIcon/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.AppIcon/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/mauimazing/Mauimazing.AppIcon/blob/main/LICENSE)

Alternate app icons for .NET MAUI. One `IAppIconSwitcher` API to switch the home screen icon of your app at runtime, for seasonal, themed or premium icons. It works on Android and iOS.
Learn more at [mauimazing.com/docs/plugins/app-icon](https://mauimazing.com/docs/plugins/app-icon).

[![Plugins for .NET MAUI. One API for Android, iOS, Mac Catalyst and Windows. Get started.](https://raw.githubusercontent.com/mauimazing/Mauimazing.AppIcon/main/assets/readme-banner-lagoon.svg)](https://mauimazing.com/)

## Features

- **One API for every platform.** Shared code uses `IAppIconSwitcher` and needs no `#if` blocks.
- **Icons declared once.** One `MauimazingAlternateIcon` item in the project file for each icon. The package writes the entries in `Info.plist` and in the Android app manifest for you.
- **Icons from one image.** Give an icon an SVG, and the package makes every size for Android and iOS with the .NET MAUI image pipeline, like `MauiIcon` does for the primary icon.
- **Support detection.** `IsSupported` tells you whether the app can change its icon on the device, so you only show an icon picker where it works.
- **Checked names.** `AvailableIcons` lists the icons that the app declares, and `SetIconAsync` only passes those names to the system.
- **Dependency injection or static access.** Register with `UseMauimazingAppIcon()` and inject `IAppIconSwitcher`, or use `AppIconSwitcher.Default`.
- **No third-party dependencies.** The package depends only on .NET MAUI and is MIT licensed.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Compatibility

| Plugin | .NET MAUI | Android                | iOS          | Mac Catalyst | Windows              |
| ------ | --------- | ---------------------- | ------------ | ------------ | -------------------- |
| 0.x    | 10        | 5.0 (API 21) and later | 15 and later | 15 and later | 10.0.17763 and later |

An app can change its icon on Android and iOS, once it declares at least one alternate icon. On Mac Catalyst and Windows the package builds and `IsSupported` is `false`.

## Demo

The [`samples`](https://github.com/mauimazing/Mauimazing.AppIcon/tree/main/samples) folder has a .NET MAUI app for Android and iOS with three alternate icons made from one SVG, and a button for each that switches to it. The [sample README](https://github.com/mauimazing/Mauimazing.AppIcon/blob/main/samples/README.md) lists the requirements and how to pick a device.

## Guides

- [Declare icons](https://mauimazing.com/docs/plugins/app-icon/declare-icons), from one image or from assets that you make yourself
- [Switch icons](https://mauimazing.com/docs/plugins/app-icon/switch-icons), what Android and iOS do on a change
- [Installation](https://mauimazing.com/docs/plugins/app-icon/installation), the registration, the first icon and the notes for each platform

## Installation

```shell
dotnet add package Com.Mauimazing.AppIcon
```

Register the plugin in `MauiProgram.cs`:

```csharp
using Mauimazing.AppIcon;

builder
    .UseMauiApp<App>()
    .UseMauimazingAppIcon();
```

Then add one `MauimazingAlternateIcon` item for each alternate icon to the project file of your app. `Include` is the name that you pass to `SetIconAsync`, and `File` is the image that the package makes the icon from, in every size that Android and iOS need:

```xml
<ItemGroup>
    <MauimazingAlternateIcon Include="sunset" File="Resources\AppIcon\sunset.svg" />
    <MauimazingAlternateIcon Include="forest" File="Resources\AppIcon\forest.svg" />
</ItemGroup>
```

The package writes the entries in `Info.plist` and in the Android app manifest when you build, so you edit neither file.

## Usage

### Switch the icon

Inject `IAppIconSwitcher` and pass the name of one of the `AvailableIcons`, or `null` for the primary icon. The system remembers the icon, so it's the same after the app restarts:

```csharp
if (appIconSwitcher.IsSupported && appIconSwitcher.CurrentIcon != "sunset")
{
    await appIconSwitcher.SetIconAsync("sunset");
}
```

iOS shows an alert for every change, and the task completes when the user has closed it. Android shows none, and on recent versions a change away from the primary icon can close the app, so tell the user before you make it.

### Build an icon picker

`IsSupported`, `AvailableIcons` and `CurrentIcon` are all that a picker needs:

```csharp
public class SettingsViewModel(IAppIconSwitcher appIconSwitcher)
{
    public bool ShowIconPicker => appIconSwitcher.IsSupported;

    public IReadOnlyList<string> Icons => appIconSwitcher.AvailableIcons;

    public Task UseIconAsync(string name) => appIconSwitcher.SetIconAsync(name);

    public Task UsePrimaryIconAsync() => appIconSwitcher.SetIconAsync(null);
}
```

### Make several icons from one logo

The item takes the metadata of `MauiIcon`, so one logo with a transparent background is enough for several icons:

```xml
<ItemGroup>
    <MauimazingAlternateIcon Include="sunset" File="Resources\AppIcon\logo.svg" Color="#E8590C" />
    <MauimazingAlternateIcon Include="forest" File="Resources\AppIcon\logo.svg" Color="#2B8A3E" />
</ItemGroup>
```

Leave out `File` when you bring the icon in the formats of the platforms yourself, for example for dark and tinted variants on iOS.

### Handle errors

`SetIconAsync` throws `ArgumentException` for a name that the app doesn't declare, `FeatureNotSupportedException` when `IsSupported` is `false`, and `AppIconException` when the system can't change the icon. With `await`, you catch all of them in the same place.

### Use it without dependency injection

`AppIconSwitcher.Default` is the same instance that dependency injection resolves:

```csharp
await AppIconSwitcher.Default.SetIconAsync("sunset");
```

## Documentation

See [mauimazing.com/docs/plugins/app-icon](https://mauimazing.com/docs/plugins/app-icon) for the methods, the item metadata, the build errors and what each platform does on a change.

## Development

You need the .NET SDK pinned in `global.json`, the .NET MAUI workload (`dotnet workload install maui`) and, for iOS and Mac Catalyst, the Xcode version that the workload requires. The Windows target only builds on Windows.

```shell
dotnet build Mauimazing.AppIcon.slnx
dotnet test --project tests/Mauimazing.AppIcon.Tests
```

Platform code is split by filename suffix: `*.android.cs`, `*.ios.cs`, `*.maccatalyst.cs`, `*.macios.cs` for iOS and Mac Catalyst, `*.windows.cs`, and `*.net.cs` for the plain `net10.0` target that the unit tests run. The MSBuild targets that ship in the package are in `src/Mauimazing.AppIcon/buildTransitive`.

Pull requests are squash-merged, so the title follows [Conventional Commits](https://www.conventionalcommits.org): `feat:` and `fix:` cause a release, `docs:`, `chore:`, `ci:`, `test:` and `refactor:` don't. [release-please](https://github.com/googleapis/release-please) keeps a release pull request with the next version and the changelog, and merging it publishes the package to NuGet. The versions follow [Semantic Versioning](https://semver.org) and are listed on the [releases page](https://github.com/mauimazing/Mauimazing.AppIcon/releases).

Report bugs and request features in [GitHub Issues](https://github.com/mauimazing/Mauimazing.AppIcon/issues).

## License

See [LICENSE](https://github.com/mauimazing/Mauimazing.AppIcon/blob/main/LICENSE).
