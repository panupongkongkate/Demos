namespace Demos
{
    public partial class Form3Web : Form
    {
        private readonly TaskCompletionSource<bool> _ready =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Form3Web()
        {
            InitializeComponent();
            Load += Form3Web_Load;
        }

        private async void Form3Web_Load(object? sender, EventArgs e)
        {
            await webView21.EnsureCoreWebView2Async();
            webView21.CoreWebView2.NavigationCompleted += (_, _) =>
            {
                _ready.TrySetResult(true);
            };

            var localPath = @"F:\repos\Demos\webview-form3\index.html";
            webView21.CoreWebView2.Navigate(new Uri(localPath).AbsoluteUri);
        }

        public async Task SendMessageAsync(string message)
        {
            await _ready.Task;
            webView21.CoreWebView2.PostWebMessageAsString(message);
        }
    }
}
