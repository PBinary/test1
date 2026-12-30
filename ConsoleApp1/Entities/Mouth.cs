using System;
using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Entities;

public sealed class Mouth : Material,IOpenable
{
    public Lip UpperLip { get; set; } = new();
    public Lip LowerLip { get; set; } = new();
    public Tooth[] Teeth { get; set; } = [];
    public void Eat()
    {
        
    }
    public void Drink()
    {
        
    }
    public void Speak()
    {
        
    }
    public void Smile()
    {
        
    }
    public void Open()
    {
        
    }
    public void Close()
    {
        
    }
}
