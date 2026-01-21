namespace Demos
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            Load += Form2_Load;
        }

        private async void Form2_Load(object? sender, EventArgs e)
        {
            await webView21.EnsureCoreWebView2Async();
            webView21.CoreWebView2.WebMessageReceived += (_, args) =>
            {
                var msg = args.TryGetWebMessageAsString();
                MessageBox.Show($"From HTML: {msg}", "Form2");
            };

            var localPath = @"F:\repos\Demos\webview-form2\index.html";
            webView21.CoreWebView2.Navigate(new Uri(localPath).AbsoluteUri);
        }
    }
}
