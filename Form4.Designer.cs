namespace Demos
{
    partial class Form4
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
            labelToHtml = new Label();
            textBoxToHtml = new TextBox();
            buttonSend = new Button();
            labelFromHtml = new Label();
            textBoxFromHtml = new TextBox();
            SuspendLayout();
            // 
            // labelToHtml
            // 
            labelToHtml.AutoSize = true;
            labelToHtml.Location = new Point(24, 20);
            labelToHtml.Name = "labelToHtml";
            labelToHtml.Size = new Size(213, 20);
            labelToHtml.TabIndex = 0;
            labelToHtml.Text = "Type message to send to HTML";
            // 
            // textBoxToHtml
            // 
            textBoxToHtml.Location = new Point(24, 46);
            textBoxToHtml.Name = "textBoxToHtml";
            textBoxToHtml.Size = new Size(420, 27);
            textBoxToHtml.TabIndex = 1;
            // 
            // buttonSend
            // 
            buttonSend.Location = new Point(24, 84);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(140, 30);
            buttonSend.TabIndex = 2;
            buttonSend.Text = "Send to HTML";
            buttonSend.UseVisualStyleBackColor = true;
            buttonSend.Click += buttonSend_Click;
            // 
            // labelFromHtml
            // 
            labelFromHtml.AutoSize = true;
            labelFromHtml.Location = new Point(24, 130);
            labelFromHtml.Name = "labelFromHtml";
            labelFromHtml.Size = new Size(191, 20);
            labelFromHtml.TabIndex = 3;
            labelFromHtml.Text = "Message received from HTML";
            // 
            // textBoxFromHtml
            // 
            textBoxFromHtml.Location = new Point(24, 156);
            textBoxFromHtml.Name = "textBoxFromHtml";
            textBoxFromHtml.ReadOnly = true;
            textBoxFromHtml.Size = new Size(420, 27);
            textBoxFromHtml.TabIndex = 4;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 210);
            Controls.Add(textBoxFromHtml);
            Controls.Add(labelFromHtml);
            Controls.Add(buttonSend);
            Controls.Add(textBoxToHtml);
            Controls.Add(labelToHtml);
            Name = "Form4";
            Text = "Form4 - Two-way C#";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelToHtml;
        private TextBox textBoxToHtml;
        private Button buttonSend;
        private Label labelFromHtml;
        private TextBox textBoxFromHtml;
    }
}
