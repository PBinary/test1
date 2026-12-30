using System;
using ConsoleApp1.Entities;
using ConsoleApp1.Interfaces;
namespace ConsoleApp1.Entities;

public abstract class Animal : Material,ILife
{
    public Body Body { get; set; } = new();
    public void Breath()
    {
        
    }
}
