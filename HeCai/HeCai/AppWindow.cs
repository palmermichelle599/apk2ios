using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using CommunityToolkit.Maui.Behaviors;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using maui_public_lib.mvcs.controller.tm_tool;
using maui_public_lib.mvcs.view.componts.tm_tool;

namespace HeCai;

[XamlFilePath("AppWindow.xaml")]
public class AppWindow : Window
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private DatePicker mDatePicker;

	public AppWindow()
	{
		InitializeComponent();
		Page = (Page)(object)new AppShell();
	}

	private async void handlerRouteNotePage(object sender, TappedEventArgs e)
	{
		await Shell.Current.GoToAsync((ShellNavigationState)("NotePage"));
	}

	private async void handlerRouteLotteryResultPage(object sender, TappedEventArgs e)
	{
		await Shell.Current.GoToAsync((ShellNavigationState)("LotteryTypeListPage"));
	}

	private async void handlerToAboutPage(object sender, TappedEventArgs e)
	{
		await Shell.Current.GoToAsync((ShellNavigationState)("MoreMenu"));
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("mDatePicker")]
	private void InitializeComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected Obj, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Expected Obj, but got Unknown
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Expected Obj, but got Unknown
		//IL_0296: Expected Obj, but got Unknown
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		PickerToolMode val = new PickerToolMode();
		PickerToolNumMode val2 = new PickerToolNumMode();
		BallManager instance = BallManager.Instance;
		BindingExtension val3 = new BindingExtension();
		DatePicker val4 = new DatePicker();
		TapGestureRecognizer val5 = new TapGestureRecognizer();
		Image val6 = new Image();
		IconTintColorBehavior val7 = new IconTintColorBehavior();
		TapGestureRecognizer val8 = new TapGestureRecognizer();
		Image val9 = new Image();
		TapGestureRecognizer val10 = new TapGestureRecognizer();
		Image val11 = new Image();
		HorizontalStackLayout val12 = new HorizontalStackLayout();
		TitleBar val13 = new TitleBar();
		AppWindow appWindow;
		NameScope val14 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(appWindow = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)appWindow, (INameScope)(object)val14);
		((Element)val13).transientNamescope = (INameScope)(object)val14;
		((Element)val12).transientNamescope = (INameScope)(object)val14;
		((Element)val).transientNamescope = (INameScope)(object)val14;
		((Element)val2).transientNamescope = (INameScope)(object)val14;
		((Element)val4).transientNamescope = (INameScope)(object)val14;
		((INameScope)val14).RegisterName("mDatePicker", (object)val4);
		if (((Element)val4).StyleId == null)
		{
			((Element)val4).StyleId = "mDatePicker";
		}
		((Element)val6).transientNamescope = (INameScope)(object)val14;
		((Element)val5).transientNamescope = (INameScope)(object)val14;
		((Element)val9).transientNamescope = (INameScope)(object)val14;
		((Element)val8).transientNamescope = (INameScope)(object)val14;
		((Element)val11).transientNamescope = (INameScope)(object)val14;
		((Element)val10).transientNamescope = (INameScope)(object)val14;
		mDatePicker = val4;
		((BindableObject)appWindow).SetValue(Window.TitleProperty, (object)"挑码助手");
		((BindableObject)val13).SetValue(Microsoft.Maui.Controls.TitleBar.TitleProperty, (object)"挑码助手");
		((BindableObject)val13).SetValue(Microsoft.Maui.Controls.TitleBar.SubtitleProperty, (object)"永久免费,功能强大");
		((BindableObject)val13).SetValue(VisualElement.BackgroundColorProperty, (object)new Color(44f / 255f, 44f / 255f, 44f / 255f, 1f));
		((BindableObject)val13).SetValue(Microsoft.Maui.Controls.TitleBar.ForegroundColorProperty, (object)Colors.White);
		((BindableObject)val13).SetValue(VisualElement.HeightRequestProperty, (object)48.0);
		((BindableObject)val12).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val12).SetValue(StackBase.SpacingProperty, (object)10.0);
		((Layout)val12).Children.Add((IView)(object)val);
		((Layout)val12).Children.Add((IView)(object)val2);
		((BindableObject)val4).SetValue(VisualElement.OpacityProperty, (object)0.7);
		val3.Source = instance;
		val3.Path = "CreateTime";
		XamlServiceProvider val15 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val16 = new XmlNamespaceResolver();
		val16.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val16.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val16.Add("componts", "clr-namespace:HeCai.mvcs.view.componts");
		val16.Add("tmToolComponents", "clr-namespace:maui_public_lib.mvcs.view.componts.tm_tool;assembly=maui_public_lib");
		val16.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val16.Add("publicLibManager", "clr-namespace:maui_public_lib.mvcs.controller.tm_tool;assembly=maui_public_lib");
		val15.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val16, typeof(AppWindow).Assembly));
		BindingBase val17 = ((IMarkupExtension<BindingBase>)(object)val3).ProvideValue((IServiceProvider)val15);
		((BindableObject)val4).SetBinding(DatePicker.DateProperty, val17);
		((BindableObject)val4).SetValue(DatePicker.FontSizeProperty, (object)12.0);
		((BindableObject)val4).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val4).SetValue(DatePicker.TextColorProperty, (object)Colors.NavajoWhite);
		((BindableObject)val4).SetValue(View.MarginProperty, (object)new Thickness(10.0, 0.0, 0.0, 0.0));
		((Layout)val12).Children.Add((IView)(object)val4);
		((BindableObject)val6).SetValue(Image.SourceProperty, (object)ImageSource.FromFile("menu.png"));
		((BindableObject)val6).SetValue(VisualElement.BackgroundProperty, (object)Brush.Transparent);
		((BindableObject)val6).SetValue(VisualElement.WidthRequestProperty, (object)25.0);
		((BindableObject)val6).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val6).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		val5.Tapped += appWindow.handlerToAboutPage;
		((View)val6).GestureRecognizers.Add((IGestureRecognizer)(object)val5);
		((Layout)val12).Children.Add((IView)(object)val6);
		((BindableObject)val9).SetValue(Image.SourceProperty, (object)ImageSource.FromFile("note.png"));
		((BindableObject)val9).SetValue(Image.AspectProperty, (object)(Aspect)0);
		((BindableObject)val9).SetValue(VisualElement.BackgroundProperty, (object)Brush.Transparent);
		((BindableObject)val9).SetValue(VisualElement.WidthRequestProperty, (object)25.0);
		((BindableObject)val9).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val7).SetValue(IconTintColorBehavior.TintColorProperty, (object)Colors.YellowGreen);
		((ICollection<Behavior>)((BindableObject)val9).GetValue(VisualElement.BehaviorsProperty)).Add((Behavior)(object)val7);
		val8.Tapped += appWindow.handlerRouteNotePage;
		((View)val9).GestureRecognizers.Add((IGestureRecognizer)(object)val8);
		((Layout)val12).Children.Add((IView)(object)val9);
		((BindableObject)val11).SetValue(Image.SourceProperty, (object)ImageSource.FromFile("lottery.png"));
		((BindableObject)val11).SetValue(Image.AspectProperty, (object)(Aspect)0);
		((BindableObject)val11).SetValue(VisualElement.BackgroundProperty, (object)Brush.Transparent);
		((BindableObject)val11).SetValue(VisualElement.WidthRequestProperty, (object)25.0);
		((BindableObject)val11).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		val10.Tapped += appWindow.handlerRouteLotteryResultPage;
		((View)val11).GestureRecognizers.Add((IGestureRecognizer)(object)val10);
		((Layout)val12).Children.Add((IView)(object)val11);
		((BindableObject)val13).SetValue(Microsoft.Maui.Controls.TitleBar.ContentProperty, (object)val12);
		((BindableObject)appWindow).SetValue(Window.TitleBarProperty, (object)val13);
	}
}
