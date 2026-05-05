using FRIENDS.Views;        // ← tambah di atas

namespace FRIENDS;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("FriendForm", typeof(FriendFormPage));
        Routing.RegisterRoute("EventForm", typeof(EventFormPage));
        Routing.RegisterRoute("MemoryForm", typeof(MemoryFormPage));
        Routing.RegisterRoute("GroupStudy", typeof(GroupStudyPage));

    }
}
