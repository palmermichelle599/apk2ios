using System.Collections.Generic;
using maui_public_lib.mvcs.model;

namespace maui_public_lib.mvcs.service;

public class LotteryTypePageFormBase : PageFormBase
{
	public LotteryTypeEnum LotteryType { get; set; } = LotteryTypeEnum.港彩;

	public override Dictionary<string, object> ToForm()
	{
		Dictionary<string, object> dictionary = base.ToForm();
		dictionary["lottery_type"] = (uint)LotteryType;
		return dictionary;
	}
}
