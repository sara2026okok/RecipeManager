using System;
using System.Collections.Generic;
using System.Linq; // 引入 Linq，用于最后返回列表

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
        return recipe.Ingredients.Count; // 若是数组报错，改成 .Length
    }

    public IReadOnlyList<string> GetShoppingList() => _shoppingList;

    public void ClearShoppingList() => _shoppingList.Clear();


    // ================= 第二部分：LinkedList, Stack, Queue =================

    public bool AddRecipeToCookingPlan(int recipeId)
    {
        // 只有食谱字典里存在这个 ID，才能加入计划
        if (!_recipes.ContainsKey(recipeId)) return false;
        
        // 同一个食谱 ID 只能出现一次
        if (_cookingPlan.Contains(recipeId)) return false; 

        _cookingPlan.AddLast(recipeId); // 添加到末尾
        return true;
    }

    public bool RemoveRecipeFromCookingPlan(int recipeId)
    {
        // 如果计划里没有，直接返回 false
        if (!_cookingPlan.Contains(recipeId)) return false;

        _cookingPlan.Remove(recipeId); // 从计划中移除
        _removedRecipes.Push(recipeId); // 成功移除后，压入历史记录栈中
        return true;
    }

    public bool RestoreLastRemovedRecipe()
    {
        // 如果历史栈为空，无法恢复
        if (_removedRecipes.Count == 0) return false;

        int recipeId = _removedRecipes.Pop(); // 弹出最近移除的
        _cookingPlan.AddLast(recipeId);       // 重新加到计划末尾
        return true;
    }

    public int? PeekLastRemovedRecipe()
    {
        // 栈为空时安全返回 null
        if (_removedRecipes.Count == 0) return null;
        return _removedRecipes.Peek();
    }

    public IReadOnlyList<int> GetCookingPlan()
    {
        return _cookingPlan.ToList(); // 使用 Linq 的 ToList 转成只读列表返回
    }

    public bool StartCooking(int recipeId)
    {
        // 找到对应食谱
        var recipe = FindRecipe(recipeId);
        if (recipe == null) return false;

        _instructions.Clear(); // 开始新烹饪前，清空旧队列

        // 把食谱的指令挨个排入队列
        foreach (var instruction in recipe.Instructions)
        {
            _instructions.Enqueue(instruction);
        }
        return true;
    }

    public string? PeekNextInstruction()
    {
        // 队列为空时安全返回 null
        if (_instructions.Count == 0) return null;
        return _instructions.Peek();
    }

    public string? CompleteNextInstruction()
    {
        // 队列为空时安全返回 null
        if (_instructions.Count == 0) return null;
        return _instructions.Dequeue(); // 出队（即完成该指令）
    }


    // ================= Part B (不用改) =================
    public IReadOnlyList<Recipe> SearchByTitle(string searchText) => throw new NotImplementedException();
    public IReadOnlyList<Recipe> SearchByIngredient(string searchText) => throw new NotImplementedException();
    public IReadOnlyList<Recipe> GetHighestProteinRecipes(int count) => throw new NotImplementedException();
    public bool AddSavedRecipe(int recipeId) => throw new NotImplementedException();
    public bool RemoveSavedRecipe(int recipeId) => throw new NotImplementedException();
    public bool IsRecipeSaved(int recipeId) => throw new NotImplementedException();
    public IReadOnlyList<int> GetSavedRecipes() => throw new NotImplementedException();
}