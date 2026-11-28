using System.Collections.Generic;
using System.Threading.Tasks;

namespace maui_public_lib.utils.platforms_services;

public interface IPhotoPickerService
{
	Task<Dictionary<string, string>> GetImageAsync1();

	Task<Dictionary<string, string>> GetImageAsync2();

	Task<Dictionary<string, string>> GetImageAsync3();
}
