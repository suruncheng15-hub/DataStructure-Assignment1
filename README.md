# Recipe Management System — Part A

A terminal application for managing a recipe catalogue, shopping list and cooking plan. It can restore recently removed recipes and guide the user through cooking instructions. This repository imports the existing Part A implementation in stages.

## What is supplied

- `RecipeManagement.Core/Models/` — recipe model classes
- `RecipeManagement.Core/RecipeLoader.cs` — reads `data/recipes.json`
- `RecipeManagement.Core/IRecipeManager.cs` — public API
- `RecipeManagement.Application/` — console menu (options labelled PartA / PartB)
- `RecipeManagement.Tests/` — example tests
- `data/recipes.json` — recipe dataset

## Part A collections

`RecipeManager.cs` uses:

- `Dictionary<int, Recipe>`
- `List<string>`
- `LinkedList<int>`
- `Stack<int>`
- `Queue<string>`

Menu options 15–21 are reserved for Part B.

## Build and run

Install the .NET 10 SDK and run these commands from the repository root, where `RecipeManagement.sln` is located.

```bash
dotnet build
dotnet test
dotnet run --project RecipeManagement.Application -- data/recipes.json
```

Menu options 1–14 support Part A, including starting a cooking session and viewing or completing its steps in order.

## Tests

The xUnit suite contains 29 test cases covering all five collections, invalid and missing recipe IDs, empty states and a workflow that combines shopping, planning and cooking.
