namespace Top;

public partial class Form1 : Form
{
    private const decimal UahToUsdRate = 40.00m;

    private readonly TextBox _textInput = new();
    private readonly Label _lengthResultLabel = new();
    private readonly TextBox _uahInput = new();
    private readonly Label _usdResultLabel = new();
    private readonly Label _changeableLabel = new();

    public Form1()
    {
        InitializeComponent();
        Text = "топ";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 520;
        Height = 420;

        BuildUi();
    }

    private void BuildUi()
    {
        var lbl1 = new Label
        {
            Text = " Введіть текст:",
            Left = 20,
            Top = 20,
            AutoSize = true
        };

        _textInput.Left = 20;
        _textInput.Top = 45;
        _textInput.Width = 460;

        var countButton = new Button
        {
            Text = "Порахувати",
            Left = 20,
            Top = 75,
            Width = 110
        };
        countButton.Click += (_, _) => _lengthResultLabel.Text = $"Символів: {_textInput.Text.Length}";

        _lengthResultLabel.Text = "Символів: 0";
        _lengthResultLabel.Left = 150;
        _lengthResultLabel.Top = 82;
        _lengthResultLabel.AutoSize = true;

        var lbl2 = new Label
        {
            Text = "Гривні в долари:",
            Left = 20,
            Top = 130,
            AutoSize = true
        };

        _uahInput.Left = 20;
        _uahInput.Top = 155;
        _uahInput.Width = 120;

        var convertButton = new Button
        {
            Text = "Перевести",
            Left = 155,
            Top = 153,
            Width = 100
        };
        convertButton.Click += (_, _) =>
        {
            if (decimal.TryParse(_uahInput.Text, out var uah) && uah >= 0)
            {
                var usd = uah / UahToUsdRate;
                _usdResultLabel.Text = $"Результат: {usd:F2} $";
            }
            else
            {
                _usdResultLabel.Text = "Некоректне число";
            }
        };

        _usdResultLabel.Text = "Результат: 0.00 $";
        _usdResultLabel.Left = 275;
        _usdResultLabel.Top = 160;
        _usdResultLabel.AutoSize = true;

        var lbl3 = new Label
        {
            Text = "Зміна напису:",
            Left = 20,
            Top = 220,
            AutoSize = true
        };
        _changeableLabel.Text = "Натисни кнопку";
        _changeableLabel.Left = 20;
        _changeableLabel.Top = 250;
        _changeableLabel.AutoSize = true;

        var changeButton = new Button
        {
            Text = "Змінити напис",
            Left = 160,
            Top = 245,
            Width = 120
        };
        changeButton.Click += (_, _) => _changeableLabel.Text = "Ти молодець!";

        Controls.Add(lbl1);
        Controls.Add(_textInput);
        Controls.Add(countButton);
        Controls.Add(_lengthResultLabel);
        Controls.Add(lbl2);
        Controls.Add(_uahInput);
        Controls.Add(convertButton);
        Controls.Add(_usdResultLabel);
        Controls.Add(lbl3);
        Controls.Add(_changeableLabel);
        Controls.Add(changeButton);
    }
}
