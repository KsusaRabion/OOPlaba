using System.Drawing;
using laba5._2.Tetris;
using System.Xml.Linq;
using laba5._2.Tetris;

namespace laba5._2.Tetris.NormalShapes
{
    public class OShape : Shape
    {
        public OShape()
        {
            Name = "O";
            Color = Color.Gold;
            Cells.AddRange(new[] { new Cell(5, 0), new Cell(6, 0), new Cell(5, 1), new Cell(6, 1) });
        }
    }
}
