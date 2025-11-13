using System.Windows;

namespace ClaudeWpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // Application startup logic can be added here
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);
            // Application cleanup logic can be added here
        }
    }
}
