using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using RecipeManagement.Core; // 引入你的核心类

namespace RecipeManagement.Tests; // 注意这里必须和你的项目命名空间一致

public class RecipeManagerTests
{
    // ================= Part B 必考测试 =================

    [Fact]
    public void SearchByTitle_ShouldReturnMatches_CaseInsensitive()
    {
        var manager = new RecipeManager(new List<Recipe>
        {
            new Recipe { Id = 1, Title = "Apple Pie" },
            new Recipe { Id = 2, Title = "Banana Bread" }
        });

        var result = manager.SearchByTitle("apple"); // 故意用小写
        Assert.Single(result);
        Assert.Equal(1, result[0].Id);
    }

    [Fact]
    public void SearchByIngredient_ShouldFindRecipes_AndNotDuplicate()
    {
        var manager = new RecipeManager(new List<Recipe>
        {
            new Recipe { Id = 1, Title = "Pancakes", Ingredients = new List<string> { "Flour", "Egg", "Milk" } },
            new Recipe { Id = 2, Title = "Omelette", Ingredients = new List<string> { "Egg", "Cheese" } }
        });

        var result = manager.SearchByIngredient("egg");
        Assert.Equal(2, result.Count); 
        Assert.Equal(1, result.Count(r => r.Id == 1));
        Assert.Equal(1, result.Count(r => r.Id == 2));
    }

    [Fact]
    public void GetHighestProteinRecipes_ShouldSortAndIgnoreNulls()
    {
        var manager = new RecipeManager(new List<Recipe>
        {
            new Recipe { Id = 1, Title = "Chicken", Nutrition = new NutritionInfo { ProteinG = 30.0 } },
            new Recipe { Id = 2, Title = "Beef", Nutrition = new NutritionInfo { ProteinG = 40.0 } },
            new Recipe { Id = 3, Title = "Water", Nutrition = null } // 缺失营养数据
        });

        var result = manager.GetHighestProteinRecipes(2);
        
        Assert.Equal(2, result.Count);
        Assert.Equal(2, result[0].Id); 
        Assert.Equal(1, result[1].Id); 
    }

    [Fact]
    public void SavedRecipes_ShouldAddPreventDuplicatesRemoveAndCheck()
    {
        var manager = new RecipeManager(new List<Recipe>
        {
            new Recipe { Id = 1, Title = "Test Recipe" }
        });

        Assert.False(manager.AddSavedRecipe(999));
        Assert.True(manager.AddSavedRecipe(1));
        Assert.False(manager.AddSavedRecipe(1));

        Assert.True(manager.IsRecipeSaved(1));
        Assert.Single(manager.GetSavedRecipes());

        Assert.True(manager.RemoveSavedRecipe(1));
        Assert.False(manager.IsRecipeSaved(1));
    }

    [Fact]
    public void IntegratedWorkflow_ShouldLoadSearchAndSave()
    {
        var manager = new RecipeManager(new List<Recipe>
        {
            new Recipe { Id = 1, Title = "Apple", Ingredients = new List<string>{"Fruit"}, Nutrition = new NutritionInfo { ProteinG = 1.0 } }
        });

        var searchResults = manager.SearchByTitle("apple");
        Assert.NotEmpty(searchResults);

        var topProtein = manager.GetHighestProteinRecipes(1);
        Assert.NotEmpty(topProtein);

        Assert.True(manager.AddSavedRecipe(searchResults[0].Id));
        Assert.True(manager.IsRecipeSaved(1));
    }
}