using Microsoft.Maui.Controls;
using System;
using System.Globalization;
using System.Runtime.Versioning;

namespace PelinHesapMakinesi.Pages
{
    [SupportedOSPlatform("android21.0")]
    public partial class ScientificCalculatorPage : ContentPage
    {
        #region Değişkenler
        private double firstOperand = 0;
        private string operation = string.Empty;
        private bool isNewEntry = true;
        private bool isErrorState = false;
        private double memoryValue = 0;
        private bool isDegreeMode = true;
        private bool isScientificFormat = false;
        private bool isSecondFunctionActive = false;
        private bool isHyperbolicActive = false; 
        private readonly string decSep = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        private readonly Random rng = new();
        private string equationHistory = string.Empty;
        #endregion

        public ScientificCalculatorPage()
        {
            InitializeComponent();
            DecimalBtn.Text = decSep;
            DegRadBtn.Text = isDegreeMode ? "DEG" : "RAD";
            UpdateEquationDisplay();
        }

        #region Arayüz Yönetimi

        private void UpdateEquationDisplay()
        {
            EquationDisplay.Text = equationHistory;
        }

        private void CloseFlyouts()
        {
            if (TrigonometryFlyout.IsVisible || FunctionFlyout.IsVisible)
            {
                TrigonometryFlyout.IsVisible = false;
                FunctionFlyout.IsVisible = false;
            }
        }

       
        private void OnFlyoutBackgroundTapped(object sender, TappedEventArgs e)
        {
            CloseFlyouts();
        }

        private void MenuToggle_Clicked(object sender, EventArgs e)
        {
            var button = sender as Button;

            if (button == TrigMenuButton)
            {
                TrigonometryFlyout.IsVisible = !TrigonometryFlyout.IsVisible;
                FunctionFlyout.IsVisible = false;
            }
            else if (button == FuncMenuButton)
            {
                FunctionFlyout.IsVisible = !FunctionFlyout.IsVisible;
                TrigonometryFlyout.IsVisible = false;
            }
        }

        private void ToggleSecond_Clicked(object sender, EventArgs e)
        {
            isSecondFunctionActive = !isSecondFunctionActive;
            UpdateTrigButtonLabels();

            var activeColor = Colors.DeepSkyBlue;
            var defaultColor = Colors.White;
            SecondBtnFunc.TextColor = isSecondFunctionActive ? activeColor : defaultColor;

            SquareButton.Text = isSecondFunctionActive ? "x³" : "x²";
            SqrtButton.Text = isSecondFunctionActive ? "³√x" : "²√x";
            PowerButton.Text = isSecondFunctionActive ? "ʸ√x" : "xʸ";
            TenPowerButton.Text = isSecondFunctionActive ? "2ˣ" : "10ˣ";
            LogButton.Text = isSecondFunctionActive ? "logᵧx" : "log";
            LnButton.Text = isSecondFunctionActive ? "eˣ" : "ln";
        }

        
        private void ToggleHyperbolic_Clicked(object sender, EventArgs e)
        {
            isHyperbolicActive = !isHyperbolicActive;
            UpdateTrigButtonLabels();
        }

        private void UpdateTrigButtonLabels()
        {
            var activeColor = Colors.DeepSkyBlue;
            var defaultColor = Colors.White;

            
            SecondBtnTrig.TextColor = isSecondFunctionActive ? activeColor : defaultColor;
            HypButton.TextColor = isHyperbolicActive ? activeColor : defaultColor;

            
            if (!isSecondFunctionActive && !isHyperbolicActive)
            {
                SinButton.Text = "sin"; CosButton.Text = "cos"; TanButton.Text = "tan";
                SecButton.Text = "sec"; CscButton.Text = "csc"; CotButton.Text = "cot";
            }
            else if (isSecondFunctionActive && !isHyperbolicActive) 
            {
                SinButton.Text = "sin⁻¹"; CosButton.Text = "cos⁻¹"; TanButton.Text = "tan⁻¹";
                SecButton.Text = "sec⁻¹"; CscButton.Text = "csc⁻¹"; CotButton.Text = "cot⁻¹";
            }
            else if (!isSecondFunctionActive && isHyperbolicActive) 
            {
                SinButton.Text = "sinh"; CosButton.Text = "cosh"; TanButton.Text = "tanh";
                SecButton.Text = "sech"; CscButton.Text = "csch"; CotButton.Text = "coth";
            }
            else 
            {
                SinButton.Text = "sinh⁻¹"; CosButton.Text = "cosh⁻¹"; TanButton.Text = "tanh⁻¹";
                SecButton.Text = "sech⁻¹"; CscButton.Text = "csch⁻¹"; CotButton.Text = "coth⁻¹";
            }
        }
        #endregion

        #region Hesaplama Mantığı
        private void Number_Clicked(object sender, EventArgs e)
        {
            CloseFlyouts();
            if (isErrorState) return;
            string t = ((Button)sender).Text;
            if (t == "." || t == ",") t = decSep;

            if (isNewEntry || ResultDisplay.Text == "0")
            {
                ResultDisplay.Text = (t == decSep) ? ("0" + decSep) : t;
                isNewEntry = false;
            }
            else
            {
                if (t == decSep && ResultDisplay.Text.Contains(decSep)) return;
                ResultDisplay.Text += t;
            }
        }

        private void Operator_Clicked(object sender, EventArgs e)
        {
            CloseFlyouts();
            if (isErrorState) isErrorState = false;
            if (!string.IsNullOrEmpty(operation)) Equals_Clicked(this, EventArgs.Empty);

            if (double.TryParse(ResultDisplay.Text, out firstOperand))
            {
                operation = ((Button)sender).Text;
                equationHistory = $"{firstOperand} {operation}";
                UpdateEquationDisplay();
                isNewEntry = true;
            }
        }

        private void Equals_Clicked(object sender, EventArgs e)
        {
            CloseFlyouts();
            if (isErrorState || string.IsNullOrEmpty(operation)) return;
            if (!double.TryParse(ResultDisplay.Text, out double secondOperand)) return;

            equationHistory += $" {secondOperand} =";
            UpdateEquationDisplay();

            double result = 0;
            switch (operation)
            {
                case "+": result = firstOperand + secondOperand; break;
                case "−": result = firstOperand - secondOperand; break;
                case "×": result = firstOperand * secondOperand; break;
                case "÷":
                    if (secondOperand == 0) { HandleError("Sıfıra Bölme Hatası!"); return; }
                    result = firstOperand / secondOperand; break;
                case "xʸ": result = Math.Pow(firstOperand, secondOperand); break;
                case "ʸ√x":
                    if (firstOperand < 0 && secondOperand % 2 == 0) { HandleError("Geçersiz işlem!"); return; }
                    result = Math.Pow(firstOperand, 1.0 / secondOperand); break;
                case "mod": result = firstOperand % secondOperand; break;
                case "exp": result = firstOperand * Math.Pow(10, secondOperand); break;
                case "logᵧx":
                    if (firstOperand <= 0 || secondOperand <= 0 || secondOperand == 1) { HandleError("Geçersiz log tabanı!"); return; }
                    result = Math.Log(firstOperand, secondOperand); break;
            }

            SetDisplay(result);
            firstOperand = result;
            operation = string.Empty;
            isNewEntry = true;
        }

        private void ScientificFunction_Clicked(object sender, EventArgs e)
        {
            CloseFlyouts();
            if (!double.TryParse(ResultDisplay.Text, out double value)) return;
            double result = 0;
            string function = ((Button)sender).Text;

            equationHistory = $"{function}({value})";
            UpdateEquationDisplay();

            switch (function)
            {
                case "x²": result = Math.Pow(value, 2); break;
                case "1/x":
                    if (value == 0) { HandleError("Sıfıra bölme tanımsız."); return; }
                    result = 1.0 / value; break;
                case "|x|": result = Math.Abs(value); break;
                case "⌊x⌋": result = Math.Floor(value); break;
                case "⌈x⌉": result = Math.Ceiling(value); break;
                case "rand": result = rng.NextDouble(); break;
                case "²√x":
                    if (value < 0) { HandleError("Negatif karekök."); return; }
                    result = Math.Sqrt(value); break;
                case "log":
                    if (value <= 0) { HandleError("Logaritma için pozitif sayı gerekir."); return; }
                    result = Math.Log10(value); break;
                case "ln":
                    if (value <= 0) { HandleError("Logaritma için pozitif sayı gerekir."); return; }
                    result = Math.Log(value); break;
                case "n!":
                    if (value < 0 || value != (int)value) { HandleError("n! sadece pozitif tam sayılar içindir."); return; }
                    if (value > 20) { HandleError("Sonuç çok büyük (maks 20!)."); return; }
                    result = Factorial((int)value); break;
                case "10ˣ": result = Math.Pow(10, value); break;
                case "x³": result = Math.Pow(value, 3); break;
                case "³√x": result = Math.Cbrt(value); break;
                case "2ˣ": result = Math.Pow(2, value); break;
                case "eˣ": result = Math.Exp(value); break;
            }
            SetDisplay(result);
        }

        private void Trig_Clicked(object sender, EventArgs e)
        {
            CloseFlyouts();
            if (!double.TryParse(ResultDisplay.Text, out double val)) return;

            string key = ((Button)sender).Text;
            equationHistory = $"{key}({val})";
            UpdateEquationDisplay();

            double angle = isDegreeMode ? Deg2Rad(val) : val;
            double result = 0;

            if (key.Contains("⁻¹")) angle = val;

            try
            {
                switch (key)
                {
                    
                    case "sin": result = Math.Sin(angle); break;
                    case "cos": result = Math.Cos(angle); break;
                    case "tan": result = Math.Tan(angle); break;
                    case "sec": result = 1 / Math.Cos(angle); break;
                    case "csc": result = 1 / Math.Sin(angle); break;
                    case "cot": result = 1 / Math.Tan(angle); break;
                    
                    case "sin⁻¹": result = Math.Asin(angle); break;
                    case "cos⁻¹": result = Math.Acos(angle); break;
                    case "tan⁻¹": result = Math.Atan(angle); break;
                    case "sec⁻¹": result = Math.Acos(1 / angle); break;
                    case "csc⁻¹": result = Math.Asin(1 / angle); break;
                    case "cot⁻¹": result = Math.Atan(1 / angle); break;
                    
                    case "sinh": result = Math.Sinh(angle); break;
                    case "cosh": result = Math.Cosh(angle); break;
                    case "tanh": result = Math.Tanh(angle); break;
                    case "sech": result = 1 / Math.Cosh(angle); break;
                    case "csch": result = 1 / Math.Sinh(angle); break;
                    case "coth": result = 1 / Math.Tanh(angle); break;
                    
                    case "sinh⁻¹": result = Math.Asinh(angle); break;
                    case "cosh⁻¹": result = Math.Acosh(angle); break;
                    case "tanh⁻¹": result = Math.Atanh(angle); break;
                    case "sech⁻¹": result = Math.Acosh(1 / angle); break;
                    case "csch⁻¹": result = Math.Asinh(1 / angle); break;
                    case "coth⁻¹": result = Math.Atanh(1 / angle); break;
                }
            }
            catch (Exception) { HandleError("Geçersiz trigonometrik işlem."); return; }

            if (key.Contains("⁻¹") && !key.Contains("h") && isDegreeMode) result = Rad2Deg(result);
            SetDisplay(result);
        }
        #endregion

        #region Yardımcı Metotlar
        private void Control_Clicked(object sender, EventArgs e)
        {
            CloseFlyouts();
            if (isErrorState) isErrorState = false;
            string key = ((Button)sender).Text;
            switch (key)
            {
                case "C":
                    firstOperand = 0; operation = string.Empty;
                    ResultDisplay.Text = "0"; isNewEntry = true;
                    equationHistory = "";
                    UpdateEquationDisplay();
                    break;
                case "⌫":
                    if (!isNewEntry && ResultDisplay.Text.Length > 1)
                        ResultDisplay.Text = ResultDisplay.Text[..^1];
                    else { ResultDisplay.Text = "0"; isNewEntry = true; }
                    break;
                case "+/-":
                    if (double.TryParse(ResultDisplay.Text, out double v))
                        ResultDisplay.Text = FormatNumber(-v);
                    break;
            }
        }

        private void SciUnary_Clicked(object sender, EventArgs e)
        {
            CloseFlyouts();
            if (!double.TryParse(ResultDisplay.Text, out double val)) return;
            string key = ((Button)sender).Text;

            if (key == "→deg") SetDisplay(Rad2Deg(val));
            else if (key == "→dms")
            {
                int d = (int)val;
                double m_rem = (val - d) * 60;
                int m = (int)m_rem;
                double s = (m_rem - m) * 60;
                ResultDisplay.Text = $"{d}.{m:00}{Math.Round(s, 2):00}";
                isNewEntry = true;
            }
        }

        private void Memory_Clicked(object sender, EventArgs e)
        {
            CloseFlyouts();
            if (!double.TryParse(ResultDisplay.Text, out double cur)) return;
            switch (((Button)sender).Text)
            {
                case "MC": memoryValue = 0; break;
                case "MR": SetDisplay(memoryValue); break;
                case "M+": memoryValue += cur; break;
                case "M-": memoryValue -= cur; break;
                case "MS": memoryValue = cur; break;
            }
        }

        private void Constant_Clicked(object sender, EventArgs e)
        {
            CloseFlyouts();
            double val = ((Button)sender).Text == "π" ? Math.PI : Math.E;
            SetDisplay(val);
        }

        private void Mode_Clicked(object sender, EventArgs e)
        {
            if (sender == DegRadBtn)
            {
                isDegreeMode = !isDegreeMode;
                DegRadBtn.Text = isDegreeMode ? "DEG" : "RAD";
            }
            else if (sender == FormatBtn)
            {
                isScientificFormat = !isScientificFormat;
                if (double.TryParse(ResultDisplay.Text, out double v))
                    ResultDisplay.Text = FormatNumber(v);
            }
        }

        private async void Parenthesis_Clicked(object sender, EventArgs e)
        {
            CloseFlyouts();
            await DisplayAlert("Bilgi", "Parantezli ifadeler bu sürümde desteklenmiyor.", "Tamam");
        }

        private async void HandleError(string message)
        {
            isErrorState = true;
            ResultDisplay.Text = "Hata";
            equationHistory = "";
            UpdateEquationDisplay();
            await DisplayAlert("Hata", message, "Tamam");
            firstOperand = 0; operation = string.Empty; isNewEntry = true;
        }

        private string FormatNumber(double v) => isScientificFormat ? v.ToString("E") : v.ToString("G15");
        private static double Deg2Rad(double deg) => deg * Math.PI / 180.0;
        private static double Rad2Deg(double rad) => rad * 180.0 / Math.PI;
        private void SetDisplay(double v)
        {
            ResultDisplay.Text = FormatNumber(v);
            isNewEntry = true;
        }
        private long Factorial(int n)
        {
            long r = 1; for (int i = 2; i <= n; i++) r *= i; return r;
        }
        #endregion
    }
}