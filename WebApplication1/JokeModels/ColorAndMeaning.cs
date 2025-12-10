using System;
using System.Collections.Generic;

namespace WebApplication1.JokeModels;

public partial class ColorAndMeaning
{
    public int ColorId { get; set; }

    public string Color { get; set; } = null!;

    public string Culture { get; set; } = null!;

    public string Meaning { get; set; } = null!;

    public bool IsPositive { get; set; }
}
