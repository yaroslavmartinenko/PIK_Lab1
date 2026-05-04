using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SurveyWPF;

public partial class MainWindow : Window
{
    private static readonly string[] Questions =
    {
        "Ім'я та прізвище",
        "Вік",
        "Місто проживання",
        "Навчальний заклад / організація",
        "Курс навчання",
        "Середній бал успішності",
        "Улюблена навчальна дисципліна",
        "Відгук про навчальний процес"
    };

    private static readonly Brush ErrorBg  = new SolidColorBrush(Color.FromArgb(255, 255, 235, 238));
    private static readonly Brush NormalBg = Brushes.White;

    public MainWindow()
    {
        InitializeComponent();
    }

    // ── Numeric-only input guards ──────────────────────────────────

    private void NumericOnly_PreviewInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !e.Text.All(char.IsDigit);
    }

    private void NumericOnly_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetDataPresent(typeof(string)))
        {
            if (!((string)e.DataObject.GetData(typeof(string))!).All(char.IsDigit))
                e.CancelCommand();
        }
        else
        {
            e.CancelCommand();
        }
    }

    // ── Range validators ──────────────────────────────────────────

    private void Age_TextChanged(object sender, TextChangedEventArgs e)    => ValidateRange(txtQ2, errQ2, 16, 99);
    private void Course_TextChanged(object sender, TextChangedEventArgs e)  => ValidateRange(txtQ5, errQ5, 1,  6);
    private void Grade_TextChanged(object sender, TextChangedEventArgs e)   => ValidateRange(txtQ6, errQ6, 1, 100);

    private static void ValidateRange(TextBox box, TextBlock err, int min, int max)
    {
        string text = box.Text;

        if (string.IsNullOrEmpty(text))
        {
            err.Visibility = Visibility.Collapsed;
            box.Background = NormalBg;
            return;
        }

        bool valid = int.TryParse(text, out int val) && val >= min && val <= max;
        err.Visibility = valid ? Visibility.Collapsed : Visibility.Visible;
        box.Background = valid ? NormalBg : ErrorBg;
    }

    private bool AllValid()
    {
        // Trigger validation explicitly in case fields were never touched
        ValidateRange(txtQ2, errQ2, 16, 99);
        ValidateRange(txtQ5, errQ5, 1, 6);
        ValidateRange(txtQ6, errQ6, 1, 100);

        return errQ2.Visibility == Visibility.Collapsed &&
               errQ5.Visibility == Visibility.Collapsed &&
               errQ6.Visibility == Visibility.Collapsed;
    }

    // ── Buttons ───────────────────────────────────────────────────

    private void btnSave_Click(object sender, RoutedEventArgs e)
    {
        string[] answers =
        {
            txtQ1.Text.Trim(), txtQ2.Text.Trim(), txtQ3.Text.Trim(),
            txtQ4.Text.Trim(), txtQ5.Text.Trim(), txtQ6.Text.Trim(),
            txtQ7.Text.Trim(), txtQ8.Text.Trim()
        };

        if (answers.All(string.IsNullOrEmpty))
        {
            MessageBox.Show("Будь ласка, дайте відповідь хоча б на одне запитання.",
                "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!AllValid())
        {
            MessageBox.Show("Виправте помилки у числових полях перед збереженням.",
                "Помилки валідації", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        string path = GetSavePath();
        SaveToFile(path, answers);
        lblStatus.Text = $"Збережено: {path}";
        MessageBox.Show($"Відповіді успішно збережено!\n\nФайл: {path}",
            "Збережено", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void btnClear_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show("Очистити всі відповіді?", "Підтвердження",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        foreach (var box in new[] { txtQ1, txtQ2, txtQ3, txtQ4, txtQ5, txtQ6, txtQ7, txtQ8 })
        {
            box.Clear();
            box.Background = NormalBg;
        }
        errQ2.Visibility = Visibility.Collapsed;
        errQ5.Visibility = Visibility.Collapsed;
        errQ6.Visibility = Visibility.Collapsed;
        lblStatus.Text = "";
        txtQ1.Focus();
    }

    // ── File I/O ──────────────────────────────────────────────────

    private void SaveToFile(string path, string[] answers)
    {
        using var w = new StreamWriter(path, false, System.Text.Encoding.UTF8);
        w.WriteLine("========================================");
        w.WriteLine("         РЕЗУЛЬТАТИ ОПИТУВАННЯ");
        w.WriteLine("========================================");
        w.WriteLine($"Дата та час: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        w.WriteLine("----------------------------------------");
        w.WriteLine();
        for (int i = 0; i < Questions.Length; i++)
        {
            w.WriteLine($"Питання {i + 1}: {Questions[i]}");
            w.WriteLine($"Відповідь:  {(string.IsNullOrEmpty(answers[i]) ? "(не вказано)" : answers[i])}");
            w.WriteLine();
        }
        w.WriteLine("========================================");
    }

    private static string GetSavePath()
    {
        string dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "SurveyResults");
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, $"survey_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
    }
}
