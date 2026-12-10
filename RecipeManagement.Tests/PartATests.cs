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
    public void MissingRecipeOperationsLeaveStateUnchanged()
    {
        var manager = CreateManager();
        Assert.Null(manager.FindRecipe(99));
        Assert.False(manager.RemoveRecipe(99));
        Assert.Equal(0, manager.AddIngredientsToShoppingList(99));
        Assert.False(manager.AddRecipeToCookingPlan(99));
        Assert.False(manager.StartCooking(99));
        Assert.Equal(3, manager.RecipeCount);
        Assert.Equal(0, manager.ShoppingItemCount);
        Assert.Equal(0, manager.CookingPlanCount);
        Assert.Equal(0, manager.PendingInstructionCount);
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

    [Fact]
    public void PlanPreservesAppendOrderAndRejectsDuplicates()
    {
        var manager = CreateManager();
        Assert.True(manager.AddRecipeToCookingPlan(2));
        Assert.True(manager.AddRecipeToCookingPlan(1));
        Assert.False(manager.AddRecipeToCookingPlan(2));
        Assert.Equal(new[] { 2, 1 }, manager.GetCookingPlan());
        Assert.Equal(2, manager.CookingPlanCount);
    }

    [Fact]
    public void ReturnedPlanCannotModifyInternalPlan()
    {
        var manager = CreateManager();
        manager.AddRecipeToCookingPlan(1);
        var plan = manager.GetCookingPlan();
        if (plan is IList<int> editable && !editable.IsReadOnly)
        {
            editable.Clear();
        }
        Assert.Equal(new[] { 1 }, manager.GetCookingPlan());
    }

    [Fact]
    public void PlannedRecipeCannotBeDeletedFromCatalogue()
    {
        var manager = CreateManager();
        manager.AddRecipeToCookingPlan(1);
        Assert.False(manager.RemoveRecipe(1));
        Assert.NotNull(manager.FindRecipe(1));
        Assert.True(manager.RemoveRecipeFromCookingPlan(1));
        Assert.True(manager.RemoveRecipe(1));
    }

    [Fact]
    public void RemoveMiddleRecipeKeepsRemainingPlanOrder()
    {
        var manager = CreateManager();
        manager.AddRecipeToCookingPlan(1);
        manager.AddRecipeToCookingPlan(2);
        manager.AddRecipeToCookingPlan(3);
        Assert.True(manager.RemoveRecipeFromCookingPlan(2));
        Assert.Equal(new[] { 1, 3 }, manager.GetCookingPlan());
        Assert.Equal(2, manager.CookingPlanCount);
        Assert.Equal(2, manager.PeekLastRemovedRecipe());
    }

    [Fact]
    public void FailedPlanRemovalDoesNotChangeHistory()
    {
        var manager = CreateManager();
        manager.AddRecipeToCookingPlan(1);
        manager.RemoveRecipeFromCookingPlan(1);
        Assert.False(manager.RemoveRecipeFromCookingPlan(1));
        Assert.False(manager.RemoveRecipeFromCookingPlan(99));
        Assert.Equal(1, manager.RemovedRecipeCount);
        Assert.Equal(1, manager.PeekLastRemovedRecipe());
    }

    [Fact]
    public void HistoryRestoresInReverseOrderAtEndOfPlan()
    {
        var manager = CreateManager();
        manager.AddRecipeToCookingPlan(1);
        manager.AddRecipeToCookingPlan(2);
        manager.AddRecipeToCookingPlan(3);
        manager.RemoveRecipeFromCookingPlan(1);
        manager.RemoveRecipeFromCookingPlan(2);
        Assert.Equal(2, manager.PeekLastRemovedRecipe());
        Assert.Equal(2, manager.PeekLastRemovedRecipe());
        Assert.Equal(2, manager.RemovedRecipeCount);
        Assert.True(manager.RestoreLastRemovedRecipe());
        Assert.Equal(new[] { 3, 2 }, manager.GetCookingPlan());
        Assert.Equal(1, manager.RemovedRecipeCount);
        Assert.True(manager.RestoreLastRemovedRecipe());
        Assert.Equal(new[] { 3, 2, 1 }, manager.GetCookingPlan());
        Assert.Equal(0, manager.RemovedRecipeCount);
        Assert.Null(manager.PeekLastRemovedRecipe());
        Assert.False(manager.RestoreLastRemovedRecipe());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FailedRestoreStillPopsHistory(bool deleteRecipe)
    {
        var manager = CreateManager();
        manager.AddRecipeToCookingPlan(1);
        manager.RemoveRecipeFromCookingPlan(1);
        if (deleteRecipe)
        {
            manager.RemoveRecipe(1);
        }
        else
        {
            manager.AddRecipeToCookingPlan(1);
        }
        Assert.False(manager.RestoreLastRemovedRecipe());
        Assert.Equal(0, manager.RemovedRecipeCount);
        Assert.Equal(deleteRecipe ? 0 : 1, manager.CookingPlanCount);
    }

    [Fact]
    public void EmptyHistoryAndQueueAreSafe()
    {
        var manager = CreateManager();
        Assert.Null(manager.PeekLastRemovedRecipe());
        Assert.False(manager.RestoreLastRemovedRecipe());
        Assert.Null(manager.PeekNextInstruction());
        Assert.Null(manager.CompleteNextInstruction());
        Assert.Equal(0, manager.RemovedRecipeCount);
        Assert.Equal(0, manager.PendingInstructionCount);
    }

    [Fact]
    public void QueuePeeksWithoutRemovingAndCompletesOneStepAtATime()
    {
        var manager = CreateManager();
        Assert.True(manager.StartCooking(1));
        Assert.Equal("Chop tomatoes", manager.PeekNextInstruction());
        Assert.Equal("Chop tomatoes", manager.PeekNextInstruction());
        Assert.Equal(3, manager.PendingInstructionCount);
        Assert.Equal("Chop tomatoes", manager.CompleteNextInstruction());
        Assert.Equal(2, manager.PendingInstructionCount);
        Assert.Equal("Simmer", manager.CompleteNextInstruction());
        Assert.Equal(1, manager.PendingInstructionCount);
        Assert.Equal("Serve", manager.CompleteNextInstruction());
        Assert.Equal(0, manager.PendingInstructionCount);
        Assert.Null(manager.CompleteNextInstruction());
        Assert.Null(manager.PeekNextInstruction());
        Assert.Equal(3, manager.FindRecipe(1)!.Instructions.Count);
    }

    [Fact]
    public void StartingAnotherRecipeReplacesPendingInstructions()
    {
        var manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 4, Title = "Toast", Instructions = new() { "Toast bread" } });
        manager.StartCooking(1);
        manager.CompleteNextInstruction();
        Assert.True(manager.StartCooking(4));
        Assert.Equal(1, manager.PendingInstructionCount);
        Assert.Equal("Toast bread", manager.CompleteNextInstruction());
        Assert.Null(manager.CompleteNextInstruction());
    }

    [Theory]
    [InlineData(3)]
    [InlineData(99)]
    public void InvalidCookingSessionPreservesCurrentQueue(int id)
    {
        var manager = CreateManager();
        manager.StartCooking(1);
        manager.CompleteNextInstruction();
        Assert.False(manager.StartCooking(id));
        Assert.Equal(2, manager.PendingInstructionCount);
        Assert.Equal("Simmer", manager.PeekNextInstruction());
    }

    [Fact]
    public void RecipeCanMoveThroughShoppingPlanningAndCooking()
    {
        IRecipeManager manager = new RecipeManager(Array.Empty<Recipe>());
        Assert.True(manager.AddRecipe(Soup()));
        Assert.Equal(2, manager.AddIngredientsToShoppingList(1));
        Assert.True(manager.AddRecipeToCookingPlan(1));
        Assert.False(manager.RemoveRecipe(1));
        Assert.True(manager.RemoveRecipeFromCookingPlan(1));
        Assert.True(manager.RestoreLastRemovedRecipe());
        Assert.True(manager.StartCooking(manager.GetCookingPlan()[0]));
        Assert.Equal("Chop tomatoes", manager.CompleteNextInstruction());
        Assert.Equal("Simmer", manager.CompleteNextInstruction());
        Assert.Equal("Serve", manager.CompleteNextInstruction());
        Assert.Null(manager.CompleteNextInstruction());
        Assert.Equal(2, manager.ShoppingItemCount);
        Assert.Equal(new[] { 1 }, manager.GetCookingPlan());
        Assert.Equal(0, manager.RemovedRecipeCount);
    }
}
