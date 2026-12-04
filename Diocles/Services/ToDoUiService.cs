using Gaia.Models;
using Hestia.Contract.Models;
using Hestia.Contract.Services;
using Inanna.Services;

namespace Diocles.Services;

public interface IToDoUiService
    : IUiService<HestiaGetRequest, HestiaPostRequest, HestiaGetResponse, HestiaPostResponse>;

public sealed class ToDoUiService(
    IToDoHttpService toDoHttpService,
    IToDoDbService toDoDbService,
    IToDoUiCache uiCache,
    INavigator navigator,
    string serviceName,
    IStatusBarService statusBarService,
    IInannaViewModelFactory factory
)
    : UiService<
        HestiaGetRequest,
        HestiaPostRequest,
        HestiaGetResponse,
        HestiaPostResponse,
        IToDoHttpService,
        IToDoDbService,
        IToDoUiCache
    >(toDoHttpService, toDoDbService, uiCache, navigator, serviceName, statusBarService, factory),
        IToDoUiService
{
    protected override async ValueTask<Result> RefreshServiceCore(CancellationToken ct)
    {
        var request = new HestiaGetRequest
        {
            IsFull = true,
            IsBookmarks = true,
            IsFavorites = true,
        };

        var result = await DbService.GetAsync(request, ct);

        if (!result.TryGet(out var response, out var error))
        {
            return error;
        }

        await UiCache.UpdateAsync(response, ct);

        return Result.Ok;
    }
}
