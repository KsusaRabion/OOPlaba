using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using laba5._2.Tetris;
using laba5._2.Tetris;

namespace laba5._2.Drawing
{
    public class GridRenderer
    {
        private readonly Panel _canvas;
        private readonly int _cellSize;
        private readonly int _cols;
        private readonly int _rows;

        public GridRenderer(Panel canvas, int cellSize, int cols, int rows)
        {
            _canvas = canvas;
            _cellSize = cellSize;
            _cols = cols;
            _rows = rows;
        }

        public void DrawField(Color?[,] field)
        {
            var g = _canvas.CreateGraphics();
            g.Clear(_canvas.BackColor);

            using var border = new Pen(Color.Black, 1);

            for (int x = 0; x < _cols; x++)
            {
                for (int y = 0; y < _rows; y++)
                {
                    if (field[x, y].HasValue)
                    {
                        int px = x * _cellSize;
                        int py = y * _cellSize;
                        using var fill = new SolidBrush(field[x, y].Value);
                        g.FillRectangle(fill, px + 1, py + 1, _cellSize - 2, _cellSize - 2);
                        g.DrawRectangle(border, px, py, _cellSize, _cellSize);
                    }
                }
            }
        }


        public void DrawShape(List<Cell> cells, Color color)
        {
            var g = _canvas.CreateGraphics();
            using var fill = new SolidBrush(color);
            using var border = new Pen(Color.DimGray, 1);

            foreach (var c in cells)
            {
                int px = c.X * _cellSize;
                int py = c.Y * _cellSize;
                g.FillRectangle(fill, px + 1, py + 1, _cellSize - 2, _cellSize - 2);
                g.DrawRectangle(border, px, py, _cellSize, _cellSize);
            }
        }
    }
}
