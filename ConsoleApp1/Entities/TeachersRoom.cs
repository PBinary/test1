using System;

namespace ConsoleApp1.Entities;

public sealed class TeachersRoom : Room
{
    public Chair[] Chairs { get; set; } = [];
    public Teacher[]? Teachers { get; set; }
}
