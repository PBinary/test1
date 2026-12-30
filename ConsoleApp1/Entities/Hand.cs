using System;
using System.Xml.Serialization;
using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Entities;

public sealed class Hand : Material,IOpenable
{
    public Finger Finger { get; set; } = new();
    public Palm Palm { get; set; } = new();
    public void PickUp()
    {
        
    }
    public void Open()
    {
        
    }
    public void Close()
    {
        
    }
}
