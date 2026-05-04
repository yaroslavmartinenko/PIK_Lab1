namespace SurveyWinForms;

public partial class Form1 : Form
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

    public Form1()
    {
        InitializeComponent();
        // Shown fires after the form is fully rendered — розміри вже остаточні
        Shown += (_, _) => AdjustTableWidth(null, EventArgs.Empty);
    }

    // ── Layout helper ──────────────────────────────────────────────

    private void AdjustTableWidth(object? sender, EventArgs e)
    {
        tblQuestions.Width = pnlContent.ClientSize.Width;
    }

    // ── Numeric-only keyboard filter ───────────────────────────────

    private void IntegerOnly_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            e.Handled = true;
    }

    // ── Range validators ──────────────────────────────────────────

    private void ValidateAge_TextChanged(object? sender, EventArgs e) =>
        Validate(txtQ2, txtQ2.Text, 16, 99, "Введіть вік від 16 до 99");

    private void ValidateCourse_TextChanged(object? sender, EventArgs e) =>
        Validate(txtQ5, txtQ5.Text, 1, 6, "Введіть курс від 1 до 6");

    private void ValidateGrade_TextChanged(object? sender, EventArgs e) =>
        Validate(txtQ6, txtQ6.Text, 1, 100, "Введіть бал від 1 до 100");

    private void Validate(TextBox box, string text, int min, int max, string message)
    {
        if (string.IsNullOrEmpty(text))
        {
            errorProvider.SetError(box, "");
            box.BackColor = SystemColors.Window;
            return;
        }

        bool valid = int.TryParse(text, out int val) && val >= min && val <= max;
        errorProvider.SetError(box, valid ? "" : message);
        box.BackColor = valid ? SystemColors.Window : Color.FromArgb(255, 235, 238);
    }

    private bool HasErrors()
    {
        // Re-trigger validation for fields that may have been left empty
        ValidateAge_TextChanged(null, EventArgs.Empty);
        ValidateCourse_TextChanged(null, EventArgs.Empty);
        ValidateGrade_TextChanged(null, EventArgs.Empty);

        return errorProvider.GetError(txtQ2) != "" ||
               errorProvider.GetError(txtQ5) != "" ||
               errorProvider.GetError(txtQ6) != "";
    }

    // ── Buttons ───────────────────────────────────────────────────

    private void btnSave_Click(object? sender, EventArgs e)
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
                "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (HasErrors())
        {
            MessageBox.Show("Виправте помилки у числових полях перед збереженням.",
                "Помилки валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string path = GetSavePath();
        SaveToFile(path, answers);
        lblStatus.Text = $"Збережено: {path}";
        MessageBox.Show($"Відповіді успішно збережено!\n\nФайл: {path}",
            "Збережено", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show("Очистити всі відповіді?", "Підтвердження",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        foreach (var t in new[] { txtQ1, txtQ2, txtQ3, txtQ4, txtQ5, txtQ6, txtQ7 })
        {
            t.Clear();
            t.BackColor = SystemColors.Window;
        }
        txtQ8.Clear();
        errorProvider.Clear();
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
