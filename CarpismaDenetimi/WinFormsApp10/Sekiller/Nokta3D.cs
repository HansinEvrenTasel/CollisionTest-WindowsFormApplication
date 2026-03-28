using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp10.Sekiller
{
   public class Nokta3D : GeometicObjects
   {
        private int x;
        private int y;
        private int z;
        public int X { get => x; set => x = value; }
        public int Y { get => y; set => y = value; }
        public int Z { get => z; set => z = value; }

        public Nokta3D()
        {
            Random random = new Random();
            X = random.Next(0, 200);
            Y = random.Next(0, 400);
            Z = random.Next(0, 200);
        }
        public Nokta3D(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public string VeriDondur()
        {
            return $"Koordinat düzleminde (x,y,z) = ({x},{y},{z}) olan nokta";

        }

        public void NoktaCiz(Panel panel)
        {
            Graphics graphics = panel.CreateGraphics();
            Pen pen = new Pen(Color.Green);
            graphics.DrawRectangle(pen, X, Y, 1, 1);
        }
    }
}
