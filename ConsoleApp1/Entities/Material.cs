using System;
using ConsoleApp1.Interfaces;
using ConsoleApp1.Enums;
namespace ConsoleApp1.Entities;

public class Material : Thing
{
    public Color Colors { get; set; }
    public string? Type { get; set; }
    public bool Visible { get; set; }
    public Shape ApproximateShape { get; set; }
}
