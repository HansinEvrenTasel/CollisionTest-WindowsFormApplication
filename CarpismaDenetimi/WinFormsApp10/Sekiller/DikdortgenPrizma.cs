using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp10.Sekiller
{
    public class DikdortgenPrizma : GeometicObjects
    {
        private int x;
        private int y;
        private int z;
        private int genislik;
        private int yukseklik;
        private int derinlik;

        public int X { get => x; set => x = value; }
        public int Y { get => y; set => y = value; }
        public int Z { get => z; set => z = value; }
        public int Genislik { get => genislik; set => genislik = value; }
        public int Yukseklik { get => yukseklik; set => yukseklik = value; }
        public int Derinlik { get => derinlik; set => derinlik = value; }

        public DikdortgenPrizma()
        {
            Random random = new Random();
            X = random.Next(0, 200);
            Y = random.Next(0, 200);
            Z = random.Next(0, 200);
            Genislik = random.Next(50, 150);
            Yukseklik = random.Next(50, 150);
            Derinlik = random.Next(50, 150);
        }

        public DikdortgenPrizma(int x, int y, int z, int genislik, int yukseklik, int derinlik)
        {
            X = x;
            Y = y;
            Z = z;
            Genislik = genislik;
            Yukseklik = yukseklik;
            Derinlik = derinlik;
        }

        public string VeriDondur()
        {
            return $"Başlangıç noktası Nokta (x,y,z) = ({X},{Y},{Z}) olan, genişliği {genislik} ve yüksekliği {yukseklik} ve derinliği {derinlik} olan dikdörtgen prizması";
        }

        public void PrizmaCiz(Panel panel)
        {
            Graphics graphics = panel.CreateGraphics();
            Pen pen = new Pen(Color.DarkSlateGray);

            // Dikdörtgen prizmasının sol taraftan bakıldığında görünümü
            // Alt taban
            graphics.DrawRectangle(pen, X, Y, Genislik, Yukseklik);
            // Üst taban
            graphics.DrawRectangle(pen, X + Z, Y - Z, Genislik, Yukseklik);
            // Yan yüzler
            graphics.DrawLine(pen, X, Y, X + Z, Y - Z);
            graphics.DrawLine(pen, X + Genislik, Y, X + Genislik + Z, Y - Z);
            graphics.DrawLine(pen, X, Y + Yukseklik, X + Z, Y - Z + Yukseklik);
            graphics.DrawLine(pen, X + Genislik, Y + Yukseklik, X + Genislik + Z, Y - Z + Yukseklik);
        }
    }
}
