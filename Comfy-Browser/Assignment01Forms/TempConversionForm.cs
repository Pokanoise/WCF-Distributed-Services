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

namespace MyBrowser
{
    public partial class TempConversionForm : Form
    {
        public TempConversionForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        // F2C TextBox
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(fInput.Text))
            {
                F2CResult.Text = "Output --> ";
                return;
            }

            // Try to parse user input
            if (int.TryParse(fInput.Text, out int fahrenheit))
            {
                try
                {
                    MyServices.Service1Client client = new MyServices.Service1Client();
                    int celsius = client.f2c(fahrenheit);

                    F2CResult.Text = "Output --> " + celsius + "°C";
                }
                catch (Exception ex)
                {
                    F2CResult.Text = "Error calling service";
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                // In case a different data type is input throw an error
                F2CResult.Text = "Invalid number";
            }
        }

        // C2F TextBox
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cInput.Text))
            {
                C2FResult.Text = "Output --> ";
                return;
            }

            if (int.TryParse(cInput.Text, out int celsius))
            {
                try
                {
                    MyServices.Service1Client client = new MyServices.Service1Client();
                    int f = client.c2f(celsius);

                    C2FResult.Text = "Output --> " + f + "°F";
                }
                catch (Exception ex)
                {
                    C2FResult.Text = "Error calling service";
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                C2FResult.Text = "Invalid number";
            }
        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void F2CResult_Click(object sender, EventArgs e)
        {

        }

        private void C2FResult_Click(object sender, EventArgs e)
        {

        }
    }
}
