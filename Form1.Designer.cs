namespace Demos
{
    partial class Form1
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
            buttonForm2 = new Button();
            buttonForm3 = new Button();
            buttonForm4 = new Button();
            SuspendLayout();
            // 
            // buttonForm2
            // 
            buttonForm2.Location = new Point(60, 40);
            buttonForm2.Name = "buttonForm2";
            buttonForm2.Size = new Size(240, 32);
            buttonForm2.TabIndex = 0;
            buttonForm2.Text = "Open Form2 (HTML -> C#)";
            buttonForm2.UseVisualStyleBackColor = true;
            buttonForm2.Click += buttonForm2_Click;
            // 
            // buttonForm3
            // 
            buttonForm3.Location = new Point(60, 85);
            buttonForm3.Name = "buttonForm3";
            buttonForm3.Size = new Size(240, 32);
            buttonForm3.TabIndex = 1;
            buttonForm3.Text = "Open Form3 (C# -> HTML)";
            buttonForm3.UseVisualStyleBackColor = true;
            buttonForm3.Click += buttonForm3_Click;
            // 
            // buttonForm4
            // 
            buttonForm4.Location = new Point(60, 130);
            buttonForm4.Name = "buttonForm4";
            buttonForm4.Size = new Size(240, 32);
            buttonForm4.TabIndex = 2;
            buttonForm4.Text = "Open Form4 (Two-way)";
            buttonForm4.UseVisualStyleBackColor = true;
            buttonForm4.Click += buttonForm4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(360, 200);
            Controls.Add(buttonForm4);
            Controls.Add(buttonForm3);
            Controls.Add(buttonForm2);
            Name = "Form1";
            Text = "Launcher";
            ResumeLayout(false);
        }

        #endregion

        private Button buttonForm2;
        private Button buttonForm3;
        private Button buttonForm4;
    }
}
