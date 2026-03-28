using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp10.Sekiller
{
    public class Nokta : GeometicObjects
    {
        private int x;
        private int y;
        public int X { get => x;set => x = value;  }
        public int Y { get => y; set => y = value; }

        public Nokta() 
        {
            Random random = new Random();
            X = random.Next(0, 200);
            Y = random.Next(0, 400);

        }
        public Nokta(int x, int y)
        {
            X = x;
            Y = y;
        }

        public string VeriDondur()
        {
            return $"Koordinat düzleminde (x,y) = ({x},{y}) olan nokta";
        }

        public void NoktaCiz(Panel panel)
        {
            Graphics graphics = panel.CreateGraphics();
            Pen pen = new Pen(Color.Red);
            graphics.DrawEllipse(pen, X, Y, 1, 1);
        }

    }
}
