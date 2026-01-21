namespace Demos
{
    public partial class Form4Web : Form
    {
        private readonly TaskCompletionSource<bool> _ready =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public event EventHandler<string>? WebMessageReceived;

        public Form4Web()
        {
            InitializeComponent();
            Load += Form4Web_Load;
        }

        private async void Form4Web_Load(object? sender, EventArgs e)
        {
            await webView21.EnsureCoreWebView2Async();
            webView21.CoreWebView2.WebMessageReceived += (_, args) =>
            {
                var msg = args.TryGetWebMessageAsString();
                WebMessageReceived?.Invoke(this, msg ?? string.Empty);
            };
            webView21.CoreWebView2.NavigationCompleted += (_, _) =>
            {
                _ready.TrySetResult(true);
            };

            var localPath = @"F:\repos\Demos\webview-form4\index.html";
            webView21.CoreWebView2.Navigate(new Uri(localPath).AbsoluteUri);
        }

        public async Task SendMessageAsync(string message)
        {
            await _ready.Task;
            webView21.CoreWebView2.PostWebMessageAsString(message);
        }
    }
}
