using System;
using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Entities;

public sealed class Intestine : Material,IExpandable,IContractible
{
    public double Length { get; set; }
    public double SurfaceArea { get; set; }
    public void Absorb()
    {
        
    }
    public void Expand()
    {
        
    }
    public void Contract()
    {
        
    }
}
