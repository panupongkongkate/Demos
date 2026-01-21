namespace Demos
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            textBoxMessage = new TextBox();
            buttonSend = new Button();
            labelInfo = new Label();
            SuspendLayout();
            // 
            // textBoxMessage
            // 
            textBoxMessage.Location = new Point(28, 52);
            textBoxMessage.Name = "textBoxMessage";
            textBoxMessage.Size = new Size(360, 27);
            textBoxMessage.TabIndex = 0;
            // 
            // buttonSend
            // 
            buttonSend.Location = new Point(28, 92);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(120, 30);
            buttonSend.TabIndex = 1;
            buttonSend.Text = "Send to HTML";
            buttonSend.UseVisualStyleBackColor = true;
            buttonSend.Click += buttonSend_Click;
            // 
            // labelInfo
            // 
            labelInfo.AutoSize = true;
            labelInfo.Location = new Point(28, 20);
            labelInfo.Name = "labelInfo";
            labelInfo.Size = new Size(220, 20);
            labelInfo.TabIndex = 2;
            labelInfo.Text = "Type a message to send to HTML";
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 150);
            Controls.Add(labelInfo);
            Controls.Add(buttonSend);
            Controls.Add(textBoxMessage);
            Name = "Form3";
            Text = "Form3 - C# Sender";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxMessage;
        private Button buttonSend;
        private Label labelInfo;
    }
}
