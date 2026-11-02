using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircleLabratory1.Round
{
    internal class TballF:TBall
    {
        public TballF() : base()
        {
            
        }

        public TballF(double radius, double x, double y, double z)
            : base(radius, x, y,z)
        {

        }
        
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;

            TballF other = (TballF)obj;

            return this.x == other.x &&
                   this.y == other.y &&
                   this.z == other.z &&
                   this.radius == other.radius;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(x, y, z,radius);
        }
    }
}
