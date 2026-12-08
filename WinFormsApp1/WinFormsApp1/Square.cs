using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;
using System.Windows.Forms;

namespace FiguresLab
{
    public class Square : Figure
    {
        private int sideLength;

        public Square(Form form,int x,int y,int sideLength):base(form,x,y)
        {
            this.sideLength = sideLength;
        }

        public override void DrawBlack()
        {
            using (Graphics g = form.CreateGraphics())
            using (Pen pen = new Pen(Color.Black, 2))
            {
                g.DrawRectangle(pen, x - sideLength / 2, y - sideLength / 2,
                                sideLength, sideLength);
            }
        }

        public override void HideDrawingBackGround()
        {
            using (Graphics g = form.CreateGraphics())
            using (Pen pen = new Pen(form.BackColor, 4))
            {
                g.DrawRectangle(pen, x - sideLength / 2, y - sideLength / 2,
                                sideLength, sideLength);
            }
        }
    }
}
