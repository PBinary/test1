using System;

namespace ConsoleApp1.Entities;

public class Room : Material
{
    public Wall[] Walls { get; set; } = [];
    public Floor Floor { get; set; } = new();
    public Ceiling Cieling { get; set; } = new();
    public Door Door { get; set; } = new();
    public Window? Window { get; set; }
}
