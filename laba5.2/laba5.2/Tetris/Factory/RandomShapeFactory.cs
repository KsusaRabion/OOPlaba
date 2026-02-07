using System;
using laba5._2.Tetris.Factory;
using laba5._2.Tetris;
using laba5._2.Tetris;

namespace laba5._2.Tetris.Factory
{
    public class RandomShapeFactory : ShapeFactory
    {
        private readonly NormalShapeFactory _normal = new NormalShapeFactory();
        private readonly SuperShapeFactory _super = new SuperShapeFactory();
        private readonly Random _rng = new Random();
        public int SuperChancePercent { get; set; } = 20;

        public override Shape CreateShape()
        {
            var roll = _rng.Next(100);
            return roll < SuperChancePercent ? _super.CreateShape() : _normal.CreateShape();
        }
    }
}
