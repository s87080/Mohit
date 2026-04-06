namespace Mohit.MyPages;

public partial class DeviceChange : ContentPage
{
	public DeviceChange()
	{
		InitializeComponent();
	}
    private void ClickedAttendance(Object sender, EventArgs e)
    {
        Navigation.PushAsync(new PanelisedAttendance());
    }
}