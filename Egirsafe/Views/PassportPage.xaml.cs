using Egirsafe.ViewModels;

namespace Egirsafe.Views;

public partial class PassportPage : ContentPage
{
    public PassportPage(PassportPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is PassportPageViewModel vm)
            await vm.LoadDataCommand.ExecuteAsync(null);
    }
}
