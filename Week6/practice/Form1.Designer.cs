namespace Week6
{
    partial class Form1
    {
        private System.Windows.Forms.Label promptLabel;
        private System.Windows.Forms.TextBox priceTextBox;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.Button helloButton;
        private System.Windows.Forms.Button valueButton;
        private System.Windows.Forms.Button nameButton;
        private System.Windows.Forms.Button taxButton;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(760, 440);
            this.Text = "Week 6 - Lesson Practice";
            this.promptLabel = new System.Windows.Forms.Label();
            this.promptLabel.Name = "promptLabel";
            this.promptLabel.SetBounds(20, 20, 670, 30);
            this.promptLabel.Text = "Price (used by the tax button)";
            this.Controls.Add(this.promptLabel);
            this.priceTextBox = new System.Windows.Forms.TextBox();
            this.priceTextBox.Name = "priceTextBox";
            this.priceTextBox.SetBounds(20, 65, 670, 30);
            this.priceTextBox.Text = "";
            this.Controls.Add(this.priceTextBox);
            this.resultLabel = new System.Windows.Forms.Label();
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.SetBounds(20, 110, 670, 30);
            this.resultLabel.Text = "Choose a button to call a method.";
            this.Controls.Add(this.resultLabel);
            this.helloButton = new System.Windows.Forms.Button();
            this.helloButton.Name = "helloButton";
            this.helloButton.Text = "Call a method";
            this.helloButton.SetBounds(20, 340, 165, 36);
            this.helloButton.Click += new System.EventHandler(this.helloButton_Click);
            this.Controls.Add(this.helloButton);
            this.valueButton = new System.Windows.Forms.Button();
            this.valueButton.Name = "valueButton";
            this.valueButton.Text = "Pass arguments";
            this.valueButton.SetBounds(200, 340, 165, 36);
            this.valueButton.Click += new System.EventHandler(this.valueButton_Click);
            this.Controls.Add(this.valueButton);
            this.nameButton = new System.Windows.Forms.Button();
            this.nameButton.Name = "nameButton";
            this.nameButton.Text = "Named arguments";
            this.nameButton.SetBounds(380, 340, 165, 36);
            this.nameButton.Click += new System.EventHandler(this.nameButton_Click);
            this.Controls.Add(this.nameButton);
            this.taxButton = new System.Windows.Forms.Button();
            this.taxButton.Name = "taxButton";
            this.taxButton.Text = "Default argument";
            this.taxButton.SetBounds(560, 340, 165, 36);
            this.taxButton.Click += new System.EventHandler(this.taxButton_Click);
            this.Controls.Add(this.taxButton);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
