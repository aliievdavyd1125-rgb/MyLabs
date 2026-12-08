using FiguresLab;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        async private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            Figure f = new Circle(this, 50, 50, 30);

            await Task.Run(() => f.MoveRight(800));
            button1.Enabled = true;
        }

        async private void button2_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;

            Figure f = new Square(this, 50, 150, 60);
            await Task.Run(() => f.MoveRight(800));
            button2.Enabled = true;
        }

        async private void button3_Click(object sender, EventArgs e)
        {
            button3.Enabled = false;

            Figure f = new Rhomb(this, 50, 240, 80, 50);
            await Task.Run(() => f.MoveRight(800));
            button3.Enabled = true;
        }
    }
}
