using System;
using Microsoft.Maui.ApplicationModel;

namespace maui_public_lib.utils;

public static class MainThreadStaticClass
{
	public static void InvokeOnMainThread(Action action)
	{
		if (action != null)
		{
			if (MainThread.IsMainThread)
			{
				action();
			}
			else
			{
				MainThread.BeginInvokeOnMainThread(action);
			}
		}
	}
}
