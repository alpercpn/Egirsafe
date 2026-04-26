using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Egirsafe.Helpers;
using Egirsafe.Models;
using Egirsafe.Services;

namespace Egirsafe.ViewModels;

public partial class WasteCollectionPageViewModel : ObservableObject
{
    private readonly IWasteService _wasteService;

    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private ImageSource? photoPreview;
    [ObservableProperty] private string photoPath = "";
    [ObservableProperty] private string description = "";
    [ObservableProperty] private WasteSize selectedSize = WasteSize.Medium;
    [ObservableProperty] private string locationText = "Konum aliniyor...";
    [ObservableProperty] private string dateText = "";
    [ObservableProperty] private bool hasPhoto;
    [ObservableProperty] private bool isSubmitted;
    [ObservableProperty] private string submissionMessage = "";

    // Stats
    [ObservableProperty] private int pendingCount;
    [ObservableProperty] private int approvedCount;
    [ObservableProperty] private int rejectedCount;
    [ObservableProperty] private int totalWastePoints;

    private double _latitude = 38.0530;
    private double _longitude = 30.8560;

    public WasteCollectionPageViewModel(IWasteService wasteService)
    {
        _wasteService = wasteService;
        DateText = DateTime.Now.ToString("dd MMMM yyyy, HH:mm");
        LocationText = "Egirdir Golu Kiyisi";
    }

    [RelayCommand]
    public async Task TakePhotoAsync()
    {
        try
        {
            var photo = await MediaPicker.CapturePhotoAsync(new MediaPickerOptions
            {
                Title = "Cop fotografi cek"
            });

            if (photo != null)
            {
                PhotoPath = photo.FullPath;
                PhotoPreview = ImageSource.FromFile(photo.FullPath);
                HasPhoto = true;
            }
        }
        catch (Exception)
        {
            await DialogHelper.DisplayAlert("Hata", "Kamera acilirken hata olustu.", "Tamam");
        }
    }

    [RelayCommand]
    public async Task PickPhotoAsync()
    {
        try
        {
            var photo = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
            {
                Title = "Galeriden fotograf sec"
            });

            if (photo != null)
            {
                PhotoPath = photo.FullPath;
                PhotoPreview = ImageSource.FromFile(photo.FullPath);
                HasPhoto = true;
            }
        }
        catch (Exception)
        {
            await DialogHelper.DisplayAlert("Hata", "Galeri acilirken hata olustu.", "Tamam");
        }
    }

    [RelayCommand]
    public async Task SubmitAsync()
    {
        if (!HasPhoto)
        {
            await DialogHelper.DisplayAlert("Uyari", "Lutfen bir fotograf cekin veya secin.", "Tamam");
            return;
        }

        IsLoading = true;
        try
        {
            var result = await _wasteService.SubmitWasteCollection(
                "user1", PhotoPath, _latitude, _longitude, SelectedSize, Description);

            if (result.Success)
            {
                IsSubmitted = true;
                SubmissionMessage = result.Message;
                await LoadStatsAsync();
            }
            else
            {
                await DialogHelper.DisplayAlert("Hata", result.Message, "Tamam");
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task LoadStatsAsync()
    {
        var stats = await _wasteService.GetUserWasteStats("user1");
        PendingCount = stats.PendingCount;
        ApprovedCount = stats.ApprovedCount;
        RejectedCount = stats.RejectedCount;
        TotalWastePoints = stats.TotalPoints;
    }

    [RelayCommand]
    public void Reset()
    {
        PhotoPreview = null;
        PhotoPath = "";
        Description = "";
        SelectedSize = WasteSize.Medium;
        HasPhoto = false;
        IsSubmitted = false;
        SubmissionMessage = "";
        DateText = DateTime.Now.ToString("dd MMMM yyyy, HH:mm");
    }

    public void SelectSize(WasteSize size)
    {
        SelectedSize = size;
    }
}
