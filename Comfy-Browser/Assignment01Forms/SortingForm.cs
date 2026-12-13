using System;
using System.Windows.Forms;

namespace MyBrowser
{
    public partial class SortingForm : Form
    {
        private SortingService.Service1Client sortingClient;
        public SortingForm()
        {
            InitializeComponent();
            sortingClient = new SortingService.Service1Client("BasicHttpBinding_IService11");
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            sortingClient?.Close();
        }
        private void SortingForm_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void SortingDescription_Click(object sender, EventArgs e) { }
         
        private void textboxInput_TextChanged(object sender, EventArgs e) { }

        private void SortConfirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textboxInput.Text))
            {
                SortedNumbersLabel.Text = "Sorted Numbers --> ";
                return;
            }

            try
            {
                string sorted = sortingClient.sort(textboxInput.Text);
                SortedNumbersLabel.Text = "Sorted Numbers --> " + sorted;
            }
            catch (Exception ex)
            {
                SortedNumbersLabel.Text = "Error calling service: " + ex.Message;
            }
        }
    }
}
