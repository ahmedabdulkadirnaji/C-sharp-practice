namespace Week9
{
    partial class Form1
    {
        private System.Windows.Forms.Label promptLabel;
        private System.Windows.Forms.TextBox searchTextBox;
        private System.Windows.Forms.ListBox outputListBox;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.Button sortButton;
        private System.Windows.Forms.Button searchButton;
        private System.Windows.Forms.Button tableButton;
        private System.Windows.Forms.Button listButton;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(760, 440);
            this.Text = "Week 9 - Lesson Practice";
            this.promptLabel = new System.Windows.Forms.Label();
            this.promptLabel.Name = "promptLabel";
            this.promptLabel.SetBounds(20, 20, 670, 30);
            this.promptLabel.Text = "Number to search for (array: 8, 1, 12, 6, 2)";
            this.Controls.Add(this.promptLabel);
            this.searchTextBox = new System.Windows.Forms.TextBox();
            this.searchTextBox.Name = "searchTextBox";
            this.searchTextBox.SetBounds(20, 65, 670, 30);
            this.searchTextBox.Text = "";
            this.Controls.Add(this.searchTextBox);
            this.outputListBox = new System.Windows.Forms.ListBox();
            this.outputListBox.Name = "outputListBox";
            this.outputListBox.SetBounds(20, 110, 670, 170);
            this.Controls.Add(this.outputListBox);
            this.resultLabel = new System.Windows.Forms.Label();
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.SetBounds(20, 295, 670, 30);
            this.resultLabel.Text = "Choose a button.";
            this.Controls.Add(this.resultLabel);
            this.sortButton = new System.Windows.Forms.Button();
            this.sortButton.Name = "sortButton";
            this.sortButton.Text = "Selection sort";
            this.sortButton.SetBounds(20, 340, 165, 36);
            this.sortButton.Click += new System.EventHandler(this.sortButton_Click);
            this.Controls.Add(this.sortButton);
            this.searchButton = new System.Windows.Forms.Button();
            this.searchButton.Name = "searchButton";
            this.searchButton.Text = "Binary search";
            this.searchButton.SetBounds(200, 340, 165, 36);
            this.searchButton.Click += new System.EventHandler(this.searchButton_Click);
            this.Controls.Add(this.searchButton);
            this.tableButton = new System.Windows.Forms.Button();
            this.tableButton.Name = "tableButton";
            this.tableButton.Text = "2D array";
            this.tableButton.SetBounds(380, 340, 165, 36);
            this.tableButton.Click += new System.EventHandler(this.tableButton_Click);
            this.Controls.Add(this.tableButton);
            this.listButton = new System.Windows.Forms.Button();
            this.listButton.Name = "listButton";
            this.listButton.Text = "List";
            this.listButton.SetBounds(560, 340, 165, 36);
            this.listButton.Click += new System.EventHandler(this.listButton_Click);
            this.Controls.Add(this.listButton);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
