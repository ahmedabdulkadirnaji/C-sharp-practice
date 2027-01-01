using System;
using System.Windows.Forms;

namespace Week7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Adapted from Chapter 5, slides 16-17: a copy compared with a reference.
        private void refButton_Click(object sender, EventArgs e)
        {
            int myVar = 99;
            SetCopyToZero(myVar);
            MessageBox.Show("After a value parameter: " + myVar);
            SetToZero(ref myVar);
            MessageBox.Show("After a ref parameter: " + myVar);
        }

        private void SetCopyToZero(int number)
        {
            number = 0;
        }

        private void SetToZero(ref int number)
        {
            number = 0;
        }

        // Adapted from Chapter 5, slide 18: out assigns the variable a value.
        private void outButton_Click(object sender, EventArgs e)
        {
            int myVar;
            GetStartValue(out myVar);
            MessageBox.Show("The out value is " + myVar);
        }

        private void GetStartValue(out int number)
        {
            number = 0;
        }

        // Adapted from Chapter 5, slides 21-22, with input validation.
        private void sumButton_Click(object sender, EventArgs e)
        {
            int userAge, friendAge;
            if (int.TryParse(userAgeTextBox.Text, out userAge) &&
                int.TryParse(friendAgeTextBox.Text, out friendAge))
            {
                int combinedAge = Sum(userAge, friendAge);
                resultLabel.Text = "Combined age: " + combinedAge;
            }
            else
            {
                MessageBox.Show("Enter two whole numbers.");
            }
        }

        private int Sum(int num1, int num2)
        {
            return num1 + num2;
        }

        // Adapted from Chapter 5, slides 22-23: a Boolean method as a condition.
        private void evenButton_Click(object sender, EventArgs e)
        {
            int userAge;
            if (!int.TryParse(userAgeTextBox.Text, out userAge))
            {
                MessageBox.Show("Enter your age as a whole number.");
            }
            else if (IsEven(userAge))
            {
                resultLabel.Text = userAge + " is even.";
            }
            else
            {
                resultLabel.Text = userAge + " is odd.";
            }
        }

        private bool IsEven(int number)
        {
            return number % 2 == 0;
        }
    }
}
