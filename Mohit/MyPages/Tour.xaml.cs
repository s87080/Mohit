namespace Mohit.MyPages;

public partial class Tour : ContentPage
{
	public Tour()
	{
		InitializeComponent();
	}
	private void next(object sender,EventArgs e)
	{
		Navigation.PushAsync(new TrackAttendence());
	}
}