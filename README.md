# Crimson-Calc
A modern, dark-themed Calculator built with C# and WinForms featuring Enum-based logic and a custom UI.




# Modern C# WinForms Calculator 🧮

A modern, high-performance calculator application built with C# and the WinForms framework. This project focuses on clean UI design and reliable programming logic.

## 🌟 Key Features
- **Sleek UI:** Dark-themed interface with custom-styled buttons for a "Gaming" aesthetic.
- **Robust Logic:** Utilizes `Enums` and `Switch-Case` statements for clean and maintainable code.
- **Smart Error Handling:** Prevents crashes with custom alerts for "Division by Zero."
- **Live Clock:** Features a real-time digital clock integrated into the header.
- **Precision:** Uses the `decimal` data type to ensure high accuracy for all calculations.

## 🛠️ Tech Stack
- **Language:** C#
- **Framework:** .NET WinForms
- **IDE:** Visual Studio 2022

## 📸 Preview
<p align="center">
  <img src="https://github.com/user-attachments/assets/ae02998e-d0fe-4de8-8e89-decc54604cf2" width="400" />
  <img src="https://github.com/user-attachments/assets/cb5be5c1-4df8-4cea-92f8-f03edbec5d3d" width="400" />
</p>

## 🚀 How it Works (Logic Overview)
The application follows a standard state-machine logic:
1. **First Input:** Stores the value from the display into `_Numb

er1` when an operator is clicked.
2. **State Management:** Uses an `EN_operation` enum to remember which math operation was selected.
3. **Execution:** Upon clicking `=`, the program parses the current display as `_Number2` and executes the calculation based on the stored enum.

```csharp
switch (SUB)
{
    case EN_operation.Plus:
        _Result = _Number1 + _Number2;
        break;
   

