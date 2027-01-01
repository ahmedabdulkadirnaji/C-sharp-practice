# Week 9 - Lesson Practice

## Concepts
Chapter 7, part 2: selection sort, binary search, two-dimensional arrays, jagged arrays, the List collection and ImageList.

## Chapter summary
- Selection sort moves the smallest value to element 0, the next smallest to element 1, and so on. Swapping two elements uses ref parameters and a temporary variable.
- Binary search checks the middle element and discards half of the remaining values each time. It is usually faster than checking every element, but the array must already be sorted. It returns -1 here when the value is missing.
- A two-dimensional array has rows and columns: `int[,] scores = new int[3, 4];`. Use `scores[row, col]` to reach an element.
- Length gives the total number of elements. GetLength(0) gives the rows and GetLength(1) gives the columns. Nested loops process them all.
- A jagged array, `int[][]`, has rows that can differ in length. Use `jagArr[row][col]`; `jagArr.Length` gives the rows and `jagArr[row].Length` gives the columns in that row.
- A List grows and shrinks automatically. Add puts an item at the end and Insert puts it at an index; Remove deletes by value and RemoveAt deletes by index.
- Count gives the number of items in a List, as Length does for an array.
- An ImageList holds images of the same size (up to 256 x 256) and format. Use an index to show one in a PictureBox.


## Examples from the lesson
The comments in [Form1.cs](practice/Form1.cs) identify the source chapter and slide for each example. Some short examples follow the supplied Gaddis Visual C# sixth edition slides directly; others adapt them with input controls, event handlers or error handling. Added practice code is marked. Slide numbers refer to positions in your supplied PowerPoint, whose section numbers sometimes differ from the chapter number.

## Visual Studio files
- Form1.cs contains the constructor and button Click handlers, in the style used in class.
- Form1.Designer.cs contains control creation and InitializeComponent.
- Program.cs starts the application.

Open practice/Week9.csproj in Visual Studio on Windows with the .NET desktop development workload and .NET Framework 4.8 targeting pack. Press F5. Use View Designer on Form1.cs to see the form; edit exercise logic in Form1.cs.

## Practice checks
Selection sort lists 1, 2, 6, 8 and 12. Search for 12: sorted subscript 4. Search for 7: not found. Text such as abc displays a message. 2D array lists 12 scores and shows 3 rows, 4 columns. List leaves Ali, Ravi and Bill with a count of 3. The search input and list box output are added practice code. Slide 23 shows `minValue = iArray`; the working code needs `minValue = iArray[startScan]`.

## Code images
These are generated illustrations of the included Form1.cs lesson examples, not personal Visual Studio screenshots. Repository preparation and supporting code used AI assistance.

![Lesson example 1](screenshot/code-01.png)

![Lesson example 2](screenshot/code-02.png)

Source: supplied Chapter 7 PowerPoint, Gaddis, Starting Out with Visual C#, sixth edition. The original slides are not redistributed here.