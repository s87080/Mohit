namespace Mohit.MyPages;

public partial class AttendenceRegularisation : ContentPage
{
	public AttendenceRegularisation()
	{
		InitializeComponent();
	}
    void PendingClicked(object sender, EventArgs e)
    {
        ShowTab(0);
    }

    void ApprovedClicked(object sender, EventArgs e)
    {
        ShowTab(1);
    }

    void RejectedClicked(object sender, EventArgs e)
    {
        ShowTab(2);
    }

    void ShowTab(int index)
    {
        // Content switch
        PendingContent.IsVisible = index == 0;
        ApprovedContent.IsVisible = index == 1;
        RejectedContent.IsVisible = index == 2;

        // Underline switch
        pendingLine.IsVisible = index == 0;
        approvedLine.IsVisible = index == 1;
        rejectedLine.IsVisible = index == 2;
    }
    private void OnAddClicked(object sender, EventArgs e)
    {
        
        Navigation.PushAsync(new AdvanceRequest());
    }
}