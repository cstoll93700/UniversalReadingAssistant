namespace UniversalReadingAssistant.Core.Interfaces;

public interface ISpeechService
{
    void Speak(string text);
    void Pause();
    void Resume();
    void Stop();

    void SetRate(int rate);

    List<string> GetVoices();

    void SetVoice(string voiceName);
}