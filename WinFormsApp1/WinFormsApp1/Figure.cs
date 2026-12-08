using System.Drawing;
using System.Windows.Forms;

namespace FiguresLab
{
    public abstract class Figure
    {
        protected int x;          
        protected int y;          
        protected Form form; 

        protected Figure(Form form, int x, int y)
        {
            this.form = form;
            this.x = x;
            this.y = y;
        }

        public abstract void DrawBlack();
        public abstract void HideDrawingBackGround();

        public void MoveRight(int distance, int step = 5)
        {
            for (int moved = 0; moved < distance; moved += step)
            {
                DrawBlack();
                System.Threading.Thread.Sleep(100);
                HideDrawingBackGround();
                x += step;
            }
            //DrawBlack();
        }
    }
}
