using System;

namespace ConsoleApp1.Entities;

public sealed class ClassRoom : Room
{
    public Board[]? Boards { get; set; }
    public Chair[]? Chairs { get; set; }
    public Student[]? Students { get; set; }
    public Teacher[]? Teachers { get; set; }

}
