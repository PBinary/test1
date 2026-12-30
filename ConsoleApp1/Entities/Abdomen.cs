using System;

namespace ConsoleApp1.Entities;

public sealed class Abdomen : Material
{
    public Stomach Stomach { get; set; } = new();
    public Liver Liver { get; set; } = new();
    public Intestine LargeIntestine { get; set; } = new();
    public Intestine IntestineSmall { get; set; } = new();

}
