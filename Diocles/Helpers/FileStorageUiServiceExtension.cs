using System.Runtime.CompilerServices;
using Gaia.Models;
using Weber.Enums;
using Weber.Models;
using Weber.Services;

namespace Diocles.Helpers;

public static class FileStorageUiServiceExtension
{
    public static ConfiguredValueTaskAwaitable<Result> RefreshFileStorageAsync(
        this IFileStorageUiService service,
        string filesDir,
        IEnumerable<FileObjectNotify> files,
        CancellationToken ct
    )
    {
        return service.RefreshFileStorageCore(filesDir, files, ct).ConfigureAwait(false);
    }

    private static async ValueTask<Result> RefreshFileStorageCore(
        this IFileStorageUiService service,
        string filesDir,
        IEnumerable<FileObjectNotify> files,
        CancellationToken ct
    )
    {
        var result = await service.GetAsync(new() { GetInfo = [filesDir] }, ct);

        if (!result.TryGet(out _, out var error))
        {
            return error;
        }

        var ids = files
            .Where(x => x.Status == FileObjectNotifyStatus.WrongHash)
            .Select(x => x.Id)
            .ToArray();

        if (ids.Length == 0)
        {
            return Result.Ok;
        }

        result = await service.GetAsync(new() { GetData = ids }, ct);

        return result.ToResult();
    }
}
