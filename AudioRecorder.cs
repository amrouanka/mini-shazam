using NAudio.Wave;
using System.Runtime.Versioning;

[SupportedOSPlatform("windows")]
public class AudioRecorder
{
    private const int FRAME_SIZE = 4096;
    private const int HOP_SIZE = 1024;

    private List<float> _sampleBuffer = [];

    public event Action<float[]>? AudioFrameReady;

    private readonly WaveIn _waveIn = new();

    public AudioRecorder()
    {
        _waveIn.WaveFormat = new WaveFormat(44100, 16, 1);
        _waveIn.DataAvailable += OnDataAvailable;
    }

    private void OnDataAvailable(object? sender, WaveInEventArgs e)
    {
        // e.Buffer: A byte array (byte[]) holding the raw sound bytes from the hardware.
        // e.BytesRecorded: An integer (int) telling you how many bytes in that array are actually valid sound data.

        float peakAmplitude = 0.0f;

        for (int i = 0; i < e.BytesRecorded; i += 2)
        {
            // We combine each byte, sample[i] and sample[i+1] to form a short.
            // The value of each short is decibles (dB) we need to convert it to
            // [1.0f, -1.0f] float by dividing the short on 32768.0f
            byte b0 = e.Buffer[i];
            byte b1 = e.Buffer[i + 1];

            short sample = (short)(b1 << 8 | b0);
            float amplitude = sample / 32768.0f;

            _sampleBuffer.Add(amplitude);

            if (Math.Abs(amplitude) > Math.Abs(peakAmplitude)) peakAmplitude = amplitude;
        }
        Console.WriteLine(peakAmplitude);

        while (_sampleBuffer.Count >= FRAME_SIZE)
        {
            float[] frame = new float[FRAME_SIZE];

            _sampleBuffer.CopyTo(0, frame, 0, FRAME_SIZE);

            AudioFrameReady?.Invoke(frame);

            _sampleBuffer.RemoveRange(0, HOP_SIZE);
        }
    }

    public void Start()
    {
        _waveIn.StartRecording();
    }

    public void Stop()
    {
        _waveIn.StopRecording();
    }
}