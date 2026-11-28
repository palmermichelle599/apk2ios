using System.Collections.Generic;

namespace maui_public_lib.mvcs.model;

public interface I_Ball
{
	uint Num { get; set; }

	string NumStr { get; }

	CategoryEnum Rgb { get; set; }

	CategoryEnum FiveElement { get; set; }

	CategoryEnum BigOrSamll { get; set; }

	CategoryEnum SingleOrDouble { get; set; }

	CategoryEnum MergeBigOrSamll { get; set; }

	CategoryEnum MergeSingleOrDouble { get; set; }

	CategoryEnum TailBigOrSamll { get; set; }

	List<CategoryEnum> Categorys { get; }
}
