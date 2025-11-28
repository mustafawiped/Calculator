namespace Calculator
{
    public partial class calculatorForm : Form
    {
        public calculatorForm()
        {
            InitializeComponent();
        }

        private void calculateBtn_Click(object sender, EventArgs e)
        {
            string value = calculationInputTxt.Text.Trim();

            if (string.IsNullOrWhiteSpace(value)) return;

            var result = new CalculatorClass().Calculate(value);

            MessageBox.Show("Result: " + result, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    public class CalculatorClass
    {
        private string value;
        private int position;

        public double Calculate(string input)
        {
            value = input;
            position = 0;
            return ParseValue();
        }

        private double ParseValue()
        {
            double result = ParseTerm();

            while (position < value.Length)
            {
                char op = value[position];

                if (op == '+')
                {
                    position++;
                    result += ParseTerm();
                }
                else if (op == '-')
                {
                    position++;
                    result -= ParseTerm();
                }
                else 
                    break;
            }

            return result;
        }

        private double ParseTerm()
        {
            double result = ParseFactor();

            while (position < value.Length)
            {
                char op = value[position];

                if (op == '*')
                {
                    position++;
                    result *= ParseFactor();
                }
                else if (op == '/')
                {
                    position++;
                    double divisor = ParseFactor();
                    if (divisor == 0)
                        throw new DivideByZeroException("err 2");
                    result /= divisor;
                }
                else
                    break;
            }

            return result;
        }

        private double ParseFactor()
        {
            if (position < value.Length && value[position] == '(')
            {
                position++; 
                double result = ParseValue();

                if (position < value.Length && value[position] == ')')
                    position++;
                else
                    throw new Exception("err 1");

                return result;
            }

            if (position < value.Length && value[position] == '-')
            {
                position++;
                return -ParseFactor();
            }

            return ParseNumber();
        }

        private double ParseNumber()
        {
            int start = position;

            while (position < value.Length &&
                   (char.IsDigit(value[position]) || value[position] == '.'))
            {
                position++;
            }

            if (start == position)
                throw new Exception("err 3");

            string numberStr = value.Substring(start, position - start);
            return double.Parse(numberStr, System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
