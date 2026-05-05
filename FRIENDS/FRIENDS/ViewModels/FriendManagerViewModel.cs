using System.Collections.ObjectModel;
using System.Xml.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FRIENDS.Models;
using static Microsoft.Maui.ApplicationModel.Permissions;
using FRIENDS.Services;


namespace FRIENDS.ViewModels;

public partial class FriendManagerViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<Friend> friends = new();

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string interests = string.Empty;
    [ObservableProperty] private string phone = string.Empty;

    private Friend? _editingFriend;

    public FriendManagerViewModel()
    {
        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        var list = await App.FriendRepo.GetAllAsync();
        Friends = new ObservableCollection<Friend>(list);
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name)) return;

        var friend = _editingFriend ?? new Friend();
        friend.Name = Name.Trim();
        friend.Interests = Interests.Trim();
        friend.Phone = Phone.Trim();

        await App.FriendRepo.SaveAsync(friend);

        // refresh UI
        await LoadAsync();
        ClearForm();
    }

    [RelayCommand]
    private void Edit(Friend friend)
    {
        _editingFriend = friend;
        Name = friend.Name;
        Interests = friend.Interests;
        Phone = friend.Phone;
    }

    [RelayCommand]
    private async Task DeleteAsync(Friend friend)
    {
        await App.FriendRepo.DeleteAsync(friend);
        Friends.Remove(friend);
    }

    [RelayCommand]
    private void ClearForm()
    {
        _editingFriend = null;
        Name = Interests = Phone = string.Empty;
    }
}
