namespace Mohit.MyPages;

public partial class TrackAttendence : ContentPage
{
	public TrackAttendence()
	{
		InitializeComponent();
	}
    private void ClickedESI(object sender, EventArgs e)
    {
        Navigation.PushAsync(new EsiLedger());
    }

}