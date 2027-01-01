# Week 7 - Lesson Practice

## Concepts
Chapter 5, part 2: passing by value, ref and out parameters, and value-returning methods.

## Chapter summary
- A value parameter receives a copy, so changing it does not change the original variable.
- A ref parameter refers to the original variable. Write ref in both the header and the call, and give the variable a value first.
- An out parameter also refers to the original variable, but it needs no value before the call. The method must assign one before it ends. TryParse uses out in this way.
- A value-returning method sends a value back to the statement that called it. int.Parse is an example supplied by .NET.
- The return statement gives the result, and its type must match the method's return type.
- Store the returned value in a variable when you need to use it again.
- A Boolean method returns true or false and can be used directly as an if condition.
- A method can also return a string, for example `return first + " " + middle + " " + last;`.


## Examples from the lesson
The comments in [Form1.cs](practice/Form1.cs) identify the source chapter and slide for each example. Some short examples follow the supplied Gaddis Visual C# sixth edition slides directly; others adapt them with input controls, event handlers or error handling. Added practice code is marked. Slide numbers refer to positions in your supplied PowerPoint, whose section numbers sometimes differ from the chapter number.

## Visual Studio files
- Form1.cs contains the constructor and button Click handlers, in the style used in class.
- Form1.Designer.cs contains control creation and InitializeComponent.
- Program.cs starts the application.

Open practice/Week7.csproj in Visual Studio on Windows with the .NET desktop development workload and .NET Framework 4.8 targeting pack. Press F5. Use View Designer on Form1.cs to see the form; edit exercise logic in Form1.cs.

## Practice checks
Value and ref shows 99, then 0: only ref changes the original. Output parameter shows 0. Enter 20 and 23: Add the ages gives 43, and Is my age even? reports that 20 is even. Try 21 for an odd result. Text such as abc displays a message. The input controls and validation are added practice code.

## Code images
These are generated illustrations of the included Form1.cs lesson examples, not personal Visual Studio screenshots. Repository preparation and supporting code used AI assistance.

![Lesson example 1](screenshot/code-01.png)

![Lesson example 2](screenshot/code-02.png)

Source: supplied Chapter 5 PowerPoint, Gaddis, Starting Out with Visual C#, sixth edition. The original slides are not redistributed here.