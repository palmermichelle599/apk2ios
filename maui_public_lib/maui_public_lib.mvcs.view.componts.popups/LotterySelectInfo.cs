using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Graphics;
using maui_public_lib.model;
using maui_public_lib.mvcs.model;

namespace maui_public_lib.mvcs.view.componts.popups;

public class LotterySelectInfo : _SelectInfoBase<LotteryTypeEnum>
{
	private Color _labelColor = Colors.Red;

	public Color LabelColor
	{
		get
		{
			return _labelColor;
		}
		set
		{
			SetProperty<Color>(ref _labelColor, value, "LabelColor");
		}
	}

	protected override void setSelected(bool val)
	{
		base.setSelected(val);
		LabelColor = (val ? Colors.Red : Colors.Black);
	}
}
