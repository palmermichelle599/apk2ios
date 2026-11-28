using System.Collections.Generic;
using maui_public_lib.model;

namespace maui_public_lib.mvcs.service;

public class FormBase : BaseViewModelV2, I_Form
{
	public virtual Dictionary<string, object> ToForm()
	{
		return new Dictionary<string, object>();
	}
}
