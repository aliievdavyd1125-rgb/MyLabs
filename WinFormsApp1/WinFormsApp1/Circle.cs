using System.Drawing;
using System.Windows.Forms;

namespace FiguresLab
{
    public class Circle : Figure
    {
        private int radius;

        public Circle(Form form, int x, int y, int radius) : base(form, x, y)
        {
            this.radius = radius;
        }

        public override void DrawBlack()
        {
            using (Graphics g = form.CreateGraphics())
            using (Pen pen = new Pen(Color.Black, 2))
            {
                g.DrawEllipse(pen, x - radius, y - radius, 2 * radius, 2 * radius);
            }
        }

        public override void HideDrawingBackGround()
        {
            using (Graphics g = form.CreateGraphics())
            using (Pen pen = new Pen(form.BackColor, 4)) 
            {
                g.DrawEllipse(pen, x - radius, y - radius, 2 * radius, 2 * radius);
            }
        }
    }
}