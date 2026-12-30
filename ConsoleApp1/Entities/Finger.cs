using System;

namespace ConsoleApp1.Entities;

public sealed class Finger : Material
{
    public Nail Nail { get; set; } = new();
    public double Length { get; set; }
    public double Radius { get; set; }
}
