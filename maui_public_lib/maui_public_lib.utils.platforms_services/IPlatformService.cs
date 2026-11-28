using Microsoft.Maui.Graphics;

namespace maui_public_lib.utils.platforms_services;

public interface IPlatformService
{
	void SetStatusBarColor(Color color);

	int getNavBarHeight();

	int getStatusBarHeight();

	bool isNavBarVisible();
}
