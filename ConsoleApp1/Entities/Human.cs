using System;
using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Entities;

public class Human : Animal,ILikeable,IExitable
{
    public string? Name { get; set; }
    public void Like()
    {
        
    }
    public void Hate()
    {
        
    }
    public void Enter()
    {
        
    }
    public void Exit()
    {
        
    }
}
