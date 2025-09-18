namespace BreakTime;

public partial class MainPage : ContentPage
{
    private bool isOn = true;
    private int count = 0;

    public MainPage()
    {
        InitializeComponent();
        Title = "Break Time";

        Dispatcher.StartTimer(TimeSpan.FromSeconds(1),() =>
        {
            count++;
            if (count > 30)
            {
                lblDisplay.Text = "Time is UP!!!";
                if (isOn)
                {
                    isOn = false;
                    ftmMain.Background = Colors.Red;
                }
                else
                {
                    isOn = true;
                    ftmMain.Background = Colors.White;
                }
            }

            return true;
        });
    }

    private void OnCounterClicked(object sender, EventArgs e)
    {
        count++;

        if (count == 1)
            CounterBtn.Text = $"Clicked {count} time";
        else
            CounterBtn.Text = $"Clicked {count} times";

        SemanticScreenReader.Announce(CounterBtn.Text);
    }
}