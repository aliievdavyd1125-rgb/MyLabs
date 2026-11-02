using CircleLabratory1.Round;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircleLabratory1
{
    class TDiskF : TDisk
    {
        public TDiskF():base(){ }
        public TDiskF(double radius, double x, double y):base(radius, x, y)
        { }

        public TDiskF(TDiskF other) : base(other)
        {
            
        }    

        public override bool Equals(object obj)
        {
            if(obj == null || GetType() != obj.GetType()) return false;

            TDiskF other = (TDiskF)obj;

            return this.x == other.x &&
                   this.y == other.y &&
                   this.radius == other.radius;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(x,y,radius);
        }
    }
}
