using System;

namespace ConsoleApp1.Entities;

public sealed class Chest : Material
{
    public RibCage RibCage { get; set; } = new();
    public Lung Lung { get; set; } = new();
    public Heart Heart { get; set; } = new();
    public void Protect()
    {
        
    }
}
