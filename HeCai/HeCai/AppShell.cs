using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Threading;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using HeCai.mvcs.view.pages;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using maui_public_lib.mvcs.view.pages;

namespace HeCai;

[XamlFilePath("AppShell.xaml")]
public class AppShell : Shell
{
	private int num;

	private static bool isFirst = true;

	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("WebViewPage", typeof(WebViewPage));
		Routing.RegisterRoute("MoreMenu", typeof(MoreMenu));
		Routing.RegisterRoute("SettingPage", typeof(SettingPage));
		InfoRegSumbitPage.RegisterRouteList();
		Routing.RegisterRoute("VersionInfoPage", typeof(VersionInfoPage));
		Routing.RegisterRoute("TmToolStatisticationModeResultPage", typeof(TmToolStatisticationModeResultPage));
		Routing.RegisterRoute("NotePage", typeof(NotePage));
		Routing.RegisterRoute("LotteryTypeListPage", typeof(LotteryTypeListPage));
		Routing.RegisterRoute("LotterSingleListPage", typeof(LotterSingleListPage));
	}

	protected override void OnNavigating(ShellNavigatingEventArgs args)
	{
		base.OnNavigating(args);
		ShellNavigationState target = args.Target;
		_ = args.Current;
		if (string.IsNullOrEmpty((target != null) ? target.Location.ToString() : null))
		{
			if (num < 1)
			{
				num++;
				args.Cancel();
				((IAlert)Toast.Make("再点击一次退出应用", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
			}
		}
		else
		{
			num = 0;
		}
	}

	private void Shell_Loaded(object sender, EventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		num = 0;
		if (!isFirst)
		{
			Shell.Current.Items[0] = (ShellItem)(new ShellContent
			{
				ContentTemplate = new DataTemplate((Func<object>)(() => new MainPage())),
				Title = "MainPage",
				Route = "MainPage"
			});
		}
		isFirst = false;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private void InitializeComponent()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		DataTemplate val = new DataTemplate(typeof(SplashPage));
		ShellContent val2 = new ShellContent();
		AppShell appShell;
		NameScope val3 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(appShell = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)appShell, (INameScope)(object)val3);
		((Element)val2).transientNamescope = (INameScope)(object)val3;
		((BindableObject)appShell).SetValue(Shell.FlyoutBehaviorProperty, (object)(FlyoutBehavior)0);
		((VisualElement)appShell).Loaded += appShell.Shell_Loaded;
		((BindableObject)appShell).SetValue(Page.TitleProperty, (object)"HeCai");
		((BindableObject)val2).SetValue(BaseShellItem.TitleProperty, (object)"Home");
		((BindableObject)val2).SetValue(ShellContent.ContentTemplateProperty, (object)val);
		((BaseShellItem)val2).Route = "MainPage";
		((ICollection<ShellItem>)((BindableObject)appShell).GetValue(Shell.ItemsProperty)).Add((ShellItem)(val2));
	}
}
