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

        private void BtnNumber_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            numbers[index] = numbers[index] * 10 + int.Parse(button.Text);
            lbresult.Text += button.Text;
        } 

        private void BtnOperation_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (lbresult.Text.EndsWith(button.Text))
                return;
            lbresult.Text += button.Text;
            operations.Add(char.Parse(button.Text));
            index++;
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
    }
}
