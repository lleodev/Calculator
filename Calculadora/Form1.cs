using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form1 : Form
    {
        public int[] numbers = new int[1024];
        public List<int> operations = new List<int>();
        public int index = 0;
        public int result = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            numbers[index] = numbers[index] * 10 + 1;
            lbresult.Text += "1";
        }
        private void btn2_Click(object sender, EventArgs e)
        {
            numbers[index] = numbers[index] * 10 + 2;
            lbresult.Text += "2";
        }
        private void btn3_Click(object sender, EventArgs e)
        {
            numbers[index] = numbers[index] * 10 + 3;
            lbresult.Text += "3";
        }
        private void btn4_Click(object sender, EventArgs e)
        {
            numbers[index] = numbers[index] * 10 + 4;
            lbresult.Text += "4";
        }
        private void btn5_Click(object sender, EventArgs e)
        {
            numbers[index] = numbers[index] * 10 + 5;
            lbresult.Text += "5";
        }
        private void btn6_Click(object sender, EventArgs e)
        {
            numbers[index] = numbers[index] * 10 + 6;
            lbresult.Text += "6";
        }
        private void btn7_Click(object sender, EventArgs e)
        {
            numbers[index] = numbers[index] * 10 + 7;
            lbresult.Text += "7";
        }
        private void btn8_Click(object sender, EventArgs e)
        {
            numbers[index] = numbers[index] * 10 + 8;
            lbresult.Text += "8";
        }
        private void btn9_Click(object sender, EventArgs e)
        {
            numbers[index] = numbers[index] * 10 + 9;
            lbresult.Text += "9";
        }

        private void lbresult_TextChanged(object sender, EventArgs e)
        {
            if (lbresult.Text.Length > 0 && lbresult.Text.StartsWith("0"))
                lbresult.Text = lbresult.Text.Substring(1);
            int j = 0;
            for (int i = 0; i <= index; i++)
            {
                if (i == 0)
                {
                    result = numbers[i];
                    continue;
                }
                switch (operations[j])
                {
                    case '+':
                        result += numbers[i];
                        break;
                    case '-':
                        result -= numbers[i];
                        break;
                    case '/':
                        result /= numbers[i];
                        break;
                    case '*':
                        result *= numbers[i];
                        break;
                }
                j++;
            }
            lbpreview.Text = result.ToString();
        }

        private void btnigual_Click(object sender, EventArgs e)
        {
            if (lbresult.Text.EndsWith("+") || lbresult.Text.EndsWith("-") || lbresult.Text.EndsWith("/") || lbresult.Text.EndsWith("x"))
                lbresult.Text = lbresult.Text.Substring(0, lbresult.Text.Length - 1);
            
            listBoxHistoric.Items.Add($"{lbresult.Text}={result}");
            lbresult.Text = result.ToString();
            index = 0;
            numbers = new int[1024];
            numbers[index] = result;
            operations.Clear();
            lbpreview.Text = "0";
            result = 0;
        }

        private void btnplus_Click(object sender, EventArgs e)
        {
            if (lbresult.Text.EndsWith("+"))
                return;
            lbresult.Text += "+";
            operations.Add('+');
            index++;
        }

        private void btndel_Click(object sender, EventArgs e)
        {
            if (lbresult.Text.Length > 0)
            {
                lbresult.Text = lbresult.Text.Substring(0, lbresult.Text.Length - 1);
                numbers[index] = numbers[index] / 10;
            }
            if (lbresult.Text == "" || lbresult.Text == " ")
                lbpreview.Text = "0";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            numbers[index] = numbers[index] * 10 + 0;
            lbresult.Text += "0";
        }

        private void btnminus_Click(object sender, EventArgs e)
        {
            if (lbresult.Text.EndsWith("-"))
                return;
            lbresult.Text += "-";
            operations.Add('-');
            index++;
        }

        private void btndiv_Click(object sender, EventArgs e)
        {
            if (lbresult.Text.EndsWith("/"))
                return;
            lbresult.Text += "/";
            operations.Add('/');
            index++;
        }
        
        private void btntimes_Click(object sender, EventArgs e)
        {
            if (lbresult.Text.EndsWith("x"))
                return;
            lbresult.Text += "x";
            operations.Add('*');
            index++;
        }


    }
}
