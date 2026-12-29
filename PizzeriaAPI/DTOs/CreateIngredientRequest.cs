namespace PizzeriaAPI.DTOs;

public class CreateIngredientRequest
{
    public string Name { get; set; } = string.Empty;
    public int InitialQuantity { get; set; }
}