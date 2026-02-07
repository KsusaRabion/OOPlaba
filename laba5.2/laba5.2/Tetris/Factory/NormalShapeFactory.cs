using System;
using System.Collections.Generic;
using laba5._2.Tetris.Factory;
using laba5._2.Tetris.NormalShapes;
using laba5._2.Tetris;
using laba5._2.Tetris;
using laba5._2.Tetris.NormalShapes;

namespace laba5._2.Tetris.Factory
{
    public class NormalShapeFactory : ShapeFactory
    {
        private readonly Random _rng = new Random();
        private readonly List<Func<Shape>> _shapes = new List<Func<Shape>>
        {
            () => new IShape(),
            () => new OShape(),
            () => new TShape(),
            () => new SShape(),
            () => new ZShape(),
            () => new JShape(),
            () => new LShape()
        };

        public override Shape CreateShape()
        {
            var i = _rng.Next(_shapes.Count);
            return _shapes[i]();
        }
    }
}
