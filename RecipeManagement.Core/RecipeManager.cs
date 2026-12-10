using System;
using System.Collections.Generic;
using System.Linq; // 引入 Linq

namespace RecipeManagement.Core;

/// <summary>
/// Implement this class using the five Part A collections as private fields:
/// Dictionary&lt;int, Recipe&gt;, List&lt;string&gt;, LinkedList&lt;int&gt;,
/// Stack&lt;int&gt; and Queue&lt;string&gt;.
/// </summary>
public sealed class RecipeManager : IRecipeManager
{    
    // 声明五种数据结构
    private readonly Dictionary<int, Recipe> _recipes;
    private readonly List<string> _shoppingList = new();
    private readonly LinkedList<int> _cookingPlan = new();
    private readonly Stack<int> _removedRecipes = new();
    private readonly Queue<string> _instructions = new();

    // Part B：你自选的集合，用于存储收藏的食谱 ID
    private readonly HashSet<int> _savedRecipes = new(); 

    public RecipeManager(IEnumerable<Recipe> recipes)
    {
        _recipes = new Dictionary<int, Recipe>();
        if (recipes != null)
        {
            foreach (var recipe in recipes)
            {
                if (!_recipes.ContainsKey(recipe.Id))
                {
                    _recipes.Add(recipe.Id, recipe);
                }
            }
        }
    }

    // ================= 第一部分：字典与列表 =================
    public int RecipeCount => _recipes.Count;
    public int ShoppingItemCount => _shoppingList.Count;
    public int CookingPlanCount => _cookingPlan.Count;
    public int PendingInstructionCount => _instructions.Count;
    public int RemovedRecipeCount => _removedRecipes.Count;

    public bool AddRecipe(Recipe recipe)
    {
        if (_recipes.ContainsKey(recipe.Id)) return false;
        _recipes.Add(recipe.Id, recipe);
        return true;
    }

    public Recipe? FindRecipe(int recipeId)
    {
        if (_recipes.TryGetValue(recipeId, out Recipe? recipe)) return recipe;
        return null;
    }

    public bool RemoveRecipe(int recipeId) => _recipes.Remove(recipeId);

    public int AddIngredientsToShoppingList(int recipeId)
    {
        var recipe = FindRecipe(recipeId);
        if (recipe == null) return 0;

        _shoppingList.AddRange(recipe.Ingredients);
        return recipe.Ingredients.Count; 
    }

    public IReadOnlyList<string> GetShoppingList() => _shoppingList;

    public void ClearShoppingList() => _shoppingList.Clear();

    // ================= 第二部分：LinkedList, Stack, Queue =================
    public bool AddRecipeToCookingPlan(int recipeId)
    {
        if (!_recipes.ContainsKey(recipeId)) return false;
        if (_cookingPlan.Contains(recipeId)) return false; 

        _cookingPlan.AddLast(recipeId); 
        return true;
    }

    public bool RemoveRecipeFromCookingPlan(int recipeId)
    {
        if (!_cookingPlan.Contains(recipeId)) return false;

        _cookingPlan.Remove(recipeId); 
        _removedRecipes.Push(recipeId); 
        return true;
    }

    public bool RestoreLastRemovedRecipe()
    {
        if (_removedRecipes.Count == 0) return false;

        int recipeId = _removedRecipes.Pop(); 
        _cookingPlan.AddLast(recipeId);       
        return true;
    }

    public int? PeekLastRemovedRecipe()
    {
        if (_removedRecipes.Count == 0) return null;
        return _removedRecipes.Peek();
    }

    public IReadOnlyList<int> GetCookingPlan() => _cookingPlan.ToList();

    public bool StartCooking(int recipeId)
    {
        var recipe = FindRecipe(recipeId);
        if (recipe == null) return false;

        _instructions.Clear(); 
        foreach (var instruction in recipe.Instructions)
        {
            _instructions.Enqueue(instruction);
        }
        return true;
    }

    public string? PeekNextInstruction()
    {
        if (_instructions.Count == 0) return null;
        return _instructions.Peek();
    }

    public string? CompleteNextInstruction()
    {
        if (_instructions.Count == 0) return null;
        return _instructions.Dequeue(); 
    }

    // ================= Part B：LINQ 搜索与收藏 =================
    public IReadOnlyList<Recipe> SearchByTitle(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText)) return _recipes.Values.ToList();

        return _recipes.Values
            .Where(r => r.Title != null && r.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public IReadOnlyList<Recipe> SearchByIngredient(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText)) return _recipes.Values.ToList();

        return _recipes.Values
            .Where(r => r.Ingredients != null && r.Ingredients.Any(i => i != null && i.Contains(searchText, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    public IReadOnlyList<Recipe> GetHighestProteinRecipes(int count)
    {
        if (count <= 0) return new List<Recipe>();

        // 注意这里：蛋白质在 Nutrition.ProteinG 里面！
        return _recipes.Values
            .Where(r => r.Nutrition != null && r.Nutrition.ProteinG.HasValue) 
            .OrderByDescending(r => r.Nutrition.ProteinG.Value)
            .Take(count)
            .ToList();
    }

    public bool AddSavedRecipe(int recipeId)
    {
        if (!_recipes.ContainsKey(recipeId)) return false;
        return _savedRecipes.Add(recipeId); 
    }

    public bool RemoveSavedRecipe(int recipeId) => _savedRecipes.Remove(recipeId);
    public bool IsRecipeSaved(int recipeId) => _savedRecipes.Contains(recipeId);
    public IReadOnlyList<int> GetSavedRecipes() => _savedRecipes.ToList();
}