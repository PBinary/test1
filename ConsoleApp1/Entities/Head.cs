using System;

namespace ConsoleApp1.Entities;

public sealed class Head : Material
{
    #region External
    public Eye LeftEye { get; set; } = new();
    public Eye RightEye { get; set; } = new();
    public Nose Nose { get; set; } = new();
    public Mouth Mouth { get; set; } = new();
    public EyeBrow EyeBrow { get; set; } = new();
    #endregion
    #region Internal
    public Brain Brain { get; set; } = new();
    public BrainStem BrainStem { get; set; } = new();
    public Skull Skull { get; set; } = new();
    #endregion
}
