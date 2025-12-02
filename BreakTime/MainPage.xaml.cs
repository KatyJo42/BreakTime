using BreakTime.Custom;

namespace BreakTime;

public partial class MainPage : ContentPage

{
    private TimerLogic oTimerLogic;
    private bool isRunning = true;
    private int count = 0;

    public MainPage()
    {
        InitializeComponent();
        oTimerLogic = new TimerLogic();


        Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            count--;
            if (count < 30)
            {
                lblDisplay.Text = "Time is UP!!!";
                if (isRunning)
                {
                    isRunning = false;
                    ftmMain.Background = Colors.Red;
                }
                else
                {
                    isRunning = true;
                    ftmMain.Background = Colors.White;
                }
            }

            return true;
        });
    }


    private void BtnTake5_OnClicked(object sender, EventArgs e)
    {
        btnTake5.IsEnabled = true;
        isRunning = true;

        Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            if (isRunning)
            {
                oTimerLogic.SetTickCount();
                lblDisplay.Text = oTimerLogic.GetFormattedString();
            }
            return isRunning;
            
        } );
    }
    

private void BtnTake10_OnClicked(object sender, EventArgs e)
    {
        btnTake10.IsEnabled = true;
        isRunning = true;
    }

    private void BtnTake15_OnClicked(object sender, EventArgs e)
    {
        btnTake15.IsEnabled = true;
        isRunning = true;
    }
}