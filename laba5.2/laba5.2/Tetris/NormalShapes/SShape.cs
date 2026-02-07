using System.Drawing;
using laba5._2.Tetris;
using System.Xml.Linq;
using laba5._2.Tetris;

namespace laba5._2.Tetris.NormalShapes
{
    public class SShape : Shape
    {
        public SShape()
        {
            Name = "S";
            Color = Color.LimeGreen;
            Cells.AddRange(new[] { new Cell(6, 0), new Cell(7, 0), new Cell(5, 1), new Cell(6, 1) });
        }
    }
}
