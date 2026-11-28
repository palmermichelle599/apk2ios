using System;
using System.CodeDom.Compiler;
using CommunityToolkit.Maui.Converters;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Graphics;
using __XamlGeneratedCode__;
using maui_public_lib.utils.converters;

namespace HeCai;

[XamlFilePath("App.xaml")]
public class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		return new Window((Page)(object)new AppShell());
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private void InitializeComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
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
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected Obj, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected Obj, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Obj, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected Obj, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected Obj, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected Obj, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected Obj, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected Obj, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		ResourceDictionary val = new ResourceDictionary();
		ResourceDictionary val2 = new ResourceDictionary();
		Setter val3 = new Setter();
		Setter val4 = new Setter();
		Setter val5 = new Setter();
		Setter val6 = new Setter();
		Setter val7 = new Setter();
		Setter val8 = new Setter();
		Setter val9 = new Setter();
		Style val10 = new Style(typeof(Label));
		double num = 0.5;
		double num2 = 1.0;
		StaticResourceExtension val11 = new StaticResourceExtension();
		StaticResourceExtension val12 = new StaticResourceExtension();
		BoolToObjectConverter val13 = new BoolToObjectConverter();
		BallRgbToBallSkinConverter val14 = new BallRgbToBallSkinConverter();
		ToolModeToHeaderZodiacVisibleConverter val15 = new ToolModeToHeaderZodiacVisibleConverter();
		BallRgbToColorConverter val16 = new BallRgbToColorConverter();
		BallLabelColorMultiConverter val17 = new BallLabelColorMultiConverter();
		CategoryColorMultiConverter val18 = new CategoryColorMultiConverter();
		CategoryBorderStrokeColorMultiConverter val19 = new CategoryBorderStrokeColorMultiConverter();
		CategoryLabelColorMultiConverter val20 = new CategoryLabelColorMultiConverter();
		CategorySelectedNumLabelVisibleMultiConverter val21 = new CategorySelectedNumLabelVisibleMultiConverter();
		ToolModeToTitleConverter val22 = new ToolModeToTitleConverter();
		IsEqualConverter val23 = new IsEqualConverter();
		IsNotEqualConverter val24 = new IsNotEqualConverter();
		IsNotNullConverter val25 = new IsNotNullConverter();
		InvertedBoolConverter val26 = new InvertedBoolConverter();
		BoolToObjectConverter val27 = new BoolToObjectConverter();
		BoolToObjectConverter val28 = new BoolToObjectConverter();
		BoolToObjectConverter val29 = new BoolToObjectConverter();
		BoolToObjectConverter val30 = new BoolToObjectConverter();
		Color black = Colors.Black;
		Color white = Colors.White;
		StaticResourceExtension val31 = new StaticResourceExtension();
		StaticResourceExtension val32 = new StaticResourceExtension();
		BoolToObjectConverter val33 = new BoolToObjectConverter();
		ResourceDictionary val34 = new ResourceDictionary();
		App app;
		NameScope val35 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(app = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)app, (INameScope)(object)val35);
		NameScope val36 = new NameScope();
		NameScope val37 = new NameScope();
		NameScope val38 = new NameScope();
		NameScope val39 = new NameScope();
		NameScope val40 = new NameScope();
		NameScope val41 = new NameScope();
		NameScope val42 = new NameScope();
		((Application)app).Resources = val34;
		// 原实现: SetAndCreateSource<__Type...>(uri) —— MAUI XAML 源生成器注入的 IL，
		// 反编译后改为直接实例化生成类并合并，语义等价。
		val34.MergedDictionaries.Add(new __Type9F912B8410FD47B0());
		val34.MergedDictionaries.Add(new __TypeA828817C0663F32E());
		val3.Property = Label.FontSizeProperty;
		val3.Value = "8";
		val3.Value = 8.0;
		val10.Setters.Add(val3);
		val4.Property = Label.FontAttributesProperty;
		val4.Value = "Bold";
		val4.Value = (object)(FontAttributes)1;
		val10.Setters.Add(val4);
		val5.Property = View.VerticalOptionsProperty;
		val5.Value = "Start";
		val5.Value = LayoutOptions.Start;
		val10.Setters.Add(val5);
		val6.Property = Label.VerticalTextAlignmentProperty;
		val6.Value = "Center";
		val6.Value = (object)(TextAlignment)1;
		val10.Setters.Add(val6);
		val7.Property = Label.HorizontalTextAlignmentProperty;
		val7.Value = "End";
		val7.Value = (object)(TextAlignment)2;
		val10.Setters.Add(val7);
		val8.Property = VisualElement.HeightRequestProperty;
		val8.Value = "34";
		val8.Value = 34.0;
		val10.Setters.Add(val8);
		val9.Property = Label.TextColorProperty;
		val9.Value = "DimGray";
		val9.Value = Colors.DimGray;
		val10.Setters.Add(val9);
		val34.Add("labelCategoryStyle", (object)val10);
		val34.Add("KillCodeShowAlpha", (object)num);
		val34.Add("KillCodeHideAlpha", (object)num2);
		val11.Key = "KillCodeShowAlpha";
		((BoolToObjectConverter<object>)(object)val13).TrueObject = num;
		val12.Key = "KillCodeHideAlpha";
		((BoolToObjectConverter<object>)(object)val13).FalseObject = num2;
		ICommunityToolkitValueConverter val43 = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val13).ProvideValue((IServiceProvider)null);
		val34.Add("KillCodeAlphaValidConverter", (object)val43);
		val34.Add("MyRgbToBallSkinConverter", (object)val14);
		val34.Add("MyToolModeToHeaderZodiacVisibleConverter", (object)val15);
		val34.Add("MyBallRgbToColorConverter", (object)val16);
		val34.Add("MyBallLabelColorMultiConverter", (object)val17);
		val34.Add("MyCategoryColorMultiConverter", (object)val18);
		val34.Add("MyCategoryBorderStrokeColorMultiConverter", (object)val19);
		val34.Add("MyCategoryLabelColorMultiConverter", (object)val20);
		val34.Add("MyCategorySelectedNumLabelVisibleMultiConverter", (object)val21);
		val34.Add("MyToolModeToTitleConverter", (object)val22);
		ICommunityToolkitValueConverter val44 = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val23).ProvideValue((IServiceProvider)null);
		val34.Add("IsEqualConverter", (object)val44);
		ICommunityToolkitValueConverter val45 = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val24).ProvideValue((IServiceProvider)null);
		val34.Add("IsNotEqualConverter", (object)val45);
		ICommunityToolkitValueConverter val46 = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val25).ProvideValue((IServiceProvider)null);
		val34.Add("IsNotNullConverter", (object)val46);
		ICommunityToolkitValueConverter val47 = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val26).ProvideValue((IServiceProvider)null);
		val34.Add("InvertedBoolConverter", (object)val47);
		((BoolToObjectConverter<object>)(object)val27).TrueObject = "1";
		((BoolToObjectConverter<object>)(object)val27).FalseObject = "0.3";
		ICommunityToolkitValueConverter val48 = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val27).ProvideValue((IServiceProvider)null);
		val34.Add("MySelectedToAlpha", (object)val48);
		ICommunityToolkitValueConverter val49 = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val28).ProvideValue((IServiceProvider)null);
		val34.Add("MyBoolToObjectConverter", (object)val49);
		((BoolToObjectConverter<object>)(object)val29).TrueObject = "1";
		((BoolToObjectConverter<object>)(object)val29).FalseObject = "0.0";
		ICommunityToolkitValueConverter val50 = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val29).ProvideValue((IServiceProvider)null);
		val34.Add("MyBallSelectedToAlpha", (object)val50);
		((BoolToObjectConverter<object>)(object)val30).TrueObject = "0";
		((BoolToObjectConverter<object>)(object)val30).FalseObject = "1";
		ICommunityToolkitValueConverter val51 = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val30).ProvideValue((IServiceProvider)null);
		val34.Add("MyCategoryBorderStrokeThickness", (object)val51);
		val34.Add("BallSelectedLabelColorBrush", (object)black);
		val34.Add("BallNotSelectedLabelColorBrush", (object)white);
		val31.Key = "BallSelectedLabelColorBrush";
		((BoolToObjectConverter<object>)(object)val33).TrueObject = black;
		val32.Key = "BallNotSelectedLabelColorBrush";
		((BoolToObjectConverter<object>)(object)val33).FalseObject = white;
		ICommunityToolkitValueConverter val52 = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val33).ProvideValue((IServiceProvider)null);
		val34.Add("MyBallSelectedToLabelColor", (object)val52);
		((Application)app).Resources = val34;
	}
}
