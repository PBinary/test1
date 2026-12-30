using System;

namespace ConsoleApp1.Entities;

public class Hair : Material
{
    public double Length { get; set; }
    public double Thickness { get; set; }
    public short HairCount { get; set; }
    public string? Mode { get; set; }
}
