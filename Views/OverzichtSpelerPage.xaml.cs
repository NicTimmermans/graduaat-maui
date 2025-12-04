namespace ITC2Wedstrijd.Views;

public partial class OverzichtSpelerPage : ContentPage
{
	public OverzichtSpelerPage(OverzichtSpelerViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}