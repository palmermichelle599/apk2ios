namespace maui_public_lib.utils;

public class SingleInstance<T> where T : new()
{
	private static T? instance;

	public static T Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new T();
			}
			return instance;
		}
	}
}
