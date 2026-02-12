using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FARISCAL_IT_201WM_LABACT2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double value1, value2, value3, value4, value5;

            double.TryParse(textBox1.Text, out value1);
            double.TryParse(textBox2.Text, out value2);
            double.TryParse(textBox3.Text, out value3);
            double.TryParse(textBox4.Text, out value4);
            double.TryParse(textBox5.Text, out value5);

            double[] numbers = { value1, value2, value3, value4, value5 };

            // Absolute values
            string absoluteValues = string.Join(", ", numbers.Select(n => Math.Abs(n)));

            // Square roots
            string squareRoots = string.Join(", ",
                numbers.Select(n => Math.Sqrt(n).ToString("F2")));

            // Floor values
            string floorValues = string.Join(", ", numbers.Select(n => Math.Floor(n)));

            // Max and Min
            double maxValue = numbers.Max();
            double minValue = numbers.Min();

            string result = $@"
            Absolute Values: {absoluteValues}
            Square Roots: {squareRoots}
            Floor Values: {floorValues}
            Maximum Value: {maxValue}
            Minimum Value: {minValue}";

            label7.Text = result;

        }

        private void labelResult_Click(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
