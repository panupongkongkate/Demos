namespace Demos
{
    public partial class Form3 : Form
    {
        private readonly Form3Web _webForm;

        public Form3()
        {
            InitializeComponent();
            _webForm = new Form3Web();
            Load += Form3_Load;
            FormClosed += Form3_FormClosed;
        }

        private void Form3_Load(object? sender, EventArgs e)
        {
            _webForm.Show();
        }

        private void Form3_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _webForm.Close();
        }

        private async void buttonSend_Click(object sender, EventArgs e)
        {
            var text = textBoxMessage.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("Please type a message.", "Form3");
                return;
            }

            await _webForm.SendMessageAsync(text);
        }
    }
}
