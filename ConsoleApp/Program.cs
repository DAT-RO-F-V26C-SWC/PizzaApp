// See https://aka.ms/new-console-template for more information
using PizzaLib.model;

Console.WriteLine("Hello, World!");


Pizza magaritha = new Pizza(3, "magaritha", 67.50);
Console.WriteLine(magaritha);
Pizza vesio = new Pizza(5, "vesio", 70);

Console.WriteLine("Menu :");
PizzaMenu menu = new PizzaMenu();
menu.Add(magaritha);
menu.Add(vesio);


Console.WriteLine(menu);

Console.WriteLine(" Ny menu");
foreach (Pizza pizza in menu.Pizzas)
{
    Console.WriteLine(pizza);
}