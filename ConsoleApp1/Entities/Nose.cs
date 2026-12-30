using System;
namespace ConsoleApp1.Entities;

public sealed class Nose : Material
{
    public Nostril LeftNostril { get; set; } = new();
    public Nostril RightNostril { get; set; } = new();
    public double CongestionLevel { get; set; }
    public void Breathe()
    {
        
    }
    public void Smell()
    {
        
    }
    public void Sneeze()
    {
        
    }
}
