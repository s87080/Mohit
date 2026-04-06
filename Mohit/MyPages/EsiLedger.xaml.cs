using System.Runtime.CompilerServices;

namespace Mohit.MyPages;

public partial class EsiLedger : ContentPage
{
	public EsiLedger()
	{
		InitializeComponent();
	}
	private async void next(object sender,EventArgs e)
	{
		await Navigation.PushAsync(new AttendenceRegularisation());
	} 
}