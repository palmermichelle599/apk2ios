using System.IO;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;

namespace maui_public_lib.mvcs.service;

public class UpgradeService : UpgradeServiceBase
{
	private static UpgradeService? instance;

	public static UpgradeService Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new UpgradeService();
			}
			return instance;
		}
	}

	static UpgradeService()
	{
	}

	protected override string getRouterPath()
	{
		return "/api/hecai/app-install-package/android/check-need-update";
	}

	protected override string getDownFilePath()
	{
		if (!Directory.Exists(FileSystem.AppDataDirectory))
		{
			Directory.CreateDirectory(FileSystem.AppDataDirectory);
		}
		string packageName = AppInfo.Current.PackageName;
		return Path.Combine(FileSystem.AppDataDirectory, packageName + ".apk");
	}
}
