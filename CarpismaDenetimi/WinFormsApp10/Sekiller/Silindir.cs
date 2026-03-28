using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp10.Sekiller
{
    public class Silindir : GeometicObjects
    {
        private int x;
        private int y;
        private int z;
        private int cap;
        private int derinlik; // Yükseklik (veya derinlik) olarak tanımlanmış

        public int X { get => x; set => x = value; }
        public int Y { get => y; set => y = value; }
        public int Z { get => z; set => z = value; }
        public int Cap { get => cap; set => cap = value; }
        public int Derinlik { get => derinlik; set => derinlik = value; }

        public Silindir()
        {
            Random random = new Random();
            X = random.Next(0, 200);
            Y = random.Next(0, 400);
            Z = random.Next(0, 200);
            Cap = random.Next(1, 200);
            Derinlik = random.Next(1, 200);
        }

        public Silindir(int x, int y, int cap, int derinlik)
        {
            X = x;
            Y = y;
            Cap = cap;
            Derinlik = derinlik;
        }

        public string VeriDondur()
        {
            return $"Tabanın merkez noktası Nokta (x,y,z) = ({X},{Y},{Z}) olan, Yarıçapı {Cap} olan ve derinliği (yüksekliği) {Derinlik} olan silindir";
        }

        public void SilindirCiz(Panel panel)
        {
            Graphics graphics = panel.CreateGraphics();
            Pen pen = new Pen(Color.Pink);

            // Tabanın çizimi
            graphics.DrawEllipse(pen, X - Cap / 2, Y - Cap / 2, Cap, Cap);
            // Üst yüzeyin çizimi
            graphics.DrawEllipse(pen, X - Cap / 2, Y - Cap / 2 + Derinlik, Cap, Cap);
            // Yan yüzeyin çizimi
            graphics.DrawLine(pen, X - Cap / 2, Y, X - Cap / 2, Y + Derinlik);
            graphics.DrawLine(pen, X + Cap / 2, Y, X + Cap / 2, Y + Derinlik);
            // Yüksekliğin çizimi
            graphics.DrawArc(pen, X - Cap / 2, Y + Derinlik - Cap / 2, Cap, Cap, 0, 180);
            graphics.DrawArc(pen, X - Cap / 2, Y + Derinlik - Cap / 2, Cap, Cap, 180, 180);
        }
    }
}
