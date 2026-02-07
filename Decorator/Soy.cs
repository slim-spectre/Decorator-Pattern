namespace ConsoleApp19;

public class Soy : CondimentDecorator
{
    public Soy(Beverage beverage)
    {
        this.beverage = beverage;
    }

    public override string GetDescription() => beverage.GetDescription() + ",Soy";
    public override double Cost() => beverage.Cost() + 0.2;
}