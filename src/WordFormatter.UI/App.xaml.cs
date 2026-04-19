using System.Windows;

namespace WordFormatter.UI
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // معالجة الأخطاء غير المتوقعة
            DispatcherUnhandledException += (s, args) =>
            {
                MessageBox.Show(
                    $"خطأ غير متوقع:\n{args.Exception.Message}",
                    "خطأ",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                args.Handled = true;
            };
        }
    }
}
