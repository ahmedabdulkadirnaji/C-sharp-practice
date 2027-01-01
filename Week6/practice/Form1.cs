using System;
using System.Windows.Forms;

namespace Week6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Chapter 5, slide 8: the program returns here after the method ends.
        private void helloButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Start");
            SayHello();
            MessageBox.Show("End");
        }

        private void SayHello()
        {
            MessageBox.Show("Hello");
        }

        // Chapter 5, slides 10-11: a variable and an expression as arguments.
        private void valueButton_Click(object sender, EventArgs e)
        {
            int x = 5;
            DisplayValue(x);
            DisplayValue(x * 4);
            DisplayValue(int.Parse("700"));
        }

        private void DisplayValue(int value)
        {
            MessageBox.Show(value.ToString());
        }

        // Chapter 5, slide 14: both calls show the same name.
        private void nameButton_Click(object sender, EventArgs e)
        {
            ShowName(firstName: "SHUAB", lastName: "DUAD");
            ShowName(lastName: "DUAD", firstName: "SHUAB");
        }

        private void ShowName(string firstName, string lastName)
        {
            MessageBox.Show(firstName + " " + lastName);
        }

        // Adapted from Chapter 5, slide 15, with a price typed by the user.
        private void taxButton_Click(object sender, EventArgs e)
        {
            decimal price;
            if (!decimal.TryParse(priceTextBox.Text, out price))
            {
                MessageBox.Show("Enter a numeric price.");
                return;
            }

            ShowTax(price);
            ShowTax(price, 0.08m);
        }

        private void ShowTax(decimal price, decimal taxRate = 0.07m)
        {
            decimal tax = price * taxRate;
            resultLabel.Text = "The tax is " + tax.ToString("F2");
            MessageBox.Show(resultLabel.Text);
        }
    }
}
