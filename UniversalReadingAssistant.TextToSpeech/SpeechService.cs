using System.Linq;
using System.Speech.Synthesis;
using UniversalReadingAssistant.Core.Interfaces;

namespace UniversalReadingAssistant.TextToSpeech;

public class SpeechService : ISpeechService
{
    private readonly SpeechSynthesizer _synthesizer;

    public SpeechService()
    {
        _synthesizer = new SpeechSynthesizer();
        _synthesizer.Rate = 0;
        _synthesizer.Volume = 100;
    }

    public void Speak(string text)
    {
        _synthesizer.SpeakAsyncCancelAll();
        _synthesizer.SpeakAsync(text);
    }

    public void Pause()
    {
        _synthesizer.Pause();
    }

    public void Resume()
    {
        _synthesizer.Resume();
    }

    public void Stop()
    {
        _synthesizer.SpeakAsyncCancelAll();
    }

    public void SetRate(int rate)
    {
        _synthesizer.Rate = rate;
    }

    public List<string> GetVoices()
    {
        return _synthesizer
            .GetInstalledVoices()
            .Select(v => v.VoiceInfo.Name)
            .ToList();
    }

    public void SetVoice(string voiceName)
    {
        _synthesizer.SelectVoice(voiceName);
    }
}
