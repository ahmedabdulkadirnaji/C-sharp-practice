namespace Week8
{
    partial class Form1
    {
        private System.Windows.Forms.Label promptLabel;
        private System.Windows.Forms.ListBox outputListBox;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.Button foreachButton;
        private System.Windows.Forms.Button passButton;
        private System.Windows.Forms.Button highestButton;
        private System.Windows.Forms.Button fileButton;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(760, 440);
            this.Text = "Week 8 - Lesson Practice";
            this.promptLabel = new System.Windows.Forms.Label();
            this.promptLabel.Name = "promptLabel";
            this.promptLabel.SetBounds(20, 20, 670, 30);
            this.promptLabel.Text = "Array values appear in the list.";
            this.Controls.Add(this.promptLabel);
            this.outputListBox = new System.Windows.Forms.ListBox();
            this.outputListBox.Name = "outputListBox";
            this.outputListBox.SetBounds(20, 65, 670, 215);
            this.Controls.Add(this.outputListBox);
            this.resultLabel = new System.Windows.Forms.Label();
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.SetBounds(20, 295, 670, 30);
            this.resultLabel.Text = "Choose a button.";
            this.Controls.Add(this.resultLabel);
            this.foreachButton = new System.Windows.Forms.Button();
            this.foreachButton.Name = "foreachButton";
            this.foreachButton.Text = "Loop an array";
            this.foreachButton.SetBounds(20, 340, 165, 36);
            this.foreachButton.Click += new System.EventHandler(this.foreachButton_Click);
            this.Controls.Add(this.foreachButton);
            this.passButton = new System.Windows.Forms.Button();
            this.passButton.Name = "passButton";
            this.passButton.Text = "Pass an array";
            this.passButton.SetBounds(200, 340, 165, 36);
            this.passButton.Click += new System.EventHandler(this.passButton_Click);
            this.Controls.Add(this.passButton);
            this.highestButton = new System.Windows.Forms.Button();
            this.highestButton.Name = "highestButton";
            this.highestButton.Text = "Highest and lowest";
            this.highestButton.SetBounds(380, 340, 165, 36);
            this.highestButton.Click += new System.EventHandler(this.highestButton_Click);
            this.Controls.Add(this.highestButton);
            this.fileButton = new System.Windows.Forms.Button();
            this.fileButton.Name = "fileButton";
            this.fileButton.Text = "Array and file";
            this.fileButton.SetBounds(560, 340, 165, 36);
            this.fileButton.Click += new System.EventHandler(this.fileButton_Click);
            this.Controls.Add(this.fileButton);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
