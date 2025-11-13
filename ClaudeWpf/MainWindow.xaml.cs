using System;
using System.Windows;

namespace ClaudeWpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void SayHelloButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter your name!", "Input Required",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string greeting = $"Hello, {name}!\n\n" +
                            $"Welcome to the ClaudeWpf Desktop Application.\n" +
                            $"Current time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n\n" +
                            $"This is a sample WPF application built with C# and .NET 8.";

            OutputTextBlock.Text = greeting;
        }
    }
}
