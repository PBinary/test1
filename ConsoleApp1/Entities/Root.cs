using System;

namespace ConsoleApp1.Entities;

public sealed class Root : Material
{
    public double Depth { get; set; }
    public Vessel Vessel { get; set; } = new();
    public double Length { get; set; }
}
