using ConsoleApp19;

Beverage myBev = new Soy(
    new Soy(
        new Whip(
            new Espresso())));

Console.WriteLine(myBev.GetDescription());
Console.WriteLine(myBev.Cost());