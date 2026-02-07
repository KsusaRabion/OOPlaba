using System;
using System.Collections.Generic;
using laba5._2.Tetris.Factory;
using laba5._2.Tetris.SuperShapes;
using laba5._2.Tetris;
using laba5._2.Tetris;
using laba5._2.Tetris.SuperShapes;

namespace laba5._2.Tetris.Factory
{
    public class SuperShapeFactory : ShapeFactory
    {
        private readonly Random _rng = new Random();
        private readonly List<Func<Shape>> _shapes = new List<Func<Shape>>
        {
            () => new PentaLineShape(),
            () => new PlusShape(),
            () => new UShape()
        };

        public override Shape CreateShape()
        {
            var i = _rng.Next(_shapes.Count);
            return _shapes[i]();
        }
    }
}
