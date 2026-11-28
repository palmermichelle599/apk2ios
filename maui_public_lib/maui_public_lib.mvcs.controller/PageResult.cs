using System.Collections.Generic;
using maui_public_lib.mvcs.model;

namespace maui_public_lib.mvcs.controller;

public class PageResult<T> : PageResultBase where T : DbBaseViewModel, new()
{
	public List<T> List = new List<T>();
}
