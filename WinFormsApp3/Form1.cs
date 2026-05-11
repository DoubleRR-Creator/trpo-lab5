using System.Buffers;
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
                textDisplay.Text = "0";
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
                        textDisplay.Text = "-0,";  // СТАВИМ ЗАПЯТУЮ, а не точку
                    else
                        textDisplay.Text = "0,";   // СТАВИМ ЗАПЯТУЮ
                    newentry = false;
                    ravno = false;
                    return;
                }

                if (textDisplay.Text == "-")
                {
                    textDisplay.Text = "-0,";      // СТАВИМ ЗАПЯТУЮ
                    newentry = false;
                    ravno = false;
                    return;
                }

                // Проверяем наличие запятой
                if (textDisplay.Text.Contains(','))
                {
                    return;
                }

                textDisplay.Text += ",";  // СТАВИМ ЗАПЯТУЮ
            }
            catch (Exception)
            {
                textDisplay.Text = "0";
                newentry = true;
            }
        }
    }
}
