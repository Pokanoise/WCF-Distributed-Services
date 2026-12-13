using System;
using System.IO;
using System.Windows.Forms;

namespace MyBrowser.Assignment01Forms
{
    public partial class WebBrowserForm : Form
    {
        string homePath = System.IO.Path.Combine(Application.StartupPath, "Resources/Applications/WeatherApp", "WeatherApp.html");
        public WebBrowserForm()
        {
            InitializeComponent();
            SearchBar.KeyDown += SearchBar_KeyDown;
            webBrowser1.ScriptErrorsSuppressed = true;

        }
        private void WebBrowser_Load(object sender, EventArgs e)
        {
            webBrowser1.Navigate(homePath);
        }
        private void BackButton_Click(object sender, EventArgs e)
        {
            webBrowser1.GoBack();
        }
        private void ForwardButton_Click(object sender, EventArgs e)
        {
            webBrowser1.GoForward();
        }
        private void RefreshButton_Click(object sender, EventArgs e)
        {
            webBrowser1.Refresh();
        }

        private void HomeButton_Click(object sender, EventArgs e)
        {
            LoadHomePage();
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            webBrowser1.Navigate(SearchBar.Text);
        }
        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }
     
        private void SearchBar_TextChanged(object sender, EventArgs e) { }
        private void SearchBar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // prevent "ding" sound
                webBrowser1.Navigate(SearchBar.Text);
            }
        }

        private void LoadHomePage()
        {
            SearchBar.Text = "";
            webBrowser1.Navigate(homePath);

        }

        private void CalculatorButton_Click(object sender, EventArgs e)
        {
            ShowBrowserCalculator();
        }

        private void ShowBrowserCalculator()
        {
            SearchBar.Text = "";
            webBrowser1.Navigate("about:blank");

            string path = Path.Combine(Application.StartupPath, "Resources/Applications/Calculator/calculator.html");
            webBrowser1.Navigate(path);
        }
    }
}
