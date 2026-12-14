using System.Collections.Generic;
using System.Linq;
namespace BusinessFramework.Models;

public class Menu
{
    private List<MenuOption> options;

    public Menu()
    {
        options = new List<MenuOption>();
    }

    public void AddOption(MenuOption option)
    {
        options.Add(option);
    }

    public void RemoveOption(string name)
    {
        MenuOption? option = options.FirstOrDefault(
            x => x.Name == name
        );

        if (option == null)
            throw new ArgumentException("Produsul nu exista.");

        options.Remove(option);
    }

    public MenuOption? FindOption(string name)
    {
        return options.FirstOrDefault(
            x => x.Name == name
        );
    }

    public IEnumerable<MenuOption> GetAllOptions()
    {
        return options;
    }
}