using System;
using maui_public_lib.utils;

namespace maui_public_lib.mvcs.service;

public class CurrentPageService : SingleInstance<CurrentPageService>
{
	[Obsolete]
	public PageBase? CurrentPage { get; set; }
}
