using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircleLabratory1.Round
{
    class TBall : TDiskF
    {   
        protected double z;

        public TBall() : base()
        {
            z = 10;
        }

        public TBall(double radius, double x, double y, double z)
            : base(radius, x, y)
        {   
            this.z = z;
        }

        public TBall(TBall other) : base(other)
        {
            z = other.z;
        }

        public bool Contains(double pointX, double pointY, double pointZ)
        {
            double deltaX = pointX - x;
            double deltaY = pointY - y;
            double deltaZ = pointZ - z;

            double distanceSquared = deltaX * deltaX + deltaY * deltaY + deltaZ * deltaZ;

            return distanceSquared <= radius * radius;
        }

        public override void Input()
        {
            base.Input();

            Console.Write("Введіть Z центра: ");
            z = double.Parse(Console.ReadLine());
        }

        public (double x, double y, double z, double radius) Output()
        {
            return (x, y, z, radius);
        }

        public override double Count_S()
        {
            const double pi = Math.PI;
            return 4 * pi * (radius * radius);
        }

        public double Count_V()
        {
            const double pi = Math.PI;
            return 4.0 / 3.0 * pi * Math.Pow(radius, 3);
        }

        public override string ToString()
        {
            return $"Координати кулі (x:{x}, y:{y}, z:{z}), радіус:{radius}";
        }

        public static TBall operator *(TBall ball, double c)
        {
            return new TBall(ball.radius * c, ball.x, ball.y, ball.z);
        }

        public static TBall operator *(double c, TBall ball)
        {
            return new TBall(ball.radius * c, ball.x, ball.y, ball.z);
        }


    }


}
