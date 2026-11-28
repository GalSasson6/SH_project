using Myrestaurant.ViewModel;

namespace Myrestaurant.View;

public partial class AddRatingPage : ContentPage
{
    public AddRatingPage(AddRatingViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
