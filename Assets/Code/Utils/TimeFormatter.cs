public static class TimeFormatter
{
    public static string FormatTime (float time)
    {
        byte mins = (byte)(time / 60);
        byte secs = (byte)(time % 60);
<<<<<<< HEAD
        byte decimals = (byte)((time * 100) % 100);
=======
        byte decimals = (byte)((time * 100) % 100);        
>>>>>>> develop
        return string.Format("{0:00}:{1:00}:{2:00}", mins, secs, decimals);       
    }
}
