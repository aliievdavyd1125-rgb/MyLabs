using System.Drawing;
using System.Windows.Forms;

namespace FiguresLab
{
    public class Rhomb : Figure
    {
        private int horDiagLen;
        private int vertDiagLen;

        public Rhomb(Form form, int x, int y, int horDiagLen, int vertDiagLen)
            : base(form, x, y)
        {
            this.horDiagLen = horDiagLen;
            this.vertDiagLen = vertDiagLen;
        }

        private Point[] GetVertices()
        {
            return new Point[]
            {
                new Point(x - horDiagLen / 2, y),   // ліва
                new Point(x, y - vertDiagLen / 2),  // верхня
                new Point(x + horDiagLen / 2, y),   // права
                new Point(x, y + vertDiagLen / 2)   // нижня
            };
        }

        public override void DrawBlack()
        {
            using (Graphics g = form.CreateGraphics())
            using (Pen pen = new Pen(Color.Black, 2))
            {
                g.DrawPolygon(pen, GetVertices());
            }
        }

        public override void HideDrawingBackGround()
        {
            using (Graphics g = form.CreateGraphics())
            using (Pen pen = new Pen(form.BackColor, 4))
            {
                g.DrawPolygon(pen, GetVertices());
            }
        }
    }
}
