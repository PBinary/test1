using System;
using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Entities;

public class Yard : Material,IOpenable
{
    public BasketballCourt? BasketBallCourt { get; set; }
    public FootballPitch? FootBallPitch { get; set; }
    public double Length { get; set; }
    public double Width { get; set; }
    public void Open()
    {
        
    }
    public void Close()
    {
        
    }
}
