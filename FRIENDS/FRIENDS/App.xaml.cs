using System.IO;
using Microsoft.Maui.Controls;
using FRIENDS.Services;

namespace FRIENDS
{
    public partial class App : Application
    {
        public static FriendRepository FriendRepo { get; private set; }   // ← property balik

        public App()
        {
            InitializeComponent();

            // SQLite path
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "friends.db3");

            FriendRepo = new FriendRepository(dbPath);                    // ← inisialisasi balik

            MainPage = new AppShell();
        }
    }
}
