using Gaia.Services;
using Hestia.Contract.Models;

namespace Diocles.Models;

public sealed record SearchToDoSettings
    : ObjectStorageValue<SearchToDoSettings>,
        IStaticFactory<SearchToDoSettings>
{
    public string SearchText { get; set; } = string.Empty;
    public ToDoType[] Types { get; set; } = [];

    public static SearchToDoSettings Create()
    {
        return new();
    }
}
