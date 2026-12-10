using System;
using System.Collections.Generic;

namespace RecipeManagement.Core;

public sealed class RecipeManager : IRecipeManager
{
    private readonly Dictionary<int, Recipe> recipes = new();
    private readonly List<string> shoppingList = new();
    private readonly LinkedList<int> cookingPlan = new();
    private readonly Stack<int> removedRecipes = new();

    public RecipeManager(IEnumerable<Recipe> recipes)
    {
        ArgumentNullException.ThrowIfNull(recipes);
        foreach (Recipe recipe in recipes)
        {
            if (recipe is null || !AddRecipe(recipe))
            {
                throw new ArgumentException("Recipes must have positive, unique IDs and non-blank titles.", nameof(recipes));
            }
        }
    }

    public int RecipeCount => recipes.Count;
    public int ShoppingItemCount => shoppingList.Count;
    public int CookingPlanCount => cookingPlan.Count;
    public int PendingInstructionCount => 0;
    public int RemovedRecipeCount => removedRecipes.Count;

    public bool AddRecipe(Recipe recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        if (recipe.Id <= 0 || string.IsNullOrWhiteSpace(recipe.Title))
        {
            return false;
        }
        return recipes.TryAdd(recipe.Id, recipe);
    }

    public Recipe? FindRecipe(int recipeId)
    {
        recipes.TryGetValue(recipeId, out Recipe? recipe);
        return recipe;
    }

    public bool RemoveRecipe(int recipeId)
    {
        if (cookingPlan.Contains(recipeId))
        {
            return false;
        }
        return recipes.Remove(recipeId);
    }

    public int AddIngredientsToShoppingList(int recipeId)
    {
        Recipe? recipe = FindRecipe(recipeId);
        if (recipe is null)
        {
            return 0;
        }
        shoppingList.AddRange(recipe.Ingredients);
        return recipe.Ingredients.Count;
    }

    public IReadOnlyList<string> GetShoppingList() =>
        new List<string>(shoppingList);

    public void ClearShoppingList() =>
        shoppingList.Clear();

    public bool AddRecipeToCookingPlan(int recipeId)
    {
        if (!recipes.ContainsKey(recipeId) || cookingPlan.Contains(recipeId))
        {
            return false;
        }
        cookingPlan.AddLast(recipeId);
        return true;
    }

    public bool RemoveRecipeFromCookingPlan(int recipeId)
    {
        if (!cookingPlan.Remove(recipeId))
        {
            return false;
        }
        removedRecipes.Push(recipeId);
        return true;
    }

    public bool RestoreLastRemovedRecipe()
    {
        if (removedRecipes.Count == 0)
        {
            return false;
        }
        int recipeId = removedRecipes.Pop();
        return AddRecipeToCookingPlan(recipeId);
    }

    public int? PeekLastRemovedRecipe() =>
        removedRecipes.Count == 0 ? null : removedRecipes.Peek();

    public IReadOnlyList<int> GetCookingPlan() =>
        new List<int>(cookingPlan);

    public bool StartCooking(int recipeId) =>
        throw new NotImplementedException("Part A: implement StartCooking.");

    public string? PeekNextInstruction() =>
        throw new NotImplementedException("Part A: implement PeekNextInstruction.");

    public string? CompleteNextInstruction() =>
        throw new NotImplementedException("Part A: implement CompleteNextInstruction.");

    public IReadOnlyList<Recipe> SearchByTitle(string searchText) =>
        throw new NotImplementedException("Part B: implement SearchByTitle.");

    public IReadOnlyList<Recipe> SearchByIngredient(string searchText) =>
        throw new NotImplementedException("Part B: implement SearchByIngredient.");

    public IReadOnlyList<Recipe> GetHighestProteinRecipes(int count) =>
        throw new NotImplementedException("Part B: implement GetHighestProteinRecipes.");

    public bool AddSavedRecipe(int recipeId) =>
        throw new NotImplementedException("Part B: implement AddSavedRecipe.");

    public bool RemoveSavedRecipe(int recipeId) =>
        throw new NotImplementedException("Part B: implement RemoveSavedRecipe.");

    public bool IsRecipeSaved(int recipeId) =>
        throw new NotImplementedException("Part B: implement IsRecipeSaved.");

    public IReadOnlyList<int> GetSavedRecipes() =>
        throw new NotImplementedException("Part B: implement GetSavedRecipes.");
}
