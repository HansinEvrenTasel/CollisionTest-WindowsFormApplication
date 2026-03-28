using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp10.Sekiller
{
    public class Dikdortgen : GeometicObjects
    {
        private int x;
        private int y;
        private int genislik;
        private int yukseklik;
        public int X { get => x; set => x = value; }
        public int Y { get => y; set => y = value; }
        public int Genislik { get => genislik; set => genislik = value; }
        public int Yukseklik { get => yukseklik; set => yukseklik = value; }

        public Dikdortgen()
        {
            Random random = new Random();
            X = random.Next(0, 200);
            Y = random.Next(0, 400);
            Genislik = random.Next(1,200);
            Yukseklik = random.Next(1, 200);

        }
        public Dikdortgen(int x, int y, int genislik, int yukseklik)
        {
            X = x;
            Y = y;
            Genislik = genislik;
            Yukseklik=yukseklik;  
        }

        public string VeriDondur()
        {
            return $"Başlangıç noktası Nokta (x,y) = ({X},{Y}) olan, genişliği {genislik} ve yüksekliği {yukseklik} olan dikdörtgen";
        }

        public void DikdortgenCiz(Panel panel)
        {
            Graphics graphics = panel.CreateGraphics();
            Pen pen = new Pen(Color.DarkGray);
            graphics.DrawRectangle(pen, X, Y + 50, genislik, yukseklik);
        }
    }
}
