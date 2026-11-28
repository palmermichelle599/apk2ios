using Microsoft.Maui.Controls;
using maui_public_lib.utils;

namespace maui_public_lib.mvcs.service;

public class PageBase : ContentPage
{
	protected override void OnAppearing()
	{
		base.OnAppearing();
		SingleInstance<CurrentPageService>.Instance.CurrentPage = this;
	}
}
