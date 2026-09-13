using Gaia.Services;

namespace Diocles.Models;

public sealed record ToDosSetting : ObjectStorageValue<ToDosSetting>, IStaticFactory<ToDosSetting>
{
    public ToDoGroupBy GroupBy { get; set; } = ToDoGroupBy.Status;
    public ToDoOrderBy OrderBy { get; set; }

    public static ToDosSetting Create()
    {
        return new();
    }
}
