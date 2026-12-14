namespace BusinessFramework.Models;

public class Menu
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; }

    private List<Guid> options;

    public Menu(string name)
    {
        Name = name;
        options = new List<Guid>();
    }

    public void AddOption(Guid optionId)
    {
        if (options.Contains(optionId))
            throw new ArgumentException("Produsul exista deja in meniu.");

        options.Add(optionId);
    }

    public void RemoveOption(Guid optionId)
    {
        if (!options.Remove(optionId))
            throw new ArgumentException("Produsul nu exista in meniu.");
    }

    public IEnumerable<Guid> GetAllOptions()
    {
        return options;
    }
}