using FitnessPlanner.App.ViewModels;

namespace FitnessPlanner.App.Views;

/// <summary>
/// Represents the activity diary interface through which users can access recorded physical activity information.
/// </summary>
public partial class DiaryPage : ContentPage
{
	public DiaryPage(DiaryViewModel viewModel)
	{
		InitializeComponent();

		BindingContext = viewModel;
	}
}