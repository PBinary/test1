using System;
using ConsoleApp1.Interfaces;
namespace ConsoleApp1.Entities;
public class Plant : Material,ILife
{
    public string? PlantType { get; set; }
    public Leaf[] Leaves { get; set; } =[];
    public Stem Stem { get; set; } = new();
    public void Breath()
    {
        
    }
}