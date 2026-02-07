using System.Drawing;
using laba5._2.Tetris;
using System.Xml.Linq;
using laba5._2.Tetris;

namespace laba5._2.Tetris.SuperShapes
{
    public class PentaLineShape : Shape
    {
        public PentaLineShape()
        {
            Name = "Пента-линия (5 клеток)";
            Color = Color.MediumTurquoise;
            Cells.AddRange(new[] {
                new Cell(3, 0), new Cell(4, 0), new Cell(5, 0), new Cell(6, 0), new Cell(7, 0)
            });
        }
    }
}
