using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp10.Sekiller
{
    public class Cember : GeometicObjects
    {
        private int x;
        private int y;
        private int cap;
        public int X { get => x; set => x = value; }
        public int Y { get => y; set => y = value; }
        public int Cap { get => cap; set => cap = value; }
        public Cember()
        {
            Random random = new Random();
            X = random.Next(0, 150);
            Y = random.Next(0, 200);
            Cap = random.Next(1, 200);
        }
        public Cember(int x, int y, int cap)
        {
            X = x;
            Y = y;
            Cap = cap;
        }
        public string  VeriDondur()
        {
            return $"Yarıçapı {Cap} olan, merkez noktası Nokta (x,y) = ({X},{Y}) olan cember";
        }
         
        public void CemberCiz(Panel panel)
        {
            Graphics graphics = panel.CreateGraphics();
            Pen pen = new Pen(Color.Black);
            graphics.DrawEllipse(pen, X, Y, Cap, Cap);
        }

    }
}
