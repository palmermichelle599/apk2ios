using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using maui_public_lib.mvcs.model.enums.tm_tool;

namespace maui_public_lib.utils.converters;

public class ToolModeToHeaderZodiacVisibleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		switch ((ToolModeEnum)value)
		{
		case ToolModeEnum.挑码:
		case ToolModeEnum.筛选:
			return true;
		default:
			return false;
		}
	}

	public object? ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
