using System.Collections.Generic;
using RecipeManagement.Core;

namespace RecipeManagement.Tests;

/// <summary>
/// Example tests from the assignment specification. Add your own tests as you work.
/// </summary>
public sealed class RecipeManagerTests
{
    [Fact]
    public void Constructor_BuildsRecipeDictionary()
    {
        var manager = CreateManager();
        Assert.Equal(2, manager.RecipeCount);
        Assert.Equal("Recipe A", manager.FindRecipe(10)?.Title);
    }

    [Fact]
    public void InstructionsAreCompletedInFileOrder()
    {
        var manager = CreateManager();
        Assert.True(manager.StartCooking(10));
        Assert.Equal("First step", manager.PeekNextInstruction());
        Assert.Equal("First step", manager.CompleteNextInstruction());
        Assert.Equal("Second step", manager.PeekNextInstruction());
    }

    [Fact]
public void AddRecipe_DuplicateId_ReturnsFalse()
{
    var manager = CreateManager();
    var duplicateRecipe = new Recipe { Id = 10, Title = "Duplicate Recipe" };
    
    // 尝试添加一个已经存在的 ID (10)，应该返回 false
    bool result = manager.AddRecipe(duplicateRecipe);
    
    Assert.False(result);
    Assert.Equal(2, manager.RecipeCount); // 数量还是 2，没有被加进去
}

// 2. 测试字典：查找不存在的 ID 返回 null
[Fact]
public void FindRecipe_MissingId_ReturnsNull()
{
    var manager = CreateManager();
    
    var result = manager.FindRecipe(999); // 999 不存在
    
    Assert.Null(result);
}

// 3. 测试 LinkedList：烹饪计划不允许添加重复食谱
[Fact]
public void AddRecipeToCookingPlan_Duplicate_ReturnsFalse()
{
    var manager = CreateManager();
    
    Assert.True(manager.AddRecipeToCookingPlan(10)); // 第一次加成功
    bool result = manager.AddRecipeToCookingPlan(10); // 第二次加同一个 ID
    
    Assert.False(result);
    Assert.Equal(1, manager.CookingPlanCount); // 计划里依然只有 1 个
}

// 4. 测试 Stack 和 Queue：空的安全性
[Fact]
public void EmptyStackAndQueue_ReturnSafeValues()
{
    var manager = CreateManager();
    
    // 空的 Stack 尝试 Peek 和 Restore
    Assert.Null(manager.PeekLastRemovedRecipe());
    Assert.False(manager.RestoreLastRemovedRecipe());
    
    // 空的 Queue 尝试 Peek 和 Complete
    Assert.Null(manager.PeekNextInstruction());
    Assert.Null(manager.CompleteNextInstruction());
}

// 5. 组件交互测试（购物清单与食谱交互）
[Fact]
public void AddIngredientsToShoppingList_ValidRecipe_AddsToList()
{
    var manager = CreateManager();
    
    // 把 ID 为 10 的食谱（它有一个配料 "1 apple"）加入购物清单
    int addedCount = manager.AddIngredientsToShoppingList(10);
    
    Assert.Equal(1, addedCount);
    Assert.Equal(1, manager.ShoppingItemCount);
    Assert.Contains("1 apple", manager.GetShoppingList());
}
    private static RecipeManager CreateManager()
    {
        return new RecipeManager(new[]
        {
            new Recipe
            {
                Id = 10,
                Title = "Recipe A",
                Ingredients = new() { "1 apple" },
                Instructions = new() { "First step", "Second step" }
            },
            new Recipe
            {
                Id = 20,
                Title = "Recipe B"
            }
        });
    }
}
