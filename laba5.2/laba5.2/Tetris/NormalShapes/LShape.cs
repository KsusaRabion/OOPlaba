using System.Drawing;
using laba5._2.Tetris;
using System.Xml.Linq;
using laba5._2.Tetris;
namespace laba5._2.Tetris.NormalShapes
{
    public class LShape : Shape
    {
        public LShape()
        {
            Name = "L";
            Color = Color.Orange;
            Cells.AddRange(new[] { new Cell(7, 0), new Cell(5, 1), new Cell(6, 1), new Cell(7, 1) });
        }
    }
}
