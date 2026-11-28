using System;
using CommunityToolkit.Maui;
using FFImageLoading.Maui;
using MauiIcons.Core;
using MauiIcons.Material;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.LifecycleEvents;
using Syncfusion.Maui.Toolkit.Hosting;
using maui_public_lib.utils;

namespace HeCai;

/// <summary>
/// iOS 宿主。原 Android 版 MauiProgram 用 AndroidLifecycleExtensions 注册 OnStop 保存数据，
/// iOS 上改用 iOS 生命周期（OnResignActivation / DidEnterBackground）保存。
/// </summary>
public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		MauiAppBuilder builder = MauiApp.CreateBuilder();

		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit(delegate(CommunityToolkit.Maui.Options options)
			{
				options.SetShouldEnableSnackbarOnWindows(true);
			})
			.ConfigureSyncfusionToolkit()
			.UseFFImageLoading()
			.UseMaterialMauiIcons()
			.UseMauiIconsCore(delegate(MauiIcons.Core.Options x)
			{
				x.SetDefaultIconSize(30.0);
				x.SetDefaultFontOverride(true);
			})
			.ConfigureFonts(delegate(IFontCollection fonts)
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				fonts.AddFont("MauiMaterialAssets.ttf", "MauiMaterialAssets");
			})
			.ConfigureLifecycleEvents(delegate(ILifecycleBuilder events)
			{
#if IOS
				events.AddiOS(delegate(Microsoft.Maui.LifecycleEvents.iOSLifecycleBuilder ios)
				{
					ios.OnResignActivation(delegate(UIKit.UIApplication app)
					{
						LivePlayerPrefs.Save();
					});
					ios.DidEnterBackground(delegate(UIKit.UIApplication app)
					{
						LivePlayerPrefs.Save();
					});
				});
#endif
			});

		return builder.Build();
	}
}
