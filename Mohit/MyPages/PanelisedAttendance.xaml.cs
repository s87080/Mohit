using System.Collections.ObjectModel;

namespace Mohit.MyPages;

public partial class PanelisedAttendance : ContentPage
{
    // CollectionView Binding List
    public ObservableCollection<AttendanceModel> AttendanceList { get; set; }

    public PanelisedAttendance()
    {
        InitializeComponent();

        // Data initialize
        AttendanceList = new ObservableCollection<AttendanceModel>
        {
            new AttendanceModel
            {
                Date="28 Feb 2026",
                Status="Pending",
                Time="7H:22M"
            },
            new AttendanceModel
            {
                Date="17 Feb 2026",
                Status="Pending",
                Time="0H:19M"
            }
        };

        // Binding
        BindingContext = this;
    }

    private async void next(object sender,EventArgs e)
    {
        await Navigation.PushAsync(new Tour());
    }
}


// Model Class
public class AttendanceModel
{
    public string Date { get; set; }
    public string Status { get; set; }
    public string Time { get; set; }
}