using System.Runtime.Versioning;

[SupportedOSPlatform("windows")]
public static class Program
{
    static int frameCounter = 0;

    public static void Main()
    {
        AudioRecorder audioRecorder = new();

        audioRecorder.AudioFrameReady += myMethod;

        audioRecorder.Start();

        Thread.Sleep(5000);

        audioRecorder.Stop();
    }

    private static void myMethod(float[] frame)
    {
        Console.WriteLine($"Frame number: {frameCounter++}, Frame length: {frame.Length}");
    }
}