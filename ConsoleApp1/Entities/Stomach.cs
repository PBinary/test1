using System;
using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Entities;

public sealed class Stomach : Material,IExpandable,IContractible
{
    public double Capacity { get; set; }
    public double Acidity { get; set; }
    public void Digest()
    {
        
    }
    public void Expand()
    {
        
    }
    public void Contract()
    {
        
    }
}
