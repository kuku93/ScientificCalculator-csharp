# Scientific Calculator – C# (.NET)

A clean, extensible **Scientific Calculator** built using **C# and .NET 8**, designed with proper project structure, separation of concerns, and unit testing.  
This project demonstrates professional .NET development practices suitable for production environments.

---

## ✨ Features

- Basic arithmetic operations
  - Addition
  - Subtraction
  - Multiplication
  - Division (with error handling)
- Scientific operations
  - Power
  - Square Root (with validation)
  - Log of 10

- Clean architecture using folders and namespaces
- Unit testing using **xUnit**
- Exception handling for invalid inputs
- GitHub-ready project structure

---

## 🏗️ Project Structure

ScientificCalculator/
├── src/
│ └── ScientificCalculator.App/
│ ├── Core/
│ │ └── Calculator.cs
│ ├── Operations/
│ │ └── ScientificOperations.cs
│ └── Program.cs
│
├── tests/
│ └── ScientificCalculator.Tests/
│ ├── Core/
│ └── Operations/
│
├── ScientificCalculator.sln
├── .editorconfig
└── README.md


---

## 🛠️ Technologies Used

- **C#**
- **.NET 8 (LTS)**
- **xUnit** for unit testing
- **VS Code** as IDE

---

## ▶️ How to Run the Application

From the solution root:

```bash
dotnet run --project src/ScientificCalculator.App

## ▶️ How to Run the Tests

dotnet test


🚀 Future Enhancements

Menu-driven console UI

Trigonometric functions (sin, cos, tan)

Logging support

CI pipeline using GitHub Actions

👨‍💻 Author

Built as a learning and portfolio project to demonstrate clean C# and .NET development practices.

