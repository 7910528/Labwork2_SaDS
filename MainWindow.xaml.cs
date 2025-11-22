using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Calc;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void NumberValidation(object sender, TextCompositionEventArgs e)
    {
        TextBox? textBox = sender as TextBox;
        string fullText = textBox?.Text.Insert(textBox.SelectionStart, e.Text) ?? "";
        
        Regex regex = new Regex("^-?[0-9]*$");
        e.Handled = !regex.IsMatch(fullText);
    }

    private bool TryGetValues(out long m, out long a, out long b, bool needB = true)
    {
        m = 0;
        a = 0;
        b = 0;

        if (string.IsNullOrWhiteSpace(txtModulus.Text) || !long.TryParse(txtModulus.Text, out m) || m <= 0)
        {
            MessageBox.Show("Введіть коректне значення модуля m (m > 0)", "Помилка", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtA.Text) || !long.TryParse(txtA.Text, out a))
        {
            MessageBox.Show("Введіть коректне значення операнда a", "Помилка", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (needB && (string.IsNullOrWhiteSpace(txtB.Text) || !long.TryParse(txtB.Text, out b)))
        {
            MessageBox.Show("Введіть коректне значення операнда b", "Помилка", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    private long Mod(long value, long modulus)
    {
        long result = value % modulus;
        return result < 0 ? result + modulus : result;
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        if (!TryGetValues(out long m, out long a, out long b))
            return;

        long result = Mod(a + b, m);
        txtResult.Text = result.ToString();
    }

    private void BtnSubtract_Click(object sender, RoutedEventArgs e)
    {
        if (!TryGetValues(out long m, out long a, out long b))
            return;

        long result = Mod(a - b, m);
        txtResult.Text = result.ToString();
    }

    private void BtnNegate_Click(object sender, RoutedEventArgs e)
    {
        if (!TryGetValues(out long m, out long a, out _, needB: false))
            return;

        long result = Mod(-a, m);
        txtResult.Text = result.ToString();
    }

    private void BtnMultiply_Click(object sender, RoutedEventArgs e)
    {
        if (!TryGetValues(out long m, out long a, out long b))
            return;

        long result = Mod(a * b, m);
        txtResult.Text = result.ToString();
    }

    private void BtnPower_Click(object sender, RoutedEventArgs e)
    {
        if (!TryGetValues(out long m, out long a, out long b))
            return;

        if (b < 0)
        {
            MessageBox.Show("Ступінь b повинен бути невід'ємним числом", "Помилка", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        long result = ModularPower(a, b, m);
        txtResult.Text = result.ToString();
    }

    private long ModularPower(long baseValue, long exponent, long modulus)
    {
        long result = 1;
        baseValue = Mod(baseValue, modulus);

        for (long i = 0; i < exponent; i++)
        {
            result = Mod(result * baseValue, modulus);
        }

        return result;
    }

    private void BtnDivide_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Ця операція буде реалізована пізніше", "Інформація", 
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void BtnInverse_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Ця операція буде реалізована пізніше", "Інформація", 
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void BtnClear_Click(object sender, RoutedEventArgs e)
    {
        txtModulus.Clear();
        txtA.Clear();
        txtB.Clear();
        txtResult.Clear();
        txtModulus.Focus();
    }
}
