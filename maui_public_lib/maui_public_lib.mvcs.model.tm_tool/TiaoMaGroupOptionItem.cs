using SQLite;

namespace maui_public_lib.mvcs.model.tm_tool;

[Table("memo")]
public class TiaoMaGroupOptionItem : DbBaseViewModel
{
	[Column("title")]
	public string Title { get; set; }

	[Column("content")]
	public string Content { get; set; }
}
