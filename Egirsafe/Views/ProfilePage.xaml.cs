using Egirsafe.ViewModels;

namespace Egirsafe.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage(ProfilePageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ProfilePageViewModel vm)
            await vm.LoadDataCommand.ExecuteAsync(null);
    }
}
