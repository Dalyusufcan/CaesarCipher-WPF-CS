using System.Collections.ObjectModel;
using System.Windows;

namespace wpf
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<string> EncryptionHistory { get; } = new();
        public ObservableCollection<string> DecryptionHistory { get; } = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private int GetShift()
        {
            if (int.TryParse(ShiftKeyBox.Text?.Trim(), out int shift))
                return Math.Abs(shift) % 26;

            MessageBox.Show("Please enter a valid shift key (integer 1–25).",
                            "Invalid Shift", MessageBoxButton.OK, MessageBoxImage.Warning);
            return 3;
        }

        private static string FormatEntry(string input, string output, int shift)
            => $"[{DateTime.Now:HH:mm:ss}][{shift}] {input} -> {output}";


        private void EncryptButton_Click(object sender, RoutedEventArgs e)
        {
            string inputText = InputTextBox.Text;

            if (string.IsNullOrWhiteSpace(inputText))
            {
                MessageBox.Show("Please enter some text to encrypt.",
                                "Empty Input", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int shift = GetShift();

            string result = SezarMotoru.Sifrele(inputText, shift);

            OutputTextBox.Text = result;
            EncryptionHistory.Insert(0, FormatEntry(inputText, result, shift));
        }

        private void DecryptButton_Click(object sender, RoutedEventArgs e)
        {
            string inputText = InputTextBox.Text;

            if (string.IsNullOrWhiteSpace(inputText))
            {
                MessageBox.Show("Please enter some text to decrypt.",
                                "Empty Input", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int shift = GetShift();

            string result = AntiSezarMotoru.AntiSifrele(inputText, shift);

            OutputTextBox.Text = result;
            DecryptionHistory.Insert(0, FormatEntry(inputText, result, shift));
        }
    }
}