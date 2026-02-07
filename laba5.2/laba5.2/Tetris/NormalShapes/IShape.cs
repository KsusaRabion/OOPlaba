using System.Drawing;
using laba5._2.Tetris;
using System.Xml.Linq;
using laba5._2.Tetris;

namespace laba5._2.Tetris.NormalShapes
{
    public class IShape : Shape
    {
        public IShape()
        {
            Name = "I";
            Color = Color.DeepSkyBlue;
            Cells.AddRange(new[] { new Cell(4, 0), new Cell(5, 0), new Cell(6, 0), new Cell(7, 0) });
        }
    }
}
