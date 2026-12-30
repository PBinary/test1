using System;
using System.Drawing;
using ConsoleApp1.Enums;
namespace ConsoleApp1.Entities;

public abstract class Thing : IDisposable
{
    public DateTime BirthDate { get; set; }
    public double Volume { get; set; }
    public string? Id { get; set; }
    public double Mass { get; set; }
    public double Size { get; set; }

    public virtual void Dispose()
    {
        
    }
}