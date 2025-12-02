namespace BreakTime.Custom;

public class TimerLogic
{
    private int _intSec;
    private int _intMin;

    public TimerLogic()
    {
        Reset();
    }

    public void Reset()
    {
        _intSec = 0;
        _intMin = 0;
    }

    public void SetTickCount()
    {
        _intSec--;
        if (_intSec == 60)
        {
            _intSec = 0;
            _intMin--;
        }
    }

    public string GetFormattedString()
    {
        return  _intMin.ToString().PadLeft(totalWidth: 2, paddingChar: '0') + ":" + _intSec.ToString().PadLeft(totalWidth: 2, paddingChar: '0');
    }
}