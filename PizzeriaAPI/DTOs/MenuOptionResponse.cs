namespace PizzeriaAPI.DTOs;

public class MenuOptionResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public float Price { get; set; }
    public string Type { get; set; }

    public MenuOptionResponse(
        Guid id,
        string name,
        float price,
        string type)
    {
        Id = id;
        Name = name;
        Price = price;
        Type = type;
    }
}