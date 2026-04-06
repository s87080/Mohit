namespace Mohit.MyPages;

public partial class LoanCalculator : ContentPage
{
	public LoanCalculator()
	{
		InitializeComponent();
	}
    private void ClickedDeviceChange(Object sender, EventArgs e)
    {
        Navigation.PushAsync(new DeviceChange());
    }
}