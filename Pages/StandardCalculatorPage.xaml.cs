using System.Data;
using System.Globalization;
using System.Runtime.Versioning;

namespace PelinHesapMakinesi.Pages
{
    [SupportedOSPlatform("android21.0")]
    public partial class StandardCalculatorPage : ContentPage
    {
        private string currentEntry = "0";
        private string equationHistory = "";
        private string currentOperator = "";
        private double firstOperand = 0;
        private bool isNewEntry = true;

        public StandardCalculatorPage()
        {
            InitializeComponent();
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            resultLabel.Text = currentEntry;
            equationLabel.Text = equationHistory;
        }

        private void OnNumberClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            string number = button.Text;

            if (isNewEntry)
            {
                currentEntry = string.Empty;
                isNewEntry = false;
            }

            if (currentEntry == "0" && number != ".") currentEntry = string.Empty;
            if (number == "." && currentEntry.Contains(".")) return;

            currentEntry += number;
            UpdateDisplay();
        }

        private void OnOperatorClicked(object sender, EventArgs e)
        {
            if (!isNewEntry)
            {
                
                if (!string.IsNullOrEmpty(currentOperator))
                {
                    OnEqualsClicked(this, EventArgs.Empty);
                    equationHistory = currentEntry;
                }
                else
                {
                    firstOperand = double.Parse(currentEntry, CultureInfo.InvariantCulture);
                }
            }

            var button = sender as Button;
            currentOperator = button.Text;
            equationHistory = $"{currentEntry} {currentOperator} ";
            isNewEntry = true;
            UpdateDisplay();
        }

        private void OnEqualsClicked(object sender, EventArgs e)
        {
            if (isNewEntry || string.IsNullOrEmpty(currentOperator)) return;

            double secondOperand = double.Parse(currentEntry, CultureInfo.InvariantCulture);
            equationHistory += $"{currentEntry} =";

            double result = Calculate(firstOperand, secondOperand, currentOperator);
            currentEntry = result.ToString(CultureInfo.InvariantCulture);

            
            firstOperand = result;
            isNewEntry = true;
            currentOperator = ""; 

            UpdateDisplay();
        }

        private double Calculate(double operand1, double operand2, string op)
        {
            switch (op)
            {
                case "+": return operand1 + operand2;
                case "−":
                case "-": return operand1 - operand2;
                case "×":
                case "*": return operand1 * operand2;
                case "÷":
                case "/":
                    if (operand2 == 0)
                    {
                        Dispatcher.Dispatch(() => DisplayAlert("Hata", "Sıfıra bölme hatası!", "Tamam"));
                        return 0;
                    }
                    return operand1 / operand2;
                default: return operand2;
            }
        }

        #region Unary Operations & Clear Functions

        private void OnClearClicked(object sender, EventArgs e)
        {
            currentEntry = "0";
            equationHistory = "";
            firstOperand = 0;
            currentOperator = "";
            isNewEntry = true;
            UpdateDisplay();
        }

        private void OnClearEntryClicked(object sender, EventArgs e)
        {
            currentEntry = "0";
            isNewEntry = true;
            UpdateDisplay();
        }

        private void OnBackspaceClicked(object sender, EventArgs e)
        {
            if (currentEntry.Length > 1)
                currentEntry = currentEntry.Substring(0, currentEntry.Length - 1);
            else
                currentEntry = "0";
            UpdateDisplay();
        }

        private void OnPlusMinusClicked(object sender, EventArgs e)
        {
            if (currentEntry.StartsWith("-"))
                currentEntry = currentEntry.Substring(1);
            else if (currentEntry != "0")
                currentEntry = "-" + currentEntry;
            UpdateDisplay();
        }

        private void OnSquareClicked(object sender, EventArgs e)
        {
            double number = Convert.ToDouble(currentEntry, CultureInfo.InvariantCulture);
            currentEntry = (number * number).ToString(CultureInfo.InvariantCulture);
            UpdateDisplay();
        }

        private void OnRootClicked(object sender, EventArgs e)
        {
            double number = Convert.ToDouble(currentEntry, CultureInfo.InvariantCulture);
            currentEntry = Math.Sqrt(number).ToString(CultureInfo.InvariantCulture);
            UpdateDisplay();
        }

        private void OnInverseClicked(object sender, EventArgs e)
        {
            double number = Convert.ToDouble(currentEntry, CultureInfo.InvariantCulture);
            if (number != 0)
                currentEntry = (1 / number).ToString(CultureInfo.InvariantCulture);
            else
                currentEntry = "Hata";
            UpdateDisplay();
        }

        private void OnPercentageClicked(object sender, EventArgs e)
        {
            
            if (!string.IsNullOrEmpty(currentOperator))
            {
                double percentValue = firstOperand * (double.Parse(currentEntry, CultureInfo.InvariantCulture) / 100.0);
                currentEntry = percentValue.ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                currentEntry = "0";
            }
            UpdateDisplay();
        }

        #endregion
    }
}