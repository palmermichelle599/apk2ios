using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using maui_public_lib.model;
using maui_public_lib.mvcs.service;

namespace maui_public_lib.mvcs.model.user;

public class _OnlyBindUserIdModelBase : BaseViewModelV2, I_ServiceData
{
	protected uint bindUserId;

	public virtual uint BindUserId
	{
		get
		{
			return bindUserId;
		}
		set
		{
			SetProperty<uint>(ref bindUserId, value, "BindUserId");
		}
	}

	public void CopyOther(_OnlyBindUserIdModelBase other)
	{
		BindUserId = other.BindUserId;
	}

	public virtual void Copy(Dictionary<string, object> data)
	{
		if (data.ContainsKey("bind_user_id"))
		{
			uint.TryParse(data["bind_user_id"].ToString(), out bindUserId);
		}
	}
}
