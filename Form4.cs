namespace Demos
{
    public partial class Form4 : Form
    {
        private readonly Form4Web _webForm;

        public Form4()
        {
            InitializeComponent();
            _webForm = new Form4Web();
            Load += Form4_Load;
            FormClosed += Form4_FormClosed;
        }

        private void Form4_Load(object? sender, EventArgs e)
        {
            _webForm.Show();
            _webForm.WebMessageReceived += OnWebMessage;
        }

        private void Form4_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _webForm.Close();
        }

        private void OnWebMessage(object? sender, string message)
        {
            textBoxFromHtml.Text = message;
        }

        private async void buttonSend_Click(object sender, EventArgs e)
        {
            var text = textBoxToHtml.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("Please type a message.", "Form4");
                return;
            }

            await _webForm.SendMessageAsync(text);
            textBoxToHtml.Clear();
        }
    }
}
