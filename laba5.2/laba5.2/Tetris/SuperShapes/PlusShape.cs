using System.Drawing;
using laba5._2.Tetris;
using System.Xml.Linq;
using laba5._2.Tetris;

namespace laba5._2.Tetris.SuperShapes
{
    public class PlusShape : Shape
    {
        public PlusShape()
        {
            Name = "Плюс (5 клеток)";
            Color = Color.HotPink;
            Cells.AddRange(new[] {
                new Cell(6, 0),
                new Cell(5, 1), new Cell(6, 1), new Cell(7, 1),
                new Cell(6, 2)
            });
        }
    }
}
