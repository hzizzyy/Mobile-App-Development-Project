namespace FRIENDS.Views;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    public Command<string> NavigateCommand => new(async route =>
        await Shell.Current.GoToAsync(route));
}
