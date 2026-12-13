using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication_Excersize03
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void F2CInputTextBox_TextChanged(object sender, EventArgs e)
        {
           
        }

        protected void C2FInputTextBox_TextChanged(object sender, EventArgs e)
        {
            
        }

        // F2C Button
        protected void Button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(F2CInputTextBox.Text))
            {
                F2COutputLabel.Text = "Result → ";
                return;
            }

            // Try to parse user input
            if (int.TryParse(F2CInputTextBox.Text, out int fahrenheit))
            {
                try
                {
                    TempConversionService.Service1Client client = new TempConversionService.Service1Client();
                    int celsius = client.f2c(fahrenheit);

                    F2COutputLabel.Text = "Result → " + celsius + "°C";
                }
                catch (Exception ex)
                {
                    F2COutputLabel.Text = "Error calling service";
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                // In case a different data type is input throw an error
                F2COutputLabel.Text = "Invalid number";
            }
        }

        // C2F Button
        protected void Button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(C2FInputTextBox.Text))
            {
                C2FOutputLabel.Text = "Result → ";
                return;
            }

            if (int.TryParse(C2FInputTextBox.Text, out int celcius))
            {
                try
                {
                    TempConversionService.Service1Client client = new TempConversionService.Service1Client();
                    int f = client.c2f(celcius);

                    C2FOutputLabel.Text = "Result → " + f + "°F";
                }
                catch (Exception ex)
                {
                    C2FOutputLabel.Text = "Error calling service";
                    Console.WriteLine(ex.Message);
                }
            }
        }

        protected void NumbersInputTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        protected void SortConfirmButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NumbersInputTextBox.Text))
            {
                SortingOutputLabel.Text = "Result → ";
                return;
            }

            try
            {
                SortingService.Service1Client sortingClient = new SortingService.Service1Client();
                string sorted = sortingClient.sort(NumbersInputTextBox.Text);
                SortingOutputLabel.Text = "Result → " + sorted;
            }
            catch (Exception ex)
            {
                SortingOutputLabel.Text = "Error calling service: " + ex.Message;
            }
        }
    }
}