using System;
using System.Windows.Forms;

namespace Lab02_01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            btnCong.Click += BtnCong_Click;
            btnTru.Click += BtnTru_Click;
            btnNhan.Click += BtnNhan_Click;
            btnChia.Click += BtnChia_Click;
        }

        private void BtnCong_Click(object sender, EventArgs e)
        {
            Calculate((a, b) => a + b);
        }

        private void BtnTru_Click(object sender, EventArgs e)
        {
            Calculate((a, b) => a - b);
        }

        private void BtnNhan_Click(object sender, EventArgs e)
        {
            Calculate((a, b) => a * b);
        }

        private void BtnChia_Click(object sender, EventArgs e)
        {
            Calculate((a, b) =>
            {
                if (b == 0)
                    throw new DivideByZeroException("Cannot divide by zero.");
                return a / b;
            });
        }

        private void Calculate(Func<double, double, double> operation)
        {
            double num1 = 0, num2 = 0, result = 0;
            try
            {
                num1 = double.Parse(txt1.Text);
                num2 = double.Parse(txt2.Text);
                result = operation(num1, num2);
                txt3.Text = result.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers in both input boxes.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt3.Text = "";
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message, "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt3.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt3.Text = "";
            }
            finally
            {
                // Optionally, you can add code here to run after every calculation
            }
        }

        private void txt2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
