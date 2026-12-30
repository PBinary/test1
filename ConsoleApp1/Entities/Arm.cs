using System;
using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Entities;

public sealed class Arm : Material,IExpandable,IContractible
{
    public Hand Hand { get; set; } = new();
    public Elbow Elbow { get; set; } = new();
    public void Expand()
    {
        
    }
    public void Contract()
    {
        
    }
}
