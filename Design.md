# Part B Design Explanation

## 1. Saved Recipe Collection
I selected a `HashSet<int>` for the saved/favourite recipe feature. This collection is highly suitable because it naturally prevents duplicates (the `Add` method returns `false` if the item already exists) and provides O(1) average time complexity for membership checks (`Contains`). It also supports efficient removal (`Remove`).

## 2. Integration
The new Part B features reuse the existing Part A `RecipeManager` and its internal `Dictionary<int, Recipe>` catalogue. The search methods (`SearchByTitle` and `SearchByIngredient`) use LINQ to query the `Values` of this dictionary. The saved recipe feature only accepts IDs that already exist in the dictionary, ensuring data integrity.

## 3. Basic Complexity
| Operation | Structure | Expected complexity | Reason |
| :--- | :--- | :--- | :--- |
| Lookup recipe by ID | Dictionary | Average O(1) | Hash-based key lookup. |
| Traverse cooking plan | LinkedList | O(n) | Each planned recipe may need to be visited. |
| Complete next instruction | Queue | O(1) | The item at the front is removed. |
| LINQ title/ingredient search | Recipe collection | O(n) | Each recipe may need to be inspected. |
| Check whether a recipe is saved | HashSet | Average O(1) | Hash-based lookup allows constant time membership checks. |