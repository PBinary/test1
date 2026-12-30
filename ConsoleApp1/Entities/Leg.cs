using System;

namespace ConsoleApp1.Entities;

public sealed class Leg : Material
{
    public Knee Knee { get; set; } = new();
    public Foot Foot { get; set; } = new();
    public double Length { get; set; }
    public void Walk()
    {
        
    }
}