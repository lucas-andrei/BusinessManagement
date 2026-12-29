namespace PizzeriaAPI.DTOs;

public class CreateBeverageRequest
{
    public string Name { get; set; } = string.Empty;
    public float Price { get; set; }
    public int InitialQuantity { get; set; }
}