using System;
using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Entities;

public class School : Material,IOpenable
{
    public Door[] Doors { get; set; } = [];
    public Wall[] Walls { get; set; } = [];
    public Student[]? Students { get; set; } = [];
    public Teacher[]? Teachers { get; set; } = [];
    public ClassRoom[] ClassRooms { get; set; } = [];
    public TeachersRoom TeachersRoom { get; set; } = new();
    public Yard? Yard { get; set; }
    public void Open()
    {
        
    }
    public void Close()
    {
        
    }
}
