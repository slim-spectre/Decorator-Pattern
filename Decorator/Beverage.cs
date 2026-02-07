namespace ConsoleApp19;

public abstract class Beverage
{
    protected string description = "Unknown beverage";
    public virtual string GetDescription() => description;
    public abstract double Cost();
}