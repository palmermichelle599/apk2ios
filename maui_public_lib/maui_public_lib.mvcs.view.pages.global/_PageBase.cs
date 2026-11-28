using Microsoft.Maui.Controls;

namespace maui_public_lib.mvcs.view.pages.global;

public class _PageBase : ContentPage
{
	protected async void handlerBackLastPage(object sender, TappedEventArgs e)
	{
		await Shell.Current.GoToAsync((ShellNavigationState)(".."), true);
	}
}
