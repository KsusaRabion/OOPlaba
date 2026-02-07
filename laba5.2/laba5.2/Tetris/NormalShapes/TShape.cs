using System.Drawing;
using laba5._2.Tetris;
using System.Xml.Linq;
using laba5._2.Tetris;

namespace laba5._2.Tetris.NormalShapes
{
    public class TShape : Shape
    {
        public TShape()
        {
            Name = "T";
            Color = Color.MediumOrchid;
            Cells.AddRange(new[] { new Cell(5, 0), new Cell(4, 1), new Cell(5, 1), new Cell(6, 1) });
        }
    }
}
