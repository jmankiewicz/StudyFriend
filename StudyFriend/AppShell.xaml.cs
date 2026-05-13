namespace StudyFriend;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("deckDetail", typeof(Views.DeckDetailPage));
        Routing.RegisterRoute("import", typeof(Views.ImportPage));
        Routing.RegisterRoute("study", typeof(Views.StudyPage));
    }
}