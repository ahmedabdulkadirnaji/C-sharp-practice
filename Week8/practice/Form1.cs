using System;
using System.IO;
using System.Windows.Forms;

namespace Week8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Adapted from Chapter 7, slides 12, 15 and 16: for changes, foreach reads.
        private void foreachButton_Click(object sender, EventArgs e)
        {
            int[] numbers = { 10, 20, 30 };
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] += 5;
            }

            outputListBox.Items.Clear();
            foreach (int val in numbers)
            {
                outputListBox.Items.Add(val);
            }
            resultLabel.Text = "Length: " + numbers.Length;
        }

        // Adapted from Chapter 7, slide 18: the whole array is one argument.
        private void passButton_Click(object sender, EventArgs e)
        {
            string[] people = { "Bill", "Jill", "Phil", "Will" };
            ShowArray(people);
            resultLabel.Text = "First: " + people[0];
        }

        private void ShowArray(string[] strArray)
        {
            outputListBox.Items.Clear();
            foreach (string str in strArray)
            {
                outputListBox.Items.Add(str);
            }
        }

        // Adapted from Chapter 7, slides 19-21.
        private void highestButton_Click(object sender, EventArgs e)
        {
            int[] numbers = { 8, 1, 12, 6, 2 };
            int highest = numbers[0];
            int lowest = numbers[0];
            for (int index = 1; index < numbers.Length; index++)
            {
                if (numbers[index] > highest)
                {
                    highest = numbers[index];
                }
                if (numbers[index] < lowest)
                {
                    lowest = numbers[index];
                }
            }
            resultLabel.Text = "Highest: " + highest + ", lowest: " + lowest;
        }

        // Adapted from Chapter 7, slide 17, with using and exception handling.
        private void fileButton_Click(object sender, EventArgs e)
        {
            int[] numbers = { 10, 20, 30, 40, 50 };
            int[] copy = new int[numbers.Length];
            try
            {
                using (StreamWriter outputFile = File.CreateText("Values.txt"))
                {
                    for (int index = 0; index < numbers.Length; index++)
                    {
                        outputFile.WriteLine(numbers[index]);
                    }
                }

                int count = 0;
                using (StreamReader inputFile = File.OpenText("Values.txt"))
                {
                    while (count < copy.Length && !inputFile.EndOfStream)
                    {
                        copy[count] = int.Parse(inputFile.ReadLine());
                        count++;
                    }
                }

                outputListBox.Items.Clear();
                foreach (int val in copy)
                {
                    outputListBox.Items.Add(val);
                }
                resultLabel.Text = "Values read from file: " + count;
            }
            catch (IOException)
            {
                MessageBox.Show("Cannot use Values.txt.");
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Access denied.");
            }
        }
    }
}
