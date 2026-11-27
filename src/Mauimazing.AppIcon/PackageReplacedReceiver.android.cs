using Android.Content;

namespace Mauimazing.AppIcon;

[BroadcastReceiver(Name = "mauimazing.appicon.PackageReplacedReceiver", Enabled = true, Exported = false)]
[IntentFilter([Intent.ActionMyPackageReplaced])]
internal sealed class PackageReplacedReceiver : BroadcastReceiver
{
	public override void OnReceive(Context? context, Intent? intent)
	{
		if (!string.Equals(intent?.Action, Intent.ActionMyPackageReplaced, StringComparison.Ordinal))
		{
			return;
		}

		try
		{
			AppIconSwitcherImplementation.RepairLauncherAliases();
		}
		catch (Java.Lang.Exception)
		{
		}
	}
}
