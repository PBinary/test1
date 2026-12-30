using System;

namespace ConsoleApp1.Entities;

public sealed class Skull : Material
{
    public int BoneCount { get; set; }
    public string? Structure { get; set; }
    public void Protect()
    {
        
    }
}
