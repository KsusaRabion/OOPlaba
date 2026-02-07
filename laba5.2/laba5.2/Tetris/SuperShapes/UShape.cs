using System.Drawing;
using laba5._2.Tetris;
using System.Xml.Linq;
using laba5._2.Tetris;

namespace laba5._2.Tetris.SuperShapes
{
    public class UShape : Shape
    {
        public UShape()
        {
            Name = "U (6 клеток)";
            Color = Color.SaddleBrown;
            Cells.AddRange(new[] {
                new Cell(5, 0), new Cell(7, 0),
                new Cell(5, 1), new Cell(6, 1), new Cell(7, 1),
                new Cell(6, 2)
            });
        }
    }
}
