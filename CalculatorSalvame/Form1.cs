using System;
namespace CalculatorSalvame
{
    public partial class Form1 : Form
    {
        double num1;
        double num2;
        string operation;

        public Form1()
        {
            InitializeComponent();
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.ReadOnly = true;
            textBox1.Enabled = false;
        }
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void clearOp()
        {
            if (textBox1.Text == "+" || textBox1.Text == "-" || textBox1.Text == "x" || textBox1.Text == "/")
            {
                textBox1.Clear();
            }
        }
        private void button0_Click(object sender, EventArgs e)
        {
            clearOp();
            textBox1.Text = textBox1.Text + "0";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            clearOp();
            textBox1.Text = textBox1.Text + "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            clearOp();
            textBox1.Text = textBox1.Text + "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            clearOp();
            textBox1.Text = textBox1.Text + "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            clearOp();
            textBox1.Text = textBox1.Text + "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            clearOp();
            textBox1.Text = textBox1.Text + "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            clearOp();
            textBox1.Text = textBox1.Text + "6";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            clearOp();
            textBox1.Text = textBox1.Text + "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            clearOp();
            textBox1.Text = textBox1.Text + "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            clearOp();
            textBox1.Text = textBox1.Text + "9";
        }

        private void buttonPlus_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(textBox1.Text);
            textBox1.Clear();
            operation = "+";
            textBox1.Text = textBox1.Text + "+";
        }

        private void buttonMinus_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(textBox1.Text);
            textBox1.Clear();
            operation = "-";
            textBox1.Text = textBox1.Text + "-";
        }


        private void buttonMult_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(textBox1.Text);
            textBox1.Clear();
            operation = "x";
            textBox1.Text = textBox1.Text + "x";
        }

        private void buttonDivide_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(textBox1.Text);
            textBox1.Clear();
            operation = "/";
            textBox1.Text = textBox1.Text + "/";
        }
        private void buttonEquals_Click(object sender, EventArgs e)
        {
            double result = 0;
            double num2 = double.Parse(textBox1.Text);

            if (operation == "+")
            {
                result = num1 + num2;
            }
            else if (operation == "-")
            {
                result = num1 - num2;
            }
            else if (operation == "x")
            {
                result = num1 * num2;
            }
            else
            {
                result = num2 != 0 ? num1 / num2 : 0;
            }
            textBox1.Text = result.ToString();
        }
        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }
    }
}
