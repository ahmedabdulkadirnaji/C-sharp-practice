namespace Week10
{
    partial class Form1
    {
        private System.Windows.Forms.Label idLabel;
        private System.Windows.Forms.TextBox textBoxId;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label mobileLabel;
        private System.Windows.Forms.TextBox textBoxMobile;
        private System.Windows.Forms.DataGridView dataGridViewContact;
        private System.Windows.Forms.Button buttonInsert;
        private System.Windows.Forms.Button buttonUpdate;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonReload;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(760, 440);
            this.Text = "Week 10 - Lesson Practice";
            this.idLabel = new System.Windows.Forms.Label();
            this.idLabel.Name = "idLabel";
            this.idLabel.SetBounds(20, 20, 150, 30);
            this.idLabel.Text = "ID";
            this.Controls.Add(this.idLabel);
            this.textBoxId = new System.Windows.Forms.TextBox();
            this.textBoxId.Name = "textBoxId";
            this.textBoxId.SetBounds(180, 20, 510, 30);
            this.textBoxId.Text = "";
            this.Controls.Add(this.textBoxId);
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.SetBounds(20, 60, 150, 30);
            this.nameLabel.Text = "NAME";
            this.Controls.Add(this.nameLabel);
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.SetBounds(180, 60, 510, 30);
            this.textBoxName.Text = "";
            this.Controls.Add(this.textBoxName);
            this.mobileLabel = new System.Windows.Forms.Label();
            this.mobileLabel.Name = "mobileLabel";
            this.mobileLabel.SetBounds(20, 100, 150, 30);
            this.mobileLabel.Text = "MOBILE";
            this.Controls.Add(this.mobileLabel);
            this.textBoxMobile = new System.Windows.Forms.TextBox();
            this.textBoxMobile.Name = "textBoxMobile";
            this.textBoxMobile.SetBounds(180, 100, 510, 30);
            this.textBoxMobile.Text = "";
            this.Controls.Add(this.textBoxMobile);
            this.dataGridViewContact = new System.Windows.Forms.DataGridView();
            this.dataGridViewContact.Name = "dataGridViewContact";
            this.dataGridViewContact.SetBounds(20, 140, 670, 185);
            this.dataGridViewContact.ReadOnly = true;
            this.dataGridViewContact.AllowUserToAddRows = false;
            this.Controls.Add(this.dataGridViewContact);
            this.buttonInsert = new System.Windows.Forms.Button();
            this.buttonInsert.Name = "buttonInsert";
            this.buttonInsert.Text = "Insert";
            this.buttonInsert.SetBounds(20, 340, 165, 36);
            this.buttonInsert.Click += new System.EventHandler(this.buttonInsert_Click);
            this.Controls.Add(this.buttonInsert);
            this.buttonUpdate = new System.Windows.Forms.Button();
            this.buttonUpdate.Name = "buttonUpdate";
            this.buttonUpdate.Text = "Update";
            this.buttonUpdate.SetBounds(200, 340, 165, 36);
            this.buttonUpdate.Click += new System.EventHandler(this.buttonUpdate_Click);
            this.Controls.Add(this.buttonUpdate);
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Text = "Delete";
            this.buttonDelete.SetBounds(380, 340, 165, 36);
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            this.Controls.Add(this.buttonDelete);
            this.buttonReload = new System.Windows.Forms.Button();
            this.buttonReload.Name = "buttonReload";
            this.buttonReload.Text = "Load contacts";
            this.buttonReload.SetBounds(560, 340, 165, 36);
            this.buttonReload.Click += new System.EventHandler(this.buttonReload_Click);
            this.Controls.Add(this.buttonReload);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
