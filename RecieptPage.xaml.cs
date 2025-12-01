using PizzaConstructor.Models;

namespace PizzaConstructor;

public partial class RecieptPage : ContentPage
{
    static int orderCounter = 1;

    public RecieptPage(List<Ingredient> selected, string size)
    {
        InitializeComponent();
        
        RecieptView.ItemsSource = selected;
        double basePrice = selected.Sum(i => i.Price);

        double sizeMultiplier = size.Contains("40") ? 1.5 : 1.0;
        double total = basePrice * sizeMultiplier;

        OrderNumberLabel.Text = $"Номер замовлення: #{orderCounter++}";
        SizeLabel.Text = $"Розмір піци: {size}";
        TotalLabel.Text = $"Загальна сума: {total} грн";
        
        DateTime orderTime = DateTime.Now;
        TimeLabel.Text = $"Час оформлення: {orderTime:dd.MM.yyyy HH:mm}";
        
        DateTime deliveryTime = orderTime.AddMinutes(25);
        DeliveryTimeLabel.Text = $"Буде доставлено о: {deliveryTime:HH:mm}";
        
        DateTime extensionTime = orderTime.AddHours(1);
        DeliveryTimeLabel.Text = $"To: {extensionTime:dd.MM.yyyy HH:mm}";
    }

    async void Back_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}