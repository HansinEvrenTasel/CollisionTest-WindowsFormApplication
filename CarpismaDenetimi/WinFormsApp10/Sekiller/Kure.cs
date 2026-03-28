using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp10.Sekiller
{
    public class Kure : GeometicObjects
    {
        private int x;
        private int y;
        private int z;
        private int cap;
        public int X { get => x; set => x = value; }
        public int Y { get => y; set => y = value; }
        public int Z { get => z; set => z = value; }
        public int Cap { get => cap; set => cap = value; }
        public Kure()
        {
            Random random = new Random();
            X = random.Next(0, 200);
            Y = random.Next(0, 400);
            Z = random.Next(0, 200);
            Cap = random.Next(1, 200);
        }
        public Kure(int x, int y, int z, int cap)
        {
            X = x;
            Y = y;
            Z = z;
            Cap = cap;
        }

        public string VeriDondur()
        {
            return $"Merkez noktası Nokta(x,y,z) = ({X},{Y},{Z}) olan ve yarıçapı {Cap} olan küre";
        }

        public void KureCiz(Panel panel)
        {
            Graphics graphics = panel.CreateGraphics();
            Pen pen = new Pen(Color.Red);
            graphics.DrawEllipse(pen, X, Y, cap, cap);
        }
    }
}
