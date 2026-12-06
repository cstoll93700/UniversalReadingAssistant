using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using UniversalReadingAssistant.Core.Services;
using UniversalReadingAssistant.DocumentReaders;
using UniversalReadingAssistant.TextToSpeech;

namespace UniversalReadingAssistant.UI;

public partial class MainWindow : Window
{
    private readonly SpeechService _speechService;

    public MainWindow()
    {
        InitializeComponent();

        _speechService = new SpeechService();

        OpenPdfButton.Click += OpenPdfButton_Click;
        ReadButton.Click += ReadButton_Click;
        PauseButton.Click += PauseButton_Click;
        ResumeButton.Click += ResumeButton_Click;
        StopButton.Click += StopButton_Click;

        SpeedSlider.ValueChanged += SpeedSlider_ValueChanged;

        foreach (var voice in _speechService.GetVoices())
        {
            VoiceComboBox.Items.Add(voice);
        }

        if (VoiceComboBox.Items.Count > 0)
        {
            VoiceComboBox.SelectedIndex = 0;
        }

        VoiceComboBox.SelectionChanged += VoiceComboBox_SelectionChanged;
    }

    private async void OpenPdfButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "Supported Files|*.pdf;*.txt;*.epub;*.docx|PDF Files|*.pdf|Text Files|*.txt|EPUB Files|*.epub|DOCX Files|*.docx"
        };

        if (dialog.ShowDialog() == true)
        {
            var reader =
                DocumentReaderFactory.Create(dialog.FileName);

            var document =
                await reader.ReadAsync(dialog.FileName);

            ContentBox.Text =
                TextFormatter.Clean(document.Content);
        }
    }

    private void ReadButton_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(ContentBox.Text))
        {
            _speechService.Speak(ContentBox.Text);
        }
    }

    private void PauseButton_Click(object sender, RoutedEventArgs e)
    {
        _speechService.Pause();
    }

    private void ResumeButton_Click(object sender, RoutedEventArgs e)
    {
        _speechService.Resume();
    }

    private void StopButton_Click(object sender, RoutedEventArgs e)
    {
        _speechService.Stop();
    }

    private void SpeedSlider_ValueChanged(
        object sender,
        RoutedPropertyChangedEventArgs<double> e)
    {
        int rate = (int)SpeedSlider.Value;

        SpeedText.Text = rate.ToString();

        _speechService.SetRate(rate);
    }

    private void VoiceComboBox_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (VoiceComboBox.SelectedItem is string voice)
        {
            _speechService.SetVoice(voice);
        }
    }
}