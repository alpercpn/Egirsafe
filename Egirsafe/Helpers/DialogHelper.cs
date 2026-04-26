namespace Egirsafe.Helpers;

public static class DialogHelper
{
    private static Page? CurrentPage =>
        Application.Current?.Windows.Count > 0 ? Application.Current.Windows[0].Page : null;

    public static Task DisplayAlert(string title, string message, string cancel)
        => CurrentPage?.DisplayAlert(title, message, cancel) ?? Task.CompletedTask;

    public static Task<bool> DisplayAlert(string title, string message, string accept, string cancel)
        => CurrentPage?.DisplayAlert(title, message, accept, cancel) ?? Task.FromResult(false);
}
