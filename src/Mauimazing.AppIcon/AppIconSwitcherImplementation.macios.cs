using CoreFoundation;

namespace Mauimazing.AppIcon;

internal sealed partial class AppIconSwitcherImplementation
{
	public bool IsSupported
	{
		get
		{
			if (NSThread.IsMain)
			{
				return UIApplication.SharedApplication.SupportsAlternateIcons;
			}

			var isSupported = false;
			DispatchQueue.MainQueue.DispatchSync(() => isSupported = UIApplication.SharedApplication.SupportsAlternateIcons);

			return isSupported;
		}
	}
}
