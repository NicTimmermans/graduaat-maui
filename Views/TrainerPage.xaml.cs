namespace ITC2Wedstrijd.Views;

public partial class TrainerPage : ContentPage
{
    public TrainerPage(TrainerViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}