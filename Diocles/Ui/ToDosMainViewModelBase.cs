using System.Runtime.CompilerServices;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using Diocles.Models;
using Diocles.Services;
using Gaia.Services;
using Inanna.Models;
using Inanna.Services;
using Weber.Services;

namespace Diocles.Ui;

public abstract class ToDosMainViewModelBase : ToDosViewModelBase, IRefresh
{
    public abstract ConfiguredValueTaskAwaitable RefreshAsync(CancellationToken ct);

    protected ToDosMainViewModelBase(
        IDialogService dialogService,
        IAppResourceService appResourceService,
        IStringFormater stringFormater,
        IDioclesViewModelFactory factory,
        IToDoUiService toDoUiService,
        IAvaloniaReadOnlyList<ToDoNotify> items,
        IFileStorageUiService fileStorageUiService,
        ViewModelServices services
    )
        : base(
            dialogService,
            appResourceService,
            stringFormater,
            factory,
            toDoUiService,
            items,
            fileStorageUiService,
            services
        ) { }
}

public abstract partial class ToDosViewModelBase : ViewModelBase, IToDosViewModel
{
    public ToDoListViewModel List { get; }

    protected readonly IDialogService DialogService;
    protected readonly IAppResourceService AppResourceService;
    protected readonly IStringFormater StringFormater;
    protected readonly IDioclesViewModelFactory Factory;
    protected readonly IToDoUiService ToDoUiService;
    protected readonly IFileStorageUiService FileStorageUiService;

    protected ToDosViewModelBase(
        IDialogService dialogService,
        IAppResourceService appResourceService,
        IStringFormater stringFormater,
        IDioclesViewModelFactory factory,
        IToDoUiService toDoUiService,
        IAvaloniaReadOnlyList<ToDoNotify> items,
        IFileStorageUiService fileStorageUiService,
        ViewModelServices services
    )
        : base(services)
    {
        DialogService = dialogService;
        AppResourceService = appResourceService;
        StringFormater = stringFormater;
        Factory = factory;
        ToDoUiService = toDoUiService;
        FileStorageUiService = fileStorageUiService;
        List = factory.CreateToDoList(items);
    }

    [ObservableProperty]
    private bool _isMulti;
}
