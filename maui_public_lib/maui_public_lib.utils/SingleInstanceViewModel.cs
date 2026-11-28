using maui_public_lib.model;

namespace maui_public_lib.utils;

public class SingleInstanceViewModel<T> : BaseViewModel where T : new()
{
	private static T? _instance;

	public static T Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new T();
			}
			return _instance;
		}
	}
}
