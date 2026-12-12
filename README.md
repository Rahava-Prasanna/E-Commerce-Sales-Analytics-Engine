# E-Commerce Sales Analytics Engine

A C# console-based application that simulates an E-Commerce Sales Analytics Engine by analyzing order data to generate meaningful business insights.

The application uses LINQ (Language Integrated Query) to process sales records, calculate revenue, analyze customer spending, group sales by product category, and track order statuses.

## Key Features

- Calculate total revenue from completed orders.
- Retrieve and sort completed orders based on total order value.
- Generate category-wise revenue reports.
- Calculate total spending by individual customers.
- Count orders based on their current status.

## Concepts Demonstrated

This project demonstrates modern C# and LINQ concepts, including:

- **LINQ Filtering:** Using `Where()` to retrieve orders based on specific conditions.
- **Sorting:** Using `OrderByDescending()` to arrange orders by total value.
- **Projection:** Using `Select()` to retrieve and transform relevant order information.
- **Grouping:** Using `GroupBy()` to organize orders by category, customer, and status.
- **Aggregation:** Using `Sum()` and `Count()` to calculate sales totals and order counts.
- **Lambda Expressions:** Using concise expressions to define query conditions and transformations.

## Technologies Used

- C#
- .NET 8
- LINQ
- Visual Studio 2022
- Git and GitHub

## Project Structure

```text
SalesAnalytics/
│
├── SalesAnalytics.csproj
├── SalesAnalytics.sln
├── Program.cs
├── Order.cs
├── README.md
└── .gitignore
```

## Getting Started

### Prerequisites

Before running this project, ensure that you have:

- Visual Studio 2022
- .NET 8 SDK
- Git

### Clone the Repository

Open a terminal or command prompt and execute:

```bash
git clone https://github.com/Rahava-Prasanna/E-Commerce-Sales-Analytics.git
```

Navigate to the project directory:

```bash
cd E-Commerce-Sales-Analytics
```

### Run the Application

Execute the following command:

```bash
dotnet run
```

Alternatively, open `SalesAnalytics.sln` in Visual Studio 2022 and press `Ctrl + F5` to run the application.

## Project Objective

To understand and implement modern C# features and LINQ operations through a practical E-Commerce sales analysis scenario, while learning how to transform raw order data into useful business insights.
