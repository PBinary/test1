using System;
using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Entities;

public class Door : Material,IOpenable
{
    public DoorHandle? DoorHandle { get; set; }
    public void Open()
    {
        
    }
    public void Close()
    {
        
    }
}
