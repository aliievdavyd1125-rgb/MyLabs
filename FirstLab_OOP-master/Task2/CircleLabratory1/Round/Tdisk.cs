using System;

namespace CircleLabratory1.Round
{
    internal class TDisk
    {
        protected double radius;
        protected double x, y;


        public TDisk()
        {
            radius = 15;
            x = 10;
            y = 15;
        }

        public TDisk(double radius, double x, double y)
        {   
            if (Check(radius))
            {
                this.radius = radius;
                this.x = x;
                this.y = y;
            }           
        }

        public TDisk(TDisk other)
        {
            radius = other.radius;
            x = other.x;
            y = other.y;
        }

        public bool Contains(double pointX, double pointY)
        {
            double deltaX = pointX - x;
            double deltaY = pointY - y;

            return deltaX * deltaX + deltaY * deltaY <= radius * radius;
        }

        public virtual void Input()
        {
            Console.Write("Введіть радіус: ");
            double test_radius = double.Parse(Console.ReadLine());

            if (Check(test_radius))
            {   
                radius = test_radius;

                Console.Write("Введіть X центра: ");
                x = double.Parse(Console.ReadLine());

                Console.Write("Введіть Y центра: ");
                y = double.Parse(Console.ReadLine());
            }

            else
            {
                Console.WriteLine("Введіть додатній раідус");
            }
        }


        public bool Check(double test_radius)
        {
            if (test_radius > 0)
            {
                return true;
            }

            return false;            
        }

        public (double x, double y, double radius) Output()
        {
            return (x, y, radius);
        }

        public virtual double Count_S()
        {
            const double pi = Math.PI;
            return pi * (radius * radius);
        }

        public override string ToString()
        {
            return $"Координати кола (x:{x}, y:{y}), радіус:{radius}";
        }

        public static TDisk operator *(TDisk disk, double c)
        {
            return new TDisk(disk.radius * c, disk.x, disk.y);
        }

        public static TDisk operator *(double c, TDisk disk)
        {
            return new TDisk(disk.radius * c, disk.x, disk.y);
        }
    }  
}
