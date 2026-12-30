using System;
using ConsoleApp1.Enums;

namespace ConsoleApp1.Entities;

public sealed class Student : Human
{
    public int NationalId { get; set; }
    public Teacher[]? Teachers { get; set; }
    public ClassRoom[]? ClassRooms { get; set; }
    public Lesson Lessons { get; set; }
    public void Study()
    {
        
    }
}
