namespace Mohit.MyPages;

public partial class LoanRequist : ContentPage
{
    public LoanRequist()
    {
        InitializeComponent();

        // Default tab open
        ShowPending();
    }

    // 🔁 Reset all tabs + views
    private void ResetTabs()
    {
        // Text color reset
        PendingTab.TextColor = Colors.Gray;
        ApprovedTab.TextColor = Colors.Gray;
        CancelledTab.TextColor = Colors.Gray;

        // Line hide
        PendingLine.BackgroundColor = Colors.Transparent;
        ApprovedLine.BackgroundColor = Colors.Transparent;
        CancelledLine.BackgroundColor = Colors.Transparent;

        // Views hide
        PendingView.IsVisible = false;
        ApprovedView.IsVisible = false;
        CancelledView.IsVisible = false;
    }

    // 🟡 Pending
    private void OnPendingClicked(object sender, EventArgs e)
    {
        ShowPending();
    }

    private void ShowPending()
    {
        ResetTabs();

        PendingTab.TextColor = Color.FromArgb("#20B2AA");
        PendingLine.BackgroundColor = Color.FromArgb("#6A5ACD");
        PendingView.IsVisible = true;
    }

    // 🟢 Approved
    private void OnApprovedClicked(object sender, EventArgs e)
    {
        ShowApproved();
    }

    private void ShowApproved()
    {
        ResetTabs();

        ApprovedTab.TextColor = Colors.Green;
        ApprovedLine.BackgroundColor = Colors.Green;
        ApprovedView.IsVisible = true;
    }

    // 🔴 Cancelled
    private void OnCancelledClicked(object sender, EventArgs e)
    {
        ShowCancelled();
    }

    private void ShowCancelled()
    {
        ResetTabs();

        CancelledTab.TextColor = Colors.Red;
        CancelledLine.BackgroundColor = Colors.Red;
        CancelledView.IsVisible = true;
    }

    private void OnAddClicked(Object sender, EventArgs e)
    {
        Navigation.PushAsync(new LoanCalculator());
    }
}