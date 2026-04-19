using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using WordFormatter.Core.Models;
using WordFormatter.Core.Services;
using TextAlignment = WordFormatter.Core.Models.TextAlignment;

namespace WordFormatter.UI.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        // ─── Services ─────────────────────────────────────────
        private readonly PresetManager _presetManager = new();

        // ─── Fields ───────────────────────────────────────────
        private string _inputFilePath = string.Empty;
        private string _outputFilePath = string.Empty;
        private string _statusMessage = "جاهز. اختر ملف Word للبدء.";
        private int _progressValue = 0;
        private bool _isProcessing = false;
        private bool _hasFile = false;
        private string _selectedPreset = string.Empty;
        private DocumentInfo? _docInfo;
        private ObservableCollection<string> _logMessages = new();
        private CancellationTokenSource? _cts;

        // ─── Settings ─────────────────────────────────────────
        private FormattingSettings _settings = new();
        public FormattingSettings Settings
        {
            get => _settings;
            set { _settings = value; OnPropertyChanged(); OnAllSettingsChanged(); }
        }

        // ─── File Properties ──────────────────────────────────
        public string InputFilePath
        {
            get => _inputFilePath;
            set
            {
                _inputFilePath = value;
                OnPropertyChanged();
                HasFile = !string.IsNullOrEmpty(value);

                if (HasFile)
                {
                    // اقتراح اسم الملف الناتج
                    var dir = System.IO.Path.GetDirectoryName(value) ?? "";
                    var name = System.IO.Path.GetFileNameWithoutExtension(value);
                    OutputFilePath = System.IO.Path.Combine(dir, $"{name}_منسق.docx");
                    LoadDocumentInfo();
                }
            }
        }

        public string OutputFilePath
        {
            get => _outputFilePath;
            set { _outputFilePath = value; OnPropertyChanged(); }
        }

        public bool HasFile
        {
            get => _hasFile;
            set { _hasFile = value; OnPropertyChanged(); }
        }

        // ─── Status ───────────────────────────────────────────
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public int ProgressValue
        {
            get => _progressValue;
            set { _progressValue = value; OnPropertyChanged(); }
        }

        public bool IsProcessing
        {
            get => _isProcessing;
            set
            {
                _isProcessing = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanProcess));
            }
        }

        public bool CanProcess => HasFile && !IsProcessing &&
                                  !string.IsNullOrEmpty(OutputFilePath);

        // ─── Document Info ────────────────────────────────────
        public DocumentInfo? DocInfo
        {
            get => _docInfo;
            set { _docInfo = value; OnPropertyChanged(); }
        }

        // ─── Presets ──────────────────────────────────────────
        public ObservableCollection<string> Presets { get; } = new();

        public string SelectedPreset
        {
            get => _selectedPreset;
            set { _selectedPreset = value; OnPropertyChanged(); }
        }

        // ─── Log ──────────────────────────────────────────────
        public ObservableCollection<string> LogMessages => _logMessages;

        // ─── Settings Shortcuts ───────────────────────────────
        // Arabic Paragraph
        public string ArabicFontName
        {
            get => Settings.ArabicParagraph.FontName;
            set { Settings.ArabicParagraph.FontName = value; OnPropertyChanged(); }
        }
        public double ArabicFontSize
        {
            get => Settings.ArabicParagraph.FontSize;
            set { Settings.ArabicParagraph.FontSize = value; OnPropertyChanged(); }
        }
        public TextAlignment ArabicAlignment
        {
            get => Settings.ArabicParagraph.Alignment;
            set { Settings.ArabicParagraph.Alignment = value; OnPropertyChanged(); }
        }
        public double ArabicLineSpacing
        {
            get => Settings.ArabicParagraph.LineSpacing;
            set { Settings.ArabicParagraph.LineSpacing = value; OnPropertyChanged(); }
        }
        public double ArabicSpaceBefore
        {
            get => Settings.ArabicParagraph.SpaceBefore;
            set { Settings.ArabicParagraph.SpaceBefore = value; OnPropertyChanged(); }
        }
        public double ArabicSpaceAfter
        {
            get => Settings.ArabicParagraph.SpaceAfter;
            set { Settings.ArabicParagraph.SpaceAfter = value; OnPropertyChanged(); }
        }
        public bool ArabicBold
        {
            get => Settings.ArabicParagraph.Bold;
            set { Settings.ArabicParagraph.Bold = value; OnPropertyChanged(); }
        }

        // English Paragraph
        public string EnglishFontName
        {
            get => Settings.EnglishParagraph.FontName;
            set { Settings.EnglishParagraph.FontName = value; OnPropertyChanged(); }
        }
        public double EnglishFontSize
        {
            get => Settings.EnglishParagraph.FontSize;
            set { Settings.EnglishParagraph.FontSize = value; OnPropertyChanged(); }
        }
        public TextAlignment EnglishAlignment
        {
            get => Settings.EnglishParagraph.Alignment;
            set { Settings.EnglishParagraph.Alignment = value; OnPropertyChanged(); }
        }
        public double EnglishLineSpacing
        {
            get => Settings.EnglishParagraph.LineSpacing;
            set { Settings.EnglishParagraph.LineSpacing = value; OnPropertyChanged(); }
        }

        // Heading 1
        public string H1ArabicFont
        {
            get => Settings.Heading1.ArabicFontName;
            set { Settings.Heading1.ArabicFontName = value; OnPropertyChanged(); }
        }
        public string H1EnglishFont
        {
            get => Settings.Heading1.EnglishFontName;
            set { Settings.Heading1.EnglishFontName = value; OnPropertyChanged(); }
        }
        public double H1FontSize
        {
            get => Settings.Heading1.FontSize;
            set { Settings.Heading1.FontSize = value; OnPropertyChanged(); }
        }
        public bool H1Bold
        {
            get => Settings.Heading1.Bold;
            set { Settings.Heading1.Bold = value; OnPropertyChanged(); }
        }
        public string H1Color
        {
            get => Settings.Heading1.Color;
            set { Settings.Heading1.Color = value; OnPropertyChanged(); }
        }
        public TextAlignment H1Alignment
        {
            get => Settings.Heading1.Alignment;
            set { Settings.Heading1.Alignment = value; OnPropertyChanged(); }
        }

        // Heading 2
        public double H2FontSize
        {
            get => Settings.Heading2.FontSize;
            set { Settings.Heading2.FontSize = value; OnPropertyChanged(); }
        }
        public bool H2Bold
        {
            get => Settings.Heading2.Bold;
            set { Settings.Heading2.Bold = value; OnPropertyChanged(); }
        }
        public string H2Color
        {
            get => Settings.Heading2.Color;
            set { Settings.Heading2.Color = value; OnPropertyChanged(); }
        }

        // Heading 3
        public double H3FontSize
        {
            get => Settings.Heading3.FontSize;
            set { Settings.Heading3.FontSize = value; OnPropertyChanged(); }
        }

        // Table
        public string TableBodyFont
        {
            get => Settings.Table.BodyFontName;
            set { Settings.Table.BodyFontName = value; OnPropertyChanged(); }
        }
        public double TableBodyFontSize
        {
            get => Settings.Table.BodyFontSize;
            set { Settings.Table.BodyFontSize = value; OnPropertyChanged(); }
        }
        public string TableHeaderBgColor
        {
            get => Settings.Table.HeaderBackgroundColor;
            set { Settings.Table.HeaderBackgroundColor = value; OnPropertyChanged(); }
        }
        public bool TableUseAlternateColor
        {
            get => Settings.Table.UseAlternateRowColor;
            set { Settings.Table.UseAlternateRowColor = value; OnPropertyChanged(); }
        }
        public bool TableShowBorders
        {
            get => Settings.Table.ShowBorders;
            set { Settings.Table.ShowBorders = value; OnPropertyChanged(); }
        }

        // Advanced
        public bool AdvRemoveExtraSpaces
        {
            get => Settings.Advanced.RemoveExtraSpaces;
            set { Settings.Advanced.RemoveExtraSpaces = value; OnPropertyChanged(); }
        }
        public bool AdvFixArabicPunctuation
        {
            get => Settings.Advanced.FixArabicPunctuation;
            set { Settings.Advanced.FixArabicPunctuation = value; OnPropertyChanged(); }
        }
        public bool AdvRemoveEmptyParagraphs
        {
            get => Settings.Advanced.RemoveEmptyParagraphs;
            set { Settings.Advanced.RemoveEmptyParagraphs = value; OnPropertyChanged(); }
        }
        public bool AdvFixQuotationMarks
        {
            get => Settings.Advanced.FixQuotationMarks;
            set { Settings.Advanced.FixQuotationMarks = value; OnPropertyChanged(); }
        }

        // ─── Commands ─────────────────────────────────────────
        public ICommand BrowseInputCommand { get; }
        public ICommand BrowseOutputCommand { get; }
        public ICommand ApplyCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand LoadPresetCommand { get; }
        public ICommand SavePresetCommand { get; }
        public ICommand DeletePresetCommand { get; }
        public ICommand ResetSettingsCommand { get; }
        public ICommand ClearLogCommand { get; }
        public ICommand OpenOutputCommand { get; }

        // ─── Constructor ──────────────────────────────────────
        public MainViewModel()
        {
            BrowseInputCommand = new RelayCommand(_ => BrowseInput());
            BrowseOutputCommand = new RelayCommand(_ => BrowseOutput());
            ApplyCommand = new RelayCommand(_ => Apply(), _ => CanProcess);
            CancelCommand = new RelayCommand(_ => Cancel(), _ => IsProcessing);
            LoadPresetCommand = new RelayCommand(_ => LoadPreset(), _ => !string.IsNullOrEmpty(SelectedPreset));
            SavePresetCommand = new RelayCommand(_ => SavePreset());
            DeletePresetCommand = new RelayCommand(_ => DeletePreset(), _ => !string.IsNullOrEmpty(SelectedPreset));
            ResetSettingsCommand = new RelayCommand(_ => ResetSettings());
            ClearLogCommand = new RelayCommand(_ => LogMessages.Clear());
            OpenOutputCommand = new RelayCommand(_ => OpenOutput(), _ => System.IO.File.Exists(OutputFilePath));

            LoadPresets();
        }

        // ─── Command Implementations ──────────────────────────

        private void BrowseInput()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "اختر ملف Word",
                Filter = "ملفات Word (*.docx)|*.docx",
                Multiselect = false
            };
            if (dialog.ShowDialog() == true)
                InputFilePath = dialog.FileName;
        }

        private void BrowseOutput()
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Title = "حفظ الملف المنسق",
                Filter = "ملفات Word (*.docx)|*.docx",
                FileName = System.IO.Path.GetFileName(OutputFilePath)
            };
            if (dialog.ShowDialog() == true)
                OutputFilePath = dialog.FileName;
        }

        private async void Apply()
        {
            if (!CanProcess) return;

            try
            {
                IsProcessing = true;
                ProgressValue = 0;
                LogMessages.Clear();
                _cts = new CancellationTokenSource();

                var processor = new DocumentProcessor(_settings);
                processor.ProgressChanged += (pct, msg) =>
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        ProgressValue = pct;
                        StatusMessage = msg;
                    });
                };
                processor.LogMessage += msg =>
                {
                    Application.Current.Dispatcher.Invoke(() =>
                        LogMessages.Insert(0, msg));
                };

                await processor.ProcessAsync(InputFilePath, OutputFilePath, _cts.Token);

                StatusMessage = "✅ تم التنسيق بنجاح!";
                MessageBox.Show(
                    $"تم إنشاء الملف المنسق بنجاح:\n{OutputFilePath}",
                    "تم بنجاح",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (OperationCanceledException)
            {
                StatusMessage = "⚠️ تم إلغاء العملية";
                ProgressValue = 0;
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ خطأ: {ex.Message}";
                MessageBox.Show(
                    $"حدث خطأ:\n{ex.Message}",
                    "خطأ",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                IsProcessing = false;
                _cts = null;
            }
        }

        private void Cancel()
        {
            _cts?.Cancel();
            StatusMessage = "جاري الإلغاء...";
        }

        private void LoadPreset()
        {
            if (string.IsNullOrEmpty(SelectedPreset)) return;
            var loaded = _presetManager.Load(SelectedPreset);
            if (loaded != null)
            {
                Settings = loaded;
                StatusMessage = $"تم تحميل الإعدادات: {SelectedPreset}";
            }
        }

        private void SavePreset()
        {
            var dialog = new Views.SavePresetDialog();
            if (dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.PresetName))
            {
                _presetManager.Save(_settings, dialog.PresetName);
                LoadPresets();
                SelectedPreset = dialog.PresetName;
                StatusMessage = $"تم حفظ الإعدادات: {dialog.PresetName}";
            }
        }

        private void DeletePreset()
        {
            if (string.IsNullOrEmpty(SelectedPreset)) return;
            var result = MessageBox.Show(
                $"هل تريد حذف الإعداد '{SelectedPreset}'؟",
                "تأكيد الحذف",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _presetManager.Delete(SelectedPreset);
                LoadPresets();
                SelectedPreset = string.Empty;
            }
        }

        private void ResetSettings()
        {
            Settings = new FormattingSettings();
            StatusMessage = "تم إعادة ضبط الإعدادات الافتراضية";
        }

        private void OpenOutput()
        {
            if (System.IO.File.Exists(OutputFilePath))
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = OutputFilePath,
                    UseShellExecute = true
                });
        }

        private void LoadPresets()
        {
            Presets.Clear();
            foreach (var p in _presetManager.GetAllPresets())
                Presets.Add(p);
        }

        private void LoadDocumentInfo()
        {
            try
            {
                DocInfo = DocumentProcessor.GetDocumentInfo(InputFilePath);
            }
            catch { DocInfo = null; }
        }

        private void OnAllSettingsChanged()
        {
            OnPropertyChanged(nameof(ArabicFontName));
            OnPropertyChanged(nameof(ArabicFontSize));
            OnPropertyChanged(nameof(ArabicAlignment));
            OnPropertyChanged(nameof(ArabicLineSpacing));
            OnPropertyChanged(nameof(ArabicSpaceBefore));
            OnPropertyChanged(nameof(ArabicSpaceAfter));
            OnPropertyChanged(nameof(ArabicBold));
            OnPropertyChanged(nameof(EnglishFontName));
            OnPropertyChanged(nameof(EnglishFontSize));
            OnPropertyChanged(nameof(EnglishAlignment));
            OnPropertyChanged(nameof(EnglishLineSpacing));
            OnPropertyChanged(nameof(H1ArabicFont));
            OnPropertyChanged(nameof(H1EnglishFont));
            OnPropertyChanged(nameof(H1FontSize));
            OnPropertyChanged(nameof(H1Bold));
            OnPropertyChanged(nameof(H1Color));
            OnPropertyChanged(nameof(H1Alignment));
            OnPropertyChanged(nameof(H2FontSize));
            OnPropertyChanged(nameof(H2Bold));
            OnPropertyChanged(nameof(H2Color));
            OnPropertyChanged(nameof(H3FontSize));
            OnPropertyChanged(nameof(TableBodyFont));
            OnPropertyChanged(nameof(TableBodyFontSize));
            OnPropertyChanged(nameof(TableHeaderBgColor));
            OnPropertyChanged(nameof(TableUseAlternateColor));
            OnPropertyChanged(nameof(TableShowBorders));
            OnPropertyChanged(nameof(AdvRemoveExtraSpaces));
            OnPropertyChanged(nameof(AdvFixArabicPunctuation));
            OnPropertyChanged(nameof(AdvRemoveEmptyParagraphs));
            OnPropertyChanged(nameof(AdvFixQuotationMarks));
        }

        // ─── INotifyPropertyChanged ───────────────────────────
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    // ─── RelayCommand ─────────────────────────────────────────
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
        public void Execute(object? parameter) => _execute(parameter);

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}
