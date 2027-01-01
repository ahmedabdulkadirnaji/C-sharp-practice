# Week 6 - Lesson Practice

## Concepts
Chapter 5, part 1: void methods, method calls, the return point, parameters, named arguments and default arguments.

## Chapter summary
- Methods break a large program into small, manageable pieces. This is called modularization, or divide and conquer.
- A void method runs its statements and returns no value. Its header gives the access modifier, return type, name and parentheses.
- private methods can be called only inside the same class; public methods can also be called from outside it.
- A method runs when it is called. When it ends, the program continues from the return point, just after the call.
- Top-down design divides a task into subtasks until each one is small enough to become a method.
- An argument is the data passed in a call. A parameter is the variable that receives it. Their types must be compatible: an int can go into a double or decimal parameter, but a double cannot go into an int parameter.
- Several arguments match the parameters in order. Named arguments, such as `lastName: "DUAD"`, match by name instead.
- A default argument, such as `decimal taxRate = 0.07m`, is used when the call leaves that argument out.


## Examples from the lesson
The comments in [Form1.cs](practice/Form1.cs) identify the source chapter and slide for each example. Some short examples follow the supplied Gaddis Visual C# sixth edition slides directly; others adapt them with input controls, event handlers or error handling. Added practice code is marked. Slide numbers refer to positions in your supplied PowerPoint, whose section numbers sometimes differ from the chapter number.

## Visual Studio files
- Form1.cs contains the constructor and button Click handlers, in the style used in class.
- Form1.Designer.cs contains control creation and InitializeComponent.
- Program.cs starts the application.

Open practice/Week6.csproj in Visual Studio on Windows with the .NET desktop development workload and .NET Framework 4.8 targeting pack. Press F5. Use View Designer on Form1.cs to see the form; edit exercise logic in Form1.cs.

## Practice checks
Call a method shows Start, Hello and End in that order. Pass arguments shows 5, 20 and 700. Named arguments shows SHUAB DUAD twice. Enter 100 and choose Default argument: 7.00, then 8.00 (separator follows your system settings). Invalid text displays a message. The price input is added practice code, and the result uses "F2" where the slide uses "c" for currency.

## Code images
These are generated illustrations of the included Form1.cs lesson examples, not personal Visual Studio screenshots. Repository preparation and supporting code used AI assistance.

![Lesson example 1](screenshot/code-01.png)

![Lesson example 2](screenshot/code-02.png)

Source: supplied Chapter 5 PowerPoint, Gaddis, Starting Out with Visual C#, sixth edition. The original slides are not redistributed here.