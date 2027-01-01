using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Week9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Adapted from Chapter 7, slides 22-23: selection sort.
        private void sortButton_Click(object sender, EventArgs e)
        {
            int[] numbers = { 8, 1, 12, 6, 2 };
            SelectionSort(numbers);

            outputListBox.Items.Clear();
            foreach (int val in numbers)
            {
                outputListBox.Items.Add(val);
            }
            resultLabel.Text = "Sorted in ascending order.";
        }

        private void SelectionSort(int[] iArray)
        {
            int minIndex, minValue;
            for (int startScan = 0; startScan < iArray.Length - 1; startScan++)
            {
                minIndex = startScan;
                minValue = iArray[startScan];
                for (int index = startScan + 1; index < iArray.Length; index++)
                {
                    if (iArray[index] < minValue)
                    {
                        minValue = iArray[index];
                        minIndex = index;
                    }
                }
                Swap(ref iArray[minIndex], ref iArray[startScan]);
            }
        }

        private void Swap(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }

        // Adapted from Chapter 7, slide 24: the array must be sorted first.
        private void searchButton_Click(object sender, EventArgs e)
        {
            int value;
            if (!int.TryParse(searchTextBox.Text, out value))
            {
                MessageBox.Show("Enter a whole number.");
                return;
            }

            int[] numbers = { 8, 1, 12, 6, 2 };
            SelectionSort(numbers);
            int position = BinarySearch(numbers, value);
            if (position == -1)
            {
                resultLabel.Text = value + " was not found.";
            }
            else
            {
                resultLabel.Text = value + " is at sorted subscript " + position + ".";
            }
        }

        private int BinarySearch(int[] iArray, int value)
        {
            int first = 0;
            int last = iArray.Length - 1;
            while (first <= last)
            {
                int middle = (first + last) / 2;
                if (iArray[middle] == value)
                {
                    return middle;
                }
                else if (iArray[middle] > value)
                {
                    last = middle - 1;
                }
                else
                {
                    first = middle + 1;
                }
            }
            return -1;
        }

        // Adapted from Chapter 7, slides 28 and 31-32: rows and columns.
        private void tableButton_Click(object sender, EventArgs e)
        {
            int[,] scores = { { 71, 67, 45, 82 },
                              { 54, 87, 90, 68 },
                              { 80, 75, 39, 61 } };

            outputListBox.Items.Clear();
            for (int row = 0; row < scores.GetLength(0); row++)
            {
                for (int col = 0; col < scores.GetLength(1); col++)
                {
                    outputListBox.Items.Add("scores[" + row + "," + col + "] = " +
                        scores[row, col]);
                }
            }
            resultLabel.Text = scores.GetLength(0) + " rows, " +
                scores.GetLength(1) + " columns, " + scores.Length + " elements.";
        }

        // Adapted from Chapter 7, slides 37-39: Add, Insert, Remove and Count.
        private void listButton_Click(object sender, EventArgs e)
        {
            List<string> nameList = new List<string>() { "Kris", "Nina", "Ravi" };
            nameList.Add("Bill");
            nameList.Insert(0, "Ali");
            nameList.Remove("Nina");
            nameList.RemoveAt(1);

            outputListBox.Items.Clear();
            for (int index = 0; index < nameList.Count; index++)
            {
                outputListBox.Items.Add(nameList[index]);
            }
            resultLabel.Text = "Count: " + nameList.Count;
        }
    }
}
