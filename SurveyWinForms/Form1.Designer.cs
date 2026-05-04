namespace SurveyWinForms;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        pnlHeader   = new Panel();
        lblTitle    = new Label();
        lblSubtitle = new Label();
        pnlAccent   = new Panel();

        pnlContent   = new Panel();
        tblQuestions = new TableLayoutPanel();

        lblQ1 = MakeLbl("1. Ім'я та прізвище:");
        lblQ2 = MakeLbl("2. Вік:");
        lblQ3 = MakeLbl("3. Місто проживання:");
        lblQ4 = MakeLbl("4. Навчальний заклад / організація:");
        lblQ5 = MakeLbl("5. Курс навчання (1–6):");
        lblQ6 = MakeLbl("6. Середній бал успішності (1–100):");
        lblQ7 = MakeLbl("7. Улюблена навчальна дисципліна:");
        lblQ8 = MakeLbl("8. Відгук про навчальний процес:");

        txtQ1 = MakeTxt(); txtQ2 = MakeTxt(); txtQ3 = MakeTxt(); txtQ4 = MakeTxt();
        txtQ5 = MakeTxt(); txtQ6 = MakeTxt(); txtQ7 = MakeTxt();
        txtQ8 = new RichTextBox();

        pnlFooter  = new Panel();
        tblFooter  = new TableLayoutPanel();
        lblStatus  = new Label();
        btnClear   = new Button();
        btnSave    = new Button();

        errorProvider = new ErrorProvider(components);

        SuspendLayout();

        // ══════════════════════════════════════════════════════════
        // HEADER
        // Controls.Add порядок для DockStyle.Top: останній доданий
        // отримує найвищий z-order і займає верхню позицію першим.
        // Тому: pnlAccent (Bottom) → lblSubtitle (Top, нижче) → lblTitle (Top, зверху)
        // ══════════════════════════════════════════════════════════
        pnlHeader.Dock      = DockStyle.Top;
        pnlHeader.Height    = 72;
        pnlHeader.BackColor = Color.FromArgb(26, 35, 126);
        pnlHeader.Padding   = new Padding(20, 0, 20, 0);

        pnlAccent.Dock      = DockStyle.Bottom;
        pnlAccent.Height    = 3;
        pnlAccent.BackColor = Color.FromArgb(255, 193, 7);

        lblSubtitle.Text      = "Будь ласка, заповніть усі поля та збережіть відповіді";
        lblSubtitle.Dock      = DockStyle.Bottom;
        lblSubtitle.Height    = 20;
        lblSubtitle.Font      = new Font("Segoe UI", 8.5F);
        lblSubtitle.ForeColor = Color.FromArgb(197, 202, 233);
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

        lblTitle.Text      = "Форма опитування";
        lblTitle.Dock      = DockStyle.Fill;
        lblTitle.Font      = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        // Порядок важливий: Bottom-елементи в першу чергу, потім Fill
        pnlHeader.Controls.Add(lblTitle);     // Fill — займає залишок
        pnlHeader.Controls.Add(lblSubtitle);  // Bottom — знизу
        pnlHeader.Controls.Add(pnlAccent);    // Bottom — під subtitle

        // ══════════════════════════════════════════════════════════
        // CONTENT  (автоскрол + таблиця питань)
        // ══════════════════════════════════════════════════════════
        pnlContent.Dock       = DockStyle.Fill;
        pnlContent.AutoScroll = true;
        pnlContent.BackColor  = Color.FromArgb(245, 245, 245);
        pnlContent.Padding    = new Padding(20, 14, 20, 10);
        pnlContent.Resize    += AdjustTableWidth;

        tblQuestions.AutoSize     = true;
        tblQuestions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblQuestions.Location     = new Point(0, 0);
        tblQuestions.ColumnCount  = 2;
        tblQuestions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 248F));
        tblQuestions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblQuestions.RowCount = 8;
        for (int i = 0; i < 8; i++)
            tblQuestions.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblQuestions.BackColor       = Color.White;
        tblQuestions.Padding         = new Padding(14, 8, 14, 12);
        tblQuestions.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;

        tblQuestions.Controls.Add(lblQ1, 0, 0); tblQuestions.Controls.Add(txtQ1, 1, 0);
        tblQuestions.Controls.Add(lblQ2, 0, 1); tblQuestions.Controls.Add(txtQ2, 1, 1);
        tblQuestions.Controls.Add(lblQ3, 0, 2); tblQuestions.Controls.Add(txtQ3, 1, 2);
        tblQuestions.Controls.Add(lblQ4, 0, 3); tblQuestions.Controls.Add(txtQ4, 1, 3);
        tblQuestions.Controls.Add(lblQ5, 0, 4); tblQuestions.Controls.Add(txtQ5, 1, 4);
        tblQuestions.Controls.Add(lblQ6, 0, 5); tblQuestions.Controls.Add(txtQ6, 1, 5);
        tblQuestions.Controls.Add(lblQ7, 0, 6); tblQuestions.Controls.Add(txtQ7, 1, 6);
        tblQuestions.Controls.Add(lblQ8, 0, 7); tblQuestions.Controls.Add(txtQ8, 1, 7);

        txtQ8.Anchor      = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
        txtQ8.Margin      = new Padding(0, 6, 4, 6);
        txtQ8.MinimumSize = new Size(0, 72);
        txtQ8.Font        = new Font("Segoe UI", 10F);
        txtQ8.BorderStyle = BorderStyle.FixedSingle;

        pnlContent.Controls.Add(tblQuestions);

        // ══════════════════════════════════════════════════════════
        // FOOTER  — TableLayoutPanel щоб уникнути плутанини z-order
        // Колонки: [статус *%] [Очистити auto] [Зберегти auto]
        // ══════════════════════════════════════════════════════════
        pnlFooter.Dock      = DockStyle.Bottom;
        pnlFooter.Height    = 54;
        pnlFooter.BackColor = Color.FromArgb(236, 239, 241);
        pnlFooter.Padding   = new Padding(20, 9, 20, 9);

        tblFooter.Dock            = DockStyle.Fill;
        tblFooter.ColumnCount     = 3;
        tblFooter.RowCount        = 1;
        tblFooter.Margin          = new Padding(0);
        tblFooter.Padding         = new Padding(0);
        tblFooter.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;
        tblFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblFooter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblFooter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblStatus.Dock      = DockStyle.Fill;
        lblStatus.Font      = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblStatus.ForeColor = Color.FromArgb(46, 125, 50);
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;

        btnClear.Text      = "Очистити";
        btnClear.Size      = new Size(110, 36);
        btnClear.Margin    = new Padding(0, 0, 10, 0);
        btnClear.Font      = new Font("Segoe UI", 10F);
        btnClear.BackColor = Color.White;
        btnClear.ForeColor = Color.FromArgb(60, 60, 60);
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 190);
        btnClear.Cursor    = Cursors.Hand;
        btnClear.Anchor    = AnchorStyles.None;
        btnClear.Click    += btnClear_Click;

        btnSave.Text      = "Зберегти відповіді";
        btnSave.Size      = new Size(172, 36);
        btnSave.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSave.BackColor = Color.FromArgb(21, 101, 192);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Cursor    = Cursors.Hand;
        btnSave.Anchor    = AnchorStyles.None;
        btnSave.Click    += btnSave_Click;

        tblFooter.Controls.Add(lblStatus, 0, 0);
        tblFooter.Controls.Add(btnClear,  1, 0);
        tblFooter.Controls.Add(btnSave,   2, 0);

        pnlFooter.Controls.Add(tblFooter);

        // ══════════════════════════════════════════════════════════
        // ERROR PROVIDER
        // ══════════════════════════════════════════════════════════
        errorProvider.ContainerControl = this;
        errorProvider.BlinkStyle       = ErrorBlinkStyle.NeverBlink;
        errorProvider.SetIconPadding(txtQ2, -20);
        errorProvider.SetIconPadding(txtQ5, -20);
        errorProvider.SetIconPadding(txtQ6, -20);

        // ══════════════════════════════════════════════════════════
        // NUMERIC EVENTS
        // ══════════════════════════════════════════════════════════
        txtQ2.KeyPress    += IntegerOnly_KeyPress;
        txtQ2.TextChanged += ValidateAge_TextChanged;
        txtQ5.KeyPress    += IntegerOnly_KeyPress;
        txtQ5.TextChanged += ValidateCourse_TextChanged;
        txtQ6.KeyPress    += IntegerOnly_KeyPress;
        txtQ6.TextChanged += ValidateGrade_TextChanged;

        // ══════════════════════════════════════════════════════════
        // FORM
        // Controls.Add: Fill першим (обробляється останнім),
        //               потім Bottom, потім Top (обробляється першим)
        // ══════════════════════════════════════════════════════════
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(700, 600);
        MinimumSize         = new Size(580, 500);
        Text                = "Форма опитування — Windows Forms";
        BackColor           = Color.White;
        Font                = new Font("Segoe UI", 9F);

        Controls.Add(pnlContent);  // Fill
        Controls.Add(pnlFooter);   // Bottom
        Controls.Add(pnlHeader);   // Top (доданий останнім = найвищий z-order = обробляється першим)

        ResumeLayout(false);
        PerformLayout();
    }

    // Мітка питання: фіксована висота гарантує нормальну висоту рядка в AutoSize TableLayout
    private static Label MakeLbl(string text) => new()
    {
        Text      = text,
        Anchor    = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom,
        Margin    = new Padding(0, 8, 10, 4),
        Height    = 38,
        Font      = new Font("Segoe UI", 10F),
        ForeColor = Color.FromArgb(40, 40, 40),
        TextAlign = ContentAlignment.MiddleLeft,
        AutoSize  = false
    };

    // TextBox: Anchor замість Dock=Fill — дозволяє AutoSize рядку отримати висоту з Height
    private static TextBox MakeTxt() => new()
    {
        Anchor      = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
        Margin      = new Padding(0, 6, 4, 6),
        Height      = 28,
        Font        = new Font("Segoe UI", 10F),
        BorderStyle = BorderStyle.FixedSingle
    };

    private Panel            pnlHeader, pnlContent, pnlFooter, pnlAccent;
    private Label            lblTitle, lblSubtitle;
    private TableLayoutPanel tblQuestions, tblFooter;
    private Label            lblQ1, lblQ2, lblQ3, lblQ4, lblQ5, lblQ6, lblQ7, lblQ8;
    private TextBox          txtQ1, txtQ2, txtQ3, txtQ4, txtQ5, txtQ6, txtQ7;
    private RichTextBox      txtQ8;
    private Button           btnSave, btnClear;
    private Label            lblStatus;
    private ErrorProvider    errorProvider;
}
