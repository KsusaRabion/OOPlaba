using System.Collections.Generic;
using System.Drawing;
using laba5._2.Tetris;

namespace laba5._2.Tetris
{
    public abstract class Shape
    {
        public string Name { get; protected set; } = "Shape";
        public Color Color { get; protected set; } = Color.SteelBlue;

        public List<Cell> Cells { get; set; } = new List<Cell>();
    }
}
