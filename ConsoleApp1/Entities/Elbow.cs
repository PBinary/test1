using System;
using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Entities;

public sealed class Elbow : Material,IExpandable,IContractible
{
    public double Stability { get; set; }
    public void Expand()
    {
        
    }
    public void Contract()
    {
        
    }
}
