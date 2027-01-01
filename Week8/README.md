# Week 8 - Lesson Practice

## Concepts
Chapter 7, part 1: value and reference types, array basics, loops, files, passing arrays to methods, and the highest and lowest values.

## Chapter summary
- A value type variable holds its own data, and copying it duplicates the value. A reference variable refers to an object in memory, so two variables can refer to the same object. In C#, string is also a reference type, although its text cannot be changed after it is created.
- An array stores several items of the same type: `int[] numbers = new int[6];`. Arrays are reference type objects.
- Each element has a subscript. The first is 0 and the last is Length - 1. Numeric elements start at 0.
- An array can be initialized when it is declared: `int[] numbers = { 10, 20, 30 };`.
- Length gives the number of elements. Going past the last subscript causes IndexOutOfRangeException.
- foreach reads every element in order. Its iteration variable is read-only, so use a for loop to change elements.
- A loop can write an array to a file and read it back. Check both the array length and EndOfStream when reading.
- A whole array can be passed to a method, or one element at a time.
- To find the highest value, start with element 0 and replace it whenever a larger element is found. The lowest works the same way with <.


## Examples from the lesson
The comments in [Form1.cs](practice/Form1.cs) identify the source chapter and slide for each example. Some short examples follow the supplied Gaddis Visual C# sixth edition slides directly; others adapt them with input controls, event handlers or error handling. Added practice code is marked. Slide numbers refer to positions in your supplied PowerPoint, whose section numbers sometimes differ from the chapter number.

## Visual Studio files
- Form1.cs contains the constructor and button Click handlers, in the style used in class.
- Form1.Designer.cs contains control creation and InitializeComponent.
- Program.cs starts the application.

Open practice/Week8.csproj in Visual Studio on Windows with the .NET desktop development workload and .NET Framework 4.8 targeting pack. Press F5. Use View Designer on Form1.cs to see the form; edit exercise logic in Form1.cs.

## Practice checks
Loop an array lists 15, 25 and 35 with length 3. Pass an array lists Bill, Jill, Phil and Will. Highest and lowest shows 12 and 1. Array and file lists 10 to 50 and reports 5 values. Values.txt is created beside the program, normally in practice/bin/Debug, and is overwritten each time. The list box output is added practice code in place of repeated message boxes.

## Code images
These are generated illustrations of the included Form1.cs lesson examples, not personal Visual Studio screenshots. Repository preparation and supporting code used AI assistance.

![Lesson example 1](screenshot/code-01.png)

![Lesson example 2](screenshot/code-02.png)

Source: supplied Chapter 7 PowerPoint, Gaddis, Starting Out with Visual C#, sixth edition. The original slides are not redistributed here.