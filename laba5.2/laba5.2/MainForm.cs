using System;
using System.Drawing;
using System.Windows.Forms;
using laba5._2.Tetris;
using laba5._2.Tetris.Factory;
using laba5._2.Drawing;
using laba5._2.Drawing;
using laba5._2.Tetris.Factory;
using laba5._2.Tetris;
using static System.Runtime.InteropServices.Marshalling.IIUnknownCacheStrategy;

namespace laba5._2
{
    public partial class MainForm : Form
    {
        private readonly RandomShapeFactory _factory = new RandomShapeFactory();
        private Shape _current;
        private readonly GridRenderer _renderer;
        private System.Windows.Forms.Timer _timer;

        private const int Rows = 20;
        private const int Cols = 12;
        private Color?[,] _field = new Color?[Cols, Rows];

        public MainForm()
        {
            InitializeComponent();
            _renderer = new GridRenderer(panelCanvas, cellSize: 24, cols: Cols, rows: Rows);

            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 500;
            _timer.Tick += (s, e) => Tick();
            _timer.Start();

            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
            SpawnShape();
        }

        private void SpawnShape()
        {
            _current = _factory.CreateShape();
            labelInfo.Text = $"{_current.Name} — {_current.Cells.Count} клеток";
            _renderer.DrawField(_field);
            _renderer.DrawShape(_current.Cells, _current.Color);
        }

        private void Tick()
        {
            if (CanMove(0, 1))
            {
                Move(0, 1);
            }
            else
            {
                FixShape();
                ClearLines();
                _renderer.DrawField(_field); 
                SpawnShape();
            }
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left:
                    if (CanMove(-1, 0)) Move(-1, 0);
                    break;
                case Keys.Right:
                    if (CanMove(1, 0)) Move(1, 0);
                    break;
                case Keys.Down:
                    if (CanMove(0, 1)) Move(0, 1);
                    break;
                case Keys.Up:
                    Rotate();
                    break;
            }
        }

        private void Move(int dx, int dy)
        {
            for (int i = 0; i < _current.Cells.Count; i++)
                _current.Cells[i] = new Cell(_current.Cells[i].X + dx, _current.Cells[i].Y + dy);

            _renderer.DrawField(_field);
            _renderer.DrawShape(_current.Cells, _current.Color);
        }

        private bool CanMove(int dx, int dy)
        {
            foreach (var c in _current.Cells)
            {
                int nx = c.X + dx;
                int ny = c.Y + dy;
                if (nx < 0 || nx >= Cols || ny < 0 || ny >= Rows) return false;
                if (_field[nx, ny].HasValue) return false; 
            }
            return true;
        }



        private void FixShape()
        {
            foreach (var c in _current.Cells)
            {
                if (c.Y >= 0 && c.Y < Rows && c.X >= 0 && c.X < Cols)
                    _field[c.X, c.Y] = _current.Color; 
            }
        }


        private void ClearLines()
        {
            for (int y = Rows - 1; y >= 0; y--)
            {
                bool full = true;
                for (int x = 0; x < Cols; x++)
                {
                    if (!_field[x, y].HasValue) { full = false; break; }
                }
                if (full)
                {
                    for (int yy = y; yy > 0; yy--)
                        for (int x = 0; x < Cols; x++)
                            _field[x, yy] = _field[x, yy - 1];
                    for (int x = 0; x < Cols; x++) _field[x, 0] = null;
                    y++;
                }
            }
        }



        private void Rotate()
        {
            var pivot = _current.Cells[0];
            var rotated = new System.Collections.Generic.List<Cell>();

            foreach (var c in _current.Cells)
            {
                int dx = c.X - pivot.X;
                int dy = c.Y - pivot.Y;
                rotated.Add(new Cell(pivot.X - dy, pivot.Y + dx));
            }

            foreach (var c in rotated)
            {
                if (c.X < 0 || c.X >= Cols || c.Y < 0 || c.Y >= Rows) return;
                if (_field[c.X, c.Y].HasValue) return;

            }

            _current.Cells.Clear();
            _current.Cells.AddRange(rotated);

            _renderer.DrawField(_field);
            _renderer.DrawShape(_current.Cells, _current.Color);
        }

    }
}
