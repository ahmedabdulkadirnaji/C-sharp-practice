namespace Week7
{
    partial class Form1
    {
        private System.Windows.Forms.Label promptLabel;
        private System.Windows.Forms.TextBox userAgeTextBox;
        private System.Windows.Forms.TextBox friendAgeTextBox;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.Button refButton;
        private System.Windows.Forms.Button outButton;
        private System.Windows.Forms.Button sumButton;
        private System.Windows.Forms.Button evenButton;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(760, 440);
            this.Text = "Week 7 - Lesson Practice";
            this.promptLabel = new System.Windows.Forms.Label();
            this.promptLabel.Name = "promptLabel";
            this.promptLabel.SetBounds(20, 20, 670, 30);
            this.promptLabel.Text = "Your age, then your friend's age (whole numbers)";
            this.Controls.Add(this.promptLabel);
            this.userAgeTextBox = new System.Windows.Forms.TextBox();
            this.userAgeTextBox.Name = "userAgeTextBox";
            this.userAgeTextBox.SetBounds(20, 65, 325, 30);
            this.userAgeTextBox.Text = "";
            this.Controls.Add(this.userAgeTextBox);
            this.friendAgeTextBox = new System.Windows.Forms.TextBox();
            this.friendAgeTextBox.Name = "friendAgeTextBox";
            this.friendAgeTextBox.SetBounds(365, 65, 325, 30);
            this.friendAgeTextBox.Text = "";
            this.Controls.Add(this.friendAgeTextBox);
            this.resultLabel = new System.Windows.Forms.Label();
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.SetBounds(20, 110, 670, 30);
            this.resultLabel.Text = "Results appear here.";
            this.Controls.Add(this.resultLabel);
            this.refButton = new System.Windows.Forms.Button();
            this.refButton.Name = "refButton";
            this.refButton.Text = "Value and ref";
            this.refButton.SetBounds(20, 340, 165, 36);
            this.refButton.Click += new System.EventHandler(this.refButton_Click);
            this.Controls.Add(this.refButton);
            this.outButton = new System.Windows.Forms.Button();
            this.outButton.Name = "outButton";
            this.outButton.Text = "Output parameter";
            this.outButton.SetBounds(200, 340, 165, 36);
            this.outButton.Click += new System.EventHandler(this.outButton_Click);
            this.Controls.Add(this.outButton);
            this.sumButton = new System.Windows.Forms.Button();
            this.sumButton.Name = "sumButton";
            this.sumButton.Text = "Add the ages";
            this.sumButton.SetBounds(380, 340, 165, 36);
            this.sumButton.Click += new System.EventHandler(this.sumButton_Click);
            this.Controls.Add(this.sumButton);
            this.evenButton = new System.Windows.Forms.Button();
            this.evenButton.Name = "evenButton";
            this.evenButton.Text = "Is my age even?";
            this.evenButton.SetBounds(560, 340, 165, 36);
            this.evenButton.Click += new System.EventHandler(this.evenButton_Click);
            this.Controls.Add(this.evenButton);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
