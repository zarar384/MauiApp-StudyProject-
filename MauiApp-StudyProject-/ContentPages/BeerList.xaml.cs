using MauiApp_StudyProject_.ViewModels;

namespace MauiApp_StudyProject_.ContentPages;

public partial class BeerList : ContentPage
{
    private readonly BeerViewModel _viewModel;

    public BeerList(BeerViewModel viewModel)
	{
        InitializeComponent();

        _viewModel = viewModel;
		BindingContext = viewModel;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Refresh the data when the page appears.
        await _viewModel.RefreshAsync();
    }
}