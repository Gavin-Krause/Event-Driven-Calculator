Event-Driven Console Calculator
A C# console calculator that uses the delegate/event pattern to separate performing calculations from handling their results — instead of printing output directly, the calculator fires an event that subscribers respond to.

Overview:
The program reads simple math commands from the console (e.g. add 2 3), performs the operation, and displays the result. What makes it interesting isn't the math itself, but how the result gets displayed: via a custom event rather than a direct method call.
