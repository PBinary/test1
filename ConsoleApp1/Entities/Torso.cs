using System;

namespace ConsoleApp1.Entities;

public class Torso : Material
{
    public Chest Chest { get; set; } = new();
    public Abdomen Abdomen { get; set; } = new();
}
