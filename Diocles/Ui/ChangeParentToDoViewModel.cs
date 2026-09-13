using CommunityToolkit.Mvvm.ComponentModel;
using Diocles.Services;
using Inanna.Models;
using Inanna.Services;

namespace Diocles.Ui;

public sealed partial class ChangeParentToDoViewModel : ViewModelBase
{
    public ChangeParentToDoViewModel(IDioclesViewModelFactory factory, ViewModelServices services)
        : base(services)
    {
        Tree = factory.CreateToDoTree();
    }

    public ToDoTreeViewModel Tree { get; }

    [ObservableProperty]
    private bool _isRoot;
}
