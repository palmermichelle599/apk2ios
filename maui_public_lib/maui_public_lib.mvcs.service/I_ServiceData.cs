using System.Collections.Generic;

namespace maui_public_lib.mvcs.service;

public interface I_ServiceData
{
	void Copy(Dictionary<string, object> data);
}
