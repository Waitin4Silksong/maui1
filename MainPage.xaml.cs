using PizzaConstructor.Models;

namespace PizzaConstructor;

public partial class MainPage : ContentPage
{
    public List<Ingredient> Ingredients { get; set; }
    public List<Ingredient> SelectedIngredients { get; set; } = new();
    public Command<Ingredient> SelectCommand { get; set; }
    public Command<Ingredient> RemoveCommand { get; set; }

    public MainPage()
    {
        InitializeComponent();

        Ingredients = new List<Ingredient>
        {
            new Ingredient { Name = "Сир", Image = "cheese.jpg", Price = 25 },
            new Ingredient { Name = "Ковбаса", Image = "sausage.jpg", Price = 30 },
            new Ingredient { Name = "Помідори", Image = "tomato.jpg", Price = 20 },
            new Ingredient { Name = "Оливки", Image = "olives.jpg", Price = 15 },
            new Ingredient { Name = "Гриби", Image = "mushroom.jpg", Price = 20 }
        };

        SelectCommand = new Command<Ingredient>(SelectIngredient);
        RemoveCommand = new Command<Ingredient>(RemoveIngredient);
        BindingContext = this;

        SelectedView.ItemsSource = SelectedIngredients;
    }

    void SelectIngredient(Ingredient ingredient)
    {
        if (!SelectedIngredients.Contains(ingredient))
        {
            ingredient.IsSelected = true;
            SelectedIngredients.Add(ingredient);
            SelectedView.ItemsSource = null;
            SelectedView.ItemsSource = SelectedIngredients;
        }
    }

    void RemoveIngredient(Ingredient ingredient)
    {
        ingredient.IsSelected = false;
        SelectedIngredients.Remove(ingredient);
        SelectedView.ItemsSource = null;
        SelectedView.ItemsSource = SelectedIngredients;
    }

    async void ViewReciept(object sender, EventArgs e)
    {
        string size = SizePicker.SelectedItem.ToString();
        await Navigation.PushAsync(new RecieptPage(SelectedIngredients, size));
    }
}
