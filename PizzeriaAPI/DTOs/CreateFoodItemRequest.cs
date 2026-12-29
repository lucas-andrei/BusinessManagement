namespace PizzeriaAPI.DTOs;

public class CreateFoodItemRequest
{
    public string Name { get; set; } = string.Empty;
    public float Price { get; set; }
    public List<RecipeIngredientRequest> Ingredients { get; set; } = new();
}

public class RecipeIngredientRequest
{
    public string IngredientName { get; set; } = string.Empty;
    public int Quantity { get; set; }
}