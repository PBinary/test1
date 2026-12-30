using System;

namespace ConsoleApp1.Entities;

public sealed class Body : Material
{
    public Head Head { get; set; } = new();
    public Arm LeftArm { get; set; } = new();
    public Arm RightArm { get; set; } = new();
    public Leg LeftLeg { get; set; } = new();
    public Leg RightLeg { get; set; } = new();
    public Torso Torso { get; set; } = new();
}
