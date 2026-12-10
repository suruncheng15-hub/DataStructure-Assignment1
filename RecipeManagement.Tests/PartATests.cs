using RecipeManagement.Core;

namespace RecipeManagement.Tests;

public sealed class PartATests
{
    private static Recipe Soup(int id = 1) => new()
    {
        Id = id,
        Title = "Tomato soup",
        Ingredients = new() { "2 tomatoes", "1 cup water" },
        Instructions = new() { "Chop tomatoes", "Simmer", "Serve" }
    };

    private static IRecipeManager CreateManager() =>
        new RecipeManager(new[] { Soup(), Soup(2), new Recipe { Id = 3, Title = "Empty recipe" } });

    [Fact]
    public void EmptyCatalogueStartsWithZeroCounts()
    {
        IRecipeManager manager = new RecipeManager(Array.Empty<Recipe>());
        Assert.Equal(0, manager.RecipeCount);
        Assert.Equal(0, manager.ShoppingItemCount);
        Assert.Equal(0, manager.CookingPlanCount);
        Assert.Equal(0, manager.RemovedRecipeCount);
        Assert.Equal(0, manager.PendingInstructionCount);
    }

    [Fact]
    public void ConstructorRejectsNullAndDuplicateIds()
    {
        Assert.Throws<ArgumentNullException>(() => new RecipeManager(null!));
        Assert.Throws<ArgumentException>(() => new RecipeManager(new[] { Soup(), Soup() }));
    }

    [Theory]
    [InlineData(0, "Soup")]
    [InlineData(-1, "Soup")]
    [InlineData(4, "")]
    [InlineData(4, "   ")]
    [InlineData(4, null)]
    public void InvalidRecipeIsRejected(int id, string? title)
    {
        var recipe = new Recipe { Id = id, Title = title! };
        Assert.Throws<ArgumentException>(() => new RecipeManager(new[] { recipe }));
        var manager = CreateManager();
        Assert.False(manager.AddRecipe(recipe));
        Assert.Equal(3, manager.RecipeCount);
    }

    [Fact]
    public void CatalogueAddsFindsAndRemovesRecipe()
    {
        var manager = CreateManager();
        var recipe = Soup(4);
        Assert.True(manager.AddRecipe(recipe));
        Assert.Equal(4, manager.RecipeCount);
        Assert.Same(recipe, manager.FindRecipe(4));
        Assert.True(manager.RemoveRecipe(4));
        Assert.Null(manager.FindRecipe(4));
        Assert.Equal(3, manager.RecipeCount);
    }

    [Fact]
    public void DuplicateAndNullAddLeaveCatalogueUnchanged()
    {
        var manager = CreateManager();
        var original = manager.FindRecipe(1);
        Assert.False(manager.AddRecipe(new Recipe { Id = 1, Title = "Replacement" }));
        Assert.Throws<ArgumentNullException>(() => manager.AddRecipe(null!));
        Assert.Same(original, manager.FindRecipe(1));
        Assert.Equal(3, manager.RecipeCount);
    }

    [Fact]
    public void ShoppingListPreservesStringsOrderAndDuplicates()
    {
        var manager = CreateManager();
        Assert.Equal(2, manager.AddIngredientsToShoppingList(1));
        Assert.Equal(2, manager.AddIngredientsToShoppingList(2));
        Assert.Equal(new[] { "2 tomatoes", "1 cup water", "2 tomatoes", "1 cup water" }, manager.GetShoppingList());
        Assert.Equal(4, manager.ShoppingItemCount);
        Assert.Equal(0, manager.AddIngredientsToShoppingList(3));
        Assert.Equal(4, manager.ShoppingItemCount);
        manager.ClearShoppingList();
        manager.ClearShoppingList();
        Assert.Empty(manager.GetShoppingList());
        Assert.Equal(0, manager.ShoppingItemCount);
        Assert.Equal(2, manager.FindRecipe(1)!.Ingredients.Count);
    }

    [Fact]
    public void ReturnedShoppingListCannotModifyInternalList()
    {
        var manager = CreateManager();
        manager.AddIngredientsToShoppingList(1);
        var items = manager.GetShoppingList();
        if (items is IList<string> editable && !editable.IsReadOnly)
        {
            editable.Clear();
        }
        Assert.Equal(new[] { "2 tomatoes", "1 cup water" }, manager.GetShoppingList());
    }
}
