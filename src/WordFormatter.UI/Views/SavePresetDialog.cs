using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WordFormatter.UI.Views
{
    /// <summary>
    /// نافذة حفظ الـ Preset - مبنية بالكامل بـ C# بدون XAML
    /// لتجنب مشاكل الـ Designer
    /// </summary>
    public class SavePresetDialog : Window
    {
        private readonly TextBox _nameBox;
        public string PresetName { get; private set; } = string.Empty;

        public SavePresetDialog()
        {
            // Window settings
            Title                  = "حفظ الإعدادات";
            Width                  = 380;
            Height                 = 165;
            ResizeMode             = ResizeMode.NoResize;
            WindowStartupLocation  = WindowStartupLocation.CenterOwner;
            FlowDirection          = FlowDirection.RightToLeft;
            Background             = new SolidColorBrush(Color.FromRgb(0xF5, 0xF7, 0xFA));

            // Root grid
            var root = new Grid { Margin = new Thickness(20) };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(10) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(14) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Label
            var label = new TextBlock
            {
                Text       = "اسم الإعداد المحفوظ (Profile)",
                FontFamily = new FontFamily("Segoe UI"),
                FontSize   = 13,
                Foreground = new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x2E))
            };
            Grid.SetRow(label, 0);

            // TextBox
            _nameBox = new TextBox
            {
                FontFamily    = new FontFamily("Segoe UI"),
                FontSize      = 13,
                Padding       = new Thickness(8, 6, 8, 6),
                BorderBrush   = new SolidColorBrush(Color.FromRgb(0xD0, 0xD7, 0xE3)),
                BorderThickness = new Thickness(1),
                Background    = Brushes.White
            };
            _nameBox.KeyDown += (s, e) =>
            {
                if (e.Key == System.Windows.Input.Key.Enter) TrySave();
            };
            Grid.SetRow(_nameBox, 2);

            // Buttons panel
            var btnPanel = new StackPanel { Orientation = Orientation.Horizontal };
            Grid.SetRow(btnPanel, 4);

            var saveBtn = new Button
            {
                Content         = "حفظ",
                Width           = 90,
                Height          = 34,
                Margin          = new Thickness(0, 0, 10, 0),
                Background      = new SolidColorBrush(Color.FromRgb(0x2E, 0x75, 0xB6)),
                Foreground      = Brushes.White,
                FontFamily      = new FontFamily("Segoe UI"),
                FontSize        = 13,
                BorderThickness = new Thickness(0),
                Cursor          = System.Windows.Input.Cursors.Hand
            };
            saveBtn.Click += (s, e) => TrySave();

            var cancelBtn = new Button
            {
                Content         = "إلغاء",
                Width           = 90,
                Height          = 34,
                Background      = Brushes.White,
                Foreground      = new SolidColorBrush(Color.FromRgb(0x2E, 0x75, 0xB6)),
                FontFamily      = new FontFamily("Segoe UI"),
                FontSize        = 13,
                BorderBrush     = new SolidColorBrush(Color.FromRgb(0x2E, 0x75, 0xB6)),
                BorderThickness = new Thickness(1.5),
                Cursor          = System.Windows.Input.Cursors.Hand
            };
            cancelBtn.Click += (s, e) => { DialogResult = false; Close(); };

            btnPanel.Children.Add(saveBtn);
            btnPanel.Children.Add(cancelBtn);

            root.Children.Add(label);
            root.Children.Add(_nameBox);
            root.Children.Add(btnPanel);

            Content = root;

            Loaded += (s, e) => _nameBox.Focus();
        }

        private void TrySave()
        {
            if (string.IsNullOrWhiteSpace(_nameBox.Text))
            {
                MessageBox.Show("يرجى إدخال اسم للإعداد", "تنبيه",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                _nameBox.Focus();
                return;
            }
            PresetName   = _nameBox.Text.Trim();
            DialogResult = true;
            Close();
        }
    }
}
