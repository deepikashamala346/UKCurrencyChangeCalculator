# UK Currency Change Calculator

A .NET 8 console application that calculates the minimum number of UK notes and coins required to return change for a purchase.

The solution demonstrates clean software engineering practices by following SOLID principles, Dependency Injection, layered architecture, robust input validation, and comprehensive unit testing.

---

# Overview

The application calculates the minimum number of UK currency denominations required to return change to a customer.

The project is designed with maintainability and testability in mind by separating responsibilities into distinct layers and using interfaces with Dependency Injection.

---

# Features

- Calculate change using standard UK currency denominations.
- Returns the minimum number of notes and coins.
- Robust input validation with meaningful error messages.
- Uses integer pence internally to avoid floating-point precision issues.
- Clean layered architecture.
- Dependency Injection throughout the application.
- Comprehensive unit tests using xUnit.
- Console application with clear and user-friendly output.

---

# UK Denominations Supported

| Notes | Coins |
|-------|-------|
| £50 | 50p |
| £20 | 20p |
| £10 | 10p |
| £5 | 5p |
| £2 | 2p |
| £1 | 1p |

---

# Solution Structure

```
CurrencyCalculator.sln

├── CurrencyCalculator.Console
│   ├── Program.cs
│   └── App.cs
│
├── CurrencyCalculator.Application
│   ├── Interfaces
│   └── Services
│
├── CurrencyCalculator.Domain
│   └── Models
│
└── CurrencyCalculator.Tests
```

---

# Architecture

```
Program
    │
    ▼
Dependency Injection
    │
    ▼
App
    │
    ├── InputValidator
    ├── ChangeCalculator
    └── OutputFormatter
```

---

# Responsibilities

### App

- Coordinates the application workflow.
- Reads user input.
- Calls validation, calculation, and output services.

### InputValidator

Responsible for validating:

- Empty input
- Invalid numeric values
- Negative values
- Amount paid greater than zero
- Purchase price not exceeding amount paid
- Maximum of two decimal places

### ChangeCalculator

- Calculates change using the Greedy Algorithm.
- Uses integer pence internally.
- Returns the minimum number of UK notes and coins.

### OutputFormatter

- Displays calculated change.
- Displays validation errors.
- Formats console output.

---

# Algorithm

The application uses the **Greedy Algorithm**.

Starting with the highest denomination (£50) and working down to the smallest denomination (1p), it selects as many of each denomination as possible before moving to the next smaller denomination.

For UK currency denominations, this approach always produces the minimum number of notes and coins.

---

# Technologies Used

- .NET 8
- C#
- Dependency Injection
- xUnit
- Clean Architecture
- SOLID Principles

---

# Prerequisites

- .NET 8 SDK
- Visual Studio 2022 or later

---

# Build

```bash
dotnet build
```

---

# Run

```bash
dotnet run --project CurrencyCalculator.Console
```

---

# Run Unit Tests

```bash
dotnet test
```

---

# Sample Execution

```
========================================
    UK Currency Change Calculator
========================================

Enter amount paid (£): 20

Enter purchase price (£): 5.50

Your change is:
----------------
1 x £10
2 x £2
1 x 50p

Would you like to perform another calculation? (Y/N): N

Thank you for using the UK Currency Change Calculator.
```

---

# Sample Application Output

The screenshot below demonstrates a successful execution of the application.

```text
docs/application-output.png
```

![Application Output](docs/application-output.png)

---

# Input Validation Example

Example of validation when invalid input is entered.

```text
docs/invalid-input.png
```

![Input Validation](docs/invalid-input.png)

---

# Unit Test Results

The solution includes comprehensive unit tests covering business logic and input validation.

Test coverage includes:

- Valid input
- Invalid input
- Empty input
- Negative values
- Purchase price greater than amount paid
- No change scenario
- Large amount calculations
- Multiple denomination combinations
- Boundary conditions
- Decimal precision validation

The screenshot below shows all unit tests passing successfully.

```text
docs/unit-tests.png
```

![Unit Tests](docs/unit-tests.png)

---

# Assumptions

- All monetary values are entered in pounds (£).
- Purchase price may be zero.
- Amount paid must be greater than zero.
- Currency values support a maximum of two decimal places.
- Change is calculated using the minimum number of UK denominations.

---

# Design Decisions

- Dependency Injection is used to decouple application components.
- Interfaces improve maintainability and testability.
- Business logic is separated from presentation.
- Currency calculations use integer pence internally to eliminate floating-point precision issues.
- The application follows the Single Responsibility Principle by separating validation, calculation, and presentation into individual services.
- Comprehensive unit tests verify both business logic and validation rules.

---

# Future Improvements

Possible future enhancements include:

- Configuration-driven currency denominations.
- Support for additional currencies.
- Logging using `ILogger`.
- Export calculation results to a file.
- REST API implementation.
- Graphical user interface (GUI).
- CI/CD pipeline with GitHub Actions.

---

# Author

**Deepika Shamala**
