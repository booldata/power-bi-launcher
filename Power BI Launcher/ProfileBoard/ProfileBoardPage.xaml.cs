using Microsoft.UI.Xaml.Controls;

namespace PowerBILauncher;

public sealed partial class ProfileBoardPage : Page
{
    public ProfileBoardPage()
    {
        InitializeComponent();
    }

    public ScrollViewer BoardScroller => ProfileBoardScroller;

    public Grid Board => ProfileBoard;

    public Grid BoardStage => ProfileBoardStage;

    public Canvas InsertionLayer => ReorderInsertionLayer;

    public StackPanel EmptyBoard => EmptyBoardPanel;

    public Button EmptyAddButton => EmptyBoardAddButton;

    public void SetApp(CompanionApp? app) =>
        EmptyBoardDescription.Text = app is null
            ? AppChrome.Get("EmptyBoardDescription_PowerBi")
            : AppChrome.Get("EmptyBoardDescription_Companion");
}
