namespace ConsoleApp19;

public class Whip : CondimentDecorator
{
    public Whip(Beverage beverage)
    {
        this.beverage = beverage;
    }
    public override string GetDescription() => beverage.GetDescription() + ",Whip";
    public override double Cost() => beverage.Cost() + 0.1;
}