using System.Globalization;

namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        private double value = 0;
        private string operation = "";
        private double lvalue = 0;
        private bool newentry = true;
        private bool ravno = false;

        // Переменные для геодезических вычислений
        private double geoX1 = 0;
        private double geoY1 = 0;
        private double geoAngle = 0;
        private int geoStep = 0; // 0 - ожидание X1, 1 - ожидание Y1, 2 - ожидание угла, 3 - ожидание расстояния

        public Form1()
        {
            InitializeComponent();
            textDisplay.Text = "0";
        }

        private double GetDisplayValue()
        {
            if (string.IsNullOrEmpty(textDisplay.Text) || textDisplay.Text == "" || textDisplay.Text == "-")
            {
                return 0;
            }

            string text = textDisplay.Text.Replace('.', ',');

            return Convert.ToDouble(text);
        }

        private void numberClick(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string text = btn.Text;

            if (text == "-") return;

            // Если мы в режиме геодезических вычислений, не сбрасываем
            if (operation != null && operation.StartsWith("Geo"))
            {
                if (newentry)
                {
                    textDisplay.Text = text;
                    newentry = false;
                }
                else
                {
                    if (textDisplay.Text == "-" || textDisplay.Text == "0")
                    {
                        textDisplay.Text = text;
                    }
                    else
                        textDisplay.Text += text;
                }
                return;
            }

            if (newentry)
            {
                textDisplay.Text = text;
                newentry = false;
            }
            else
            {
                if (textDisplay.Text == "-" || textDisplay.Text == "0")
                {
                    textDisplay.Text = text;
                }
                else
                    textDisplay.Text += text;
            }
            ravno = false;
        }

        private void Calculate()
        {
            if (string.IsNullOrEmpty(operation)) return;

            double svalue = double.Parse(textDisplay.Text);
            double result = 0;

            switch (operation)
            {
                case "+":
                    result = value + svalue;
                    break;
                case "-":
                    result = value - svalue;
                    break;
                case "*":
                    result = value * svalue;
                    break;
                case "/":
                    if (svalue != 0)
                        result = value / svalue;
                    else
                    {
                        textDisplay.Text = "Деление на 0";
                        operation = "";
                        newentry = true;
                        return;
                    }
                    break;
            }

            textDisplay.Text = result.ToString();
            value = result;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void textDisplay_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (newentry || textDisplay.Text == "0" || textDisplay.Text == "")
            {
                textDisplay.Text = "-";
                newentry = false;
                ravno = false;
            }
            else
            {
                // Пробуем преобразовать текущий текст в число
                if (double.TryParse(textDisplay.Text, out double current))
                {
                    double newValue = -current;
                    textDisplay.Text = newValue.ToString();

                    // Обновляем value если нужно
                    if (ravno)
                    {
                        value = newValue;
                    }
                }
            }
        }

        private void buttonPLUS_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(operation) && !ravno)
            {
                Calculate();
            }

            if (ravno)
            {
                value = double.Parse(textDisplay.Text);
            }
            else if (string.IsNullOrEmpty(operation))
            {
                value = double.Parse(textDisplay.Text);
            }

            operation = "+";
            newentry = true;
            ravno = false;
        }

        private void buttonMINUS_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(operation) && !ravno)
            {
                Calculate();
            }

            if (ravno)
            {
                value = double.Parse(textDisplay.Text);
            }
            else if (string.IsNullOrEmpty(operation))
            {
                value = double.Parse(textDisplay.Text);
            }

            operation = "-";
            newentry = true;
            ravno = false;
        }

        private void buttonDEL_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(operation))
                {
                    Calculate();
                }

                value = GetDisplayValue();
                operation = "/";
                newentry = true;
                ravno = false;
            }
            catch (Exception)
            {
                textDisplay.Text = "Ошибка";
                value = 0;
                operation = "";
                newentry = true;
                ravno = false;
            }
        }

        private void buttonUMN_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(operation) && !ravno)
            {
                Calculate();
            }

            if (ravno)
            {
                value = double.Parse(textDisplay.Text);
            }
            else if (string.IsNullOrEmpty(operation))
            {
                value = double.Parse(textDisplay.Text);
            }

            operation = "*";
            newentry = true;
            ravno = false;
        }

        private void buttonRavno_Click(object sender, EventArgs e)
        {
            if (ravno)
            {
                double value = double.Parse(textDisplay.Text);
                double result = 0;

                switch (operation)
                {
                    case "+":
                        result = value + lvalue;
                        break;
                    case "-":
                        result = value - lvalue;
                        break;
                    case "*":
                        result = value * lvalue;
                        break;
                    case "/":
                        if (lvalue != 0)
                            result = value / lvalue;
                        else
                        {
                            textDisplay.Text = "Деление на 0";
                            operation = "";
                            ravno = false;
                            return;
                        }
                        break;
                    default:
                        return;
                }

                textDisplay.Text = result.ToString();
                newentry = true;
            }
            else
            {
                if (!string.IsNullOrEmpty(operation))
                {
                    lvalue = double.Parse(textDisplay.Text);
                    Calculate();
                    ravno = true;
                    newentry = true;
                }
            }
        }

        private void buttonCLEAR_Click(object sender, EventArgs e)
        {
            textDisplay.Text = "0";
            value = 0;
            lvalue = 0;
            operation = "";
            newentry = true;
            ravno = false;

            geoX1 = 0;
            geoY1 = 0;
            geoAngle = 0;
            geoStep = 0;
        }

        private void buttonZNAK_Click(object sender, EventArgs e)
        {

        }

        private void buttonTOCHKA_Click(object sender, EventArgs e)
        {
            try
            {
                if (newentry || textDisplay.Text == "0" || textDisplay.Text == "-0")
                {
                    if (textDisplay.Text == "-0")
                        textDisplay.Text = "-0,";  
                    else
                        textDisplay.Text = "0,";   
                    newentry = false;
                    ravno = false;
                    return;
                }

                if (textDisplay.Text == "-")
                {
                    textDisplay.Text = "-0,";      
                    newentry = false;
                    ravno = false;
                    return;
                }


                if (textDisplay.Text.Contains(','))
                {
                    return;
                }

                textDisplay.Text += ",";  
            }
            catch (Exception)
            {
                textDisplay.Text = "0";
                newentry = true;
            }
        }

        // Метод для решения прямой геодезической задачи
        private void buttonGeoDirect_Click(object sender, EventArgs e)
        {
            try
            {
                double currentValue = GetDisplayValue();

                switch (geoStep)
                {
                    case 0: 
                        geoX1 = currentValue;
                        geoStep = 1;
                        textDisplay.Text = "Введите Y1";
                        newentry = true;
                        operation = "Geo"; 
                        break;

                    case 1: 
                        geoY1 = currentValue;
                        geoStep = 2;
                        textDisplay.Text = "Введите угол (град)";
                        newentry = true;
                        break;

                    case 2: 
                        geoAngle = currentValue;
                        geoStep = 3;
                        textDisplay.Text = "Введите расстояние";
                        newentry = true;
                        break;

                    case 3: 
                        double distance = currentValue;

                        double angleRad = geoAngle * Math.PI / 180.0;

                        double dx = distance * Math.Cos(angleRad);
                        double dy = distance * Math.Sin(angleRad);

                        double x2 = geoX1 + dx;
                        double y2 = geoY1 + dy;

                        textDisplay.Text = $"X={x2:F3} Y={y2:F3}";

                        string resultMessage = "ПРЯМАЯ ГЕОДЕЗИЧЕСКАЯ ЗАДАЧА\n\n" +
                                              "Исходные данные:\n" +
                                              $"X1 = {geoX1:F3}\n" +
                                              $"Y1 = {geoY1:F3}\n" +
                                              $"Дирекционный угол = {geoAngle:F4}°\n" +
                                              $"Расстояние = {distance:F3} м\n\n" +
                                              "Результат вычислений:\n" +
                                              $"X2 = {x2:F3}\n" +
                                              $"Y2 = {y2:F3}\n\n" +
                                              "Приращения координат:\n" +
                                              $"ΔX = {dx:F3}\n" +
                                              $"ΔY = {dy:F3}";

                        MessageBox.Show(resultMessage, "Прямая геодезическая задача",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        value = x2;
                        lvalue = y2;
                        geoX1 = 0;
                        geoY1 = 0;
                        geoAngle = 0;
                        geoStep = 0;
                        operation = "";
                        newentry = true;
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при вычислениях: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);

                geoX1 = 0;
                geoY1 = 0;
                geoAngle = 0;
                geoStep = 0;
                operation = "";
                newentry = true;
                textDisplay.Text = "Ошибка";
            }
        }

        private void buttonGeoClear_Click(object sender, EventArgs e)
        {
            geoX1 = 0;
            geoY1 = 0;
            geoAngle = 0;
            geoStep = 0;
            operation = "";
            textDisplay.Text = "0";
            newentry = true;

            MessageBox.Show("Геодезические вычисления сброшены", "Сброс",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}