using System;
using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Entities;

public sealed class Knee : Material,IExpandable,IContractible
{
    public double Flexibility { get; set; }
    public double RangeOfMotion { get; set; }
    public void Expand()
    {
        
    }
    public void Contract()
    {
        
    }
}
