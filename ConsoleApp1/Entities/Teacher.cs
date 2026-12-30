using System;
using ConsoleApp1.Enums;
namespace ConsoleApp1.Entities;

public sealed class Teacher : Human
{
    public int NationalId { get; set; }
    public Stick? Stick { get; set; }
    public Hose? Hose { get; set; }
    public Lesson? LessonsToTeach { get; set; }
    public ClassRoom[]? ClassRooms { get; set; }
    public Student[]? Students { get; set; }
    public void Teach()
    {
        
    }
    public void Thrash()
    {
        
    }
}
