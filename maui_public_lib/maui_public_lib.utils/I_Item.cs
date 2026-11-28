using System.Collections.Generic;

namespace maui_public_lib.utils;

public interface I_Item
{
	void Copy(Dictionary<string, object> data);

	Dictionary<string, object> ToJson();
}
