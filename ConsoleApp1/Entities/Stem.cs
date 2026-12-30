using System;

namespace ConsoleApp1.Entities;

public sealed class Stem : Material
{
    public void StoreWater()
    {
        
    }
    public Vessel Vessel { get; set; } = new();
}
