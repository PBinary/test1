using System;

namespace ConsoleApp1.Entities;

public sealed class Eye : Material
{
    public Pupil Pupil { get; set; } = new();
    public Sclera Sclera { get; set; } = new();
    public EyeLash EyeLash { get; set; } = new();
}
