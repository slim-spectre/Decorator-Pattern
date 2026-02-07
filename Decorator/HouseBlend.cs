namespace ConsoleApp19;

public class HouseBlend : Beverage
{
    public HouseBlend()
    {
        description = "House Blend Coffee";
    }

    public override double Cost() => 1.55;
}