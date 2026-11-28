using System;
using maui_public_lib.mvcs.model;

namespace maui_public_lib.utils;

public class HttpTool
{
	public static string FormatHttpUrl(string url, bool need_t = false)
	{
		if (string.IsNullOrEmpty(url))
		{
			return "";
		}
		if (url.IndexOf("http://") == 0 || url.IndexOf("https://") == 0)
		{
			return url;
		}
		if (need_t && url.IndexOf("?") > 0)
		{
			url += $"&t={DateTimeOffset.Now.ToUnixTimeSeconds()}";
		}
		else if (need_t)
		{
			url += $"?t={DateTimeOffset.Now.ToUnixTimeSeconds()}";
		}
		return DefaultData.DownServiceUrl + url;
	}
}
