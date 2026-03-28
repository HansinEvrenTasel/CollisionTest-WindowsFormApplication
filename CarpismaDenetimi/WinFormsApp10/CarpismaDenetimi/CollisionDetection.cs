using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp10.Sekiller;

namespace WinFormsApp10.CarpısmaDenetimi
{
    public static class CollisionDetection
    {
        public static bool NoktaDikdortgen(Nokta nokta, Dikdortgen dikdortgen)
        {
            // Noktanın dikdörtgenin içinde olup olmadığını kontrol eder
            if (nokta.X >= dikdortgen.X && nokta.X <= dikdortgen.X + dikdortgen.Genislik &&
                nokta.Y >= dikdortgen.Y && nokta.Y <= dikdortgen.Y + dikdortgen.Yukseklik)
            {
                return true;
            }

            return false;
        }

        public static bool NoktaCember(Nokta nokta, Cember cember)
        {
            // Noktanın çemberin merkezine olan uzaklığını hesapla
            double uzaklikKare = Math.Pow((nokta.X - cember.X), 2) + Math.Pow((nokta.Y - cember.Y), 2);

            // Eğer noktan çemberin içindeyse true
            if (uzaklikKare <= Math.Pow(cember.Cap, 2))
            {
                return true;
            }

            return false;
        }


        public static bool DikdortgenDikdortgen (Dikdortgen dikdortgen1, Dikdortgen dikdortgen2)
        {
            // Her iki dikdörtgenin merkezini bulsun
            Nokta merkez1 = new Nokta();
            Nokta merkez2 = new Nokta();
            merkez1 .X = dikdortgen1.X+ dikdortgen1.Genislik / 2;
            merkez1.Y = dikdortgen1.Y + dikdortgen1.Yukseklik / 2;

            // Her iki dikdörtgenin merkezleri arasındaki x mesafesi, her iki dikdörtgenin yüksekliğinin yarısından küçük veya eşitse ve
            // Her iki dikdörtgenin merkezleri arasındaki y mesafesi, her iki dikdörtgenin genişliğinin yarısından küçük veya eşitse, 
            // dikdörtgenler birbirine temas ediyor demektir.
            merkez2.X = dikdortgen2.X + dikdortgen2.Genislik / 2;
            merkez2.Y = dikdortgen2.Y + dikdortgen2.Yukseklik / 2;

            if((merkez1.X-merkez2.X)<=(dikdortgen1.Yukseklik/2+dikdortgen2.Yukseklik/2) && (merkez1.Y - merkez2.Y) <= (dikdortgen1.Genislik / 2 + dikdortgen2.Genislik / 2))
            {
                return true;
            }

            return false;
        }

        public static bool DikdortgenCember(Dikdortgen dikdortgen, Cember cember)
        {
            // Dikdörtgenin merkezindeki noktayı bulur
            double dx = Math.Max(dikdortgen.X, Math.Min(cember.X, dikdortgen.X + dikdortgen.Genislik)) - cember.X;
            double dy = Math.Max(dikdortgen.Y, Math.Min(cember.Y, dikdortgen.Y + dikdortgen.Yukseklik)) - cember.Y;

            // Eğer çember dikdörtgenin içindeki noktaya temas ediyorsa, çarpışma var demektir
            if ((dx * dx + dy * dy) <= (cember.Cap * cember.Cap))
            {
                return true;
            }

            return false;
        }


        public static bool CemberCember(Cember cember1,Cember cember2) 
        {
            // İki çemberin merkezleri arasındaki mesafeyi bulsun
            double dx = cember1.X - cember2.X;
            double dy = cember1.Y - cember2.Y;
            // Eğer iki çemberin merkezleri arasındaki mesafe, çemberlerin yarıçaplarının toplamından küçük veya eşitse,
            // çemberler birbirine temas ediyor veya iç içe geçmiş demektir.
            if ((dx * dx + dy * dy) <= (cember1.Cap + cember2.Cap) * (cember1.Cap + cember2.Cap))
            {
                return true;
            }


            return false;
        }

        public static bool NoktaKure (Nokta3D nokta, Kure kure)
        {
            // Eğer nokta, kürenin x, y ve z koordinatlarına aynı anda kürenin yarıçapı kadar yakınsa,
            // nokta küre içerisindedir.
            if ((nokta.X <= kure.X + kure.Cap) 
             && (nokta.X <= kure.X - kure.Cap)
             && (nokta.Y <= kure.Y + kure.Cap)
             && (nokta.Y <= kure.Y - kure.Cap)
             && (nokta.Z <= kure.Z + kure.Cap)
             && (nokta.Z <= kure.Z - kure.Cap))
            
            { 
                return true;
            }


            return false;
        }
        
        public static bool NoktaDikdortgenPrizma(Nokta3D nokta, DikdortgenPrizma prizma)
        {
            // Eğer nokta, dikdörtgen prizmanın x, y ve z koordinatlarına aynı anda belirlenen sınırlar içinde ise,
            // nokta dikdörtgen prizmanın içindedir.
            if ((nokta.X <= prizma.X + prizma.Genislik)
             && (nokta.X <= prizma.X - prizma.Genislik)
             && (nokta.Y <= prizma.Y + prizma.Yukseklik)
             && (nokta.Y <= prizma.Y - prizma.Yukseklik)
             && (nokta.Z <= prizma.Z + prizma.Derinlik)
             && (nokta.Z <= prizma.Z - prizma.Derinlik))
            
            { 
                return true;
            }


            return false;
        }

        public static bool NoktaSilindir(Nokta3D nokta, Silindir silindir)
        {
            // Eğer nokta, silindirin x, y ve z koordinatlarına aynı anda belirlenen sınırlar içinde ise,
            // nokta silindirin içindedir.
            if ((nokta.X <= silindir.X + silindir.Cap)
             && (nokta.X <= silindir.X - silindir.Cap)
             && (nokta.Y <= silindir.Y + silindir.Derinlik/2)
             && (nokta.Y <= silindir.Y - silindir.Derinlik/2)
             && (nokta.Z <= silindir.Z + silindir.Cap)
             && (nokta.Z <= silindir.Z - silindir.Cap))

            {
                return true;
            }


            return false;
        }

        public static bool SilindirSilindir(Silindir silindir1, Silindir silindir2)
        {
            // İki silindirin merkezi arasındaki uzaklıkları hesaplar
            double distance = Math.Sqrt(Math.Pow((silindir2.X - silindir1.X), 2) + Math.Pow((silindir2.Y - silindir1.Y), 2));
            // Merkezler arasındaki mesafe yarıçapların toplamından küçük veya eşitse ve Z koordinatları çakışırsa
            if (distance <= silindir1.Cap + silindir2.Cap &&
                (silindir1.Z <= silindir2.Z + silindir2.Derinlik && silindir1.Z + silindir1.Derinlik >= silindir2.Z))
            {
                return true;
            }
            return false;

        }


        public static bool KureKure(Kure kure1, Kure kure2)
        {
            // İki kürenin merkezleri arasındaki uzaklıkları hesaplar
            double dx = kure1.X - kure2.X;
            double dy = kure1.Y - kure2.Y;
            double dz = kure1.Z - kure2.Z;

            // Eğer iki kürenin merkezleri arasındaki mesafe, kürelerin yarıçaplarının toplamından küçük veya eşitse,
            // küreler birbirine temas ediyor veya iç içe geçmiş demektir.
            if ((dx * dx + dy * dy) <= (kure1.Cap + kure2.Cap) * (kure1.Cap + kure2.Cap))
            {
                return true;
            }
           

            return false;
        }

        public static bool KureSilindir(Kure kure, Silindir silindir)
        {
            // Küre ile silindirin merkezleri arasındaki uzaklığı hesaplar
            double uzaklık = (double)Math.Sqrt(Math.Pow(kure.X - silindir.X, 2) + Math.Pow(kure.Y - silindir.Y, 2));

            // Eğer küre ile silindirin merkezleri arasındaki mesafe, kürenin yarıçapı ile silindirin yarıçapının toplamından küçük veya eşitse,
            // ve kürenin z koordinatı silindirin z koordinatı ile silindirin derinliği arasında ise,
            // küre silindire temas ediyor demektir.
            if (uzaklık <= silindir.Cap + kure.Cap && kure.Z >= silindir.Z && kure.Z <= silindir.Z + silindir.Derinlik)
            {
                return true;
            }

            return false;
        }

        public static bool KureYuzey(Kure kure, Yuzey yuzey)
        {
            // Yüzeyin kenarlarının dışında kalan en yakın X, Y ve Z koordinatlarını hesaplar
            double closestX = Math.Max(yuzey.X, Math.Min(yuzey.X, yuzey.X + yuzey.Genislik));
            double closestY = Math.Max(yuzey.Y, Math.Min(yuzey.Y, yuzey.Y + yuzey.Yukseklik));
            double closestZ = Math.Max(yuzey.Z, Math.Min(yuzey.Z, yuzey.Z + yuzey.Derinlik));

            // Küre merkezinin en yakın X, Y ve Z koordinatlarına olan uzaklığını hesaplar
            double uzaklık = (double)Math.Sqrt(Math.Pow(kure.X - closestX, 2) + Math.Pow(kure.Y - closestY, 2) + Math.Pow(kure.Z - closestZ, 2));
            
            // Eğer kürenin merkezi, yüzeyin içerisindeyse, yüzey ile temas etmiş demektir.
            if (uzaklık<=kure.Cap)
            {
                return true;
            }

            return false;
        }

        public static bool YuzeyDikdortgenPrizma(Yuzey yuzey, DikdortgenPrizma prizma)
        {
            // Yüzeyin kenarlarının dışında kalan en yakın X, Y ve Z koordinatlarını hesaplar
            double closestX = Math.Max(yuzey.X, Math.Min(prizma.X, yuzey.X + yuzey.Genislik));
            double closestY = Math.Max(yuzey.Y, Math.Min(prizma.Y, yuzey.Y + yuzey.Yukseklik));
            double closestZ = Math.Max(yuzey.Z, Math.Min(prizma.Z, yuzey.Z + yuzey.Derinlik));

            // En yakın X, Y ve Z koordinatlarına olan mesafeyi hesaplar
            double distanceX = closestX - prizma.X;
            double distanceY = closestY - prizma.Y;
            double distanceZ = closestZ - prizma.Z;

            // En yakın noktaya olan uzaklığı hesaplar
            double distance = (double)Math.Sqrt(Math.Pow(distanceX, 2) + Math.Pow(distanceY, 2) + Math.Pow(distanceZ, 2));

            // Eğer en yakın noktaya olan uzaklık, prizmanın yüksekliğinden, genişliğinden veya derinliğinden küçük veya eşitse,
            // yüzey ile temas ediyor demektir.
            if (distance <= prizma.Yukseklik || distance <= prizma.Genislik || distance < prizma.Derinlik) 
            {
                return true;
            }


            return false;
        }


        public static bool SilindirYuzey(Silindir silindir, Yuzey yuzey)
        {
            // Yüzeyin kenarlarının dışında kalan en yakın X, Y ve Z koordinatlarını hesaplar
            double closestX = Math.Max(yuzey.X, Math.Min(silindir.X, yuzey.X + yuzey.Genislik));
            double closestY = Math.Max(yuzey.Y, Math.Min(silindir.Y, yuzey.Y + yuzey.Yukseklik));
            double closestZ = Math.Max(yuzey.Z, Math.Min(silindir.Z, yuzey.Z + yuzey.Derinlik));

            // Silindir merkezinin en yakın X ve Y koordinatlarına olan uzaklığı hesaplanır
            double uzaklık = (double)Math.Sqrt(Math.Pow(silindir.X - closestX, 2) + Math.Pow(silindir.Y - closestY, 2));

            // Eğer silindirin merkezi, yüzeyin içerisindeyse ve yüzeyin z koordinatı silindirin z koordinatı ile silindirin derinliği arasında ise,
            // yüzey ile temas ediyor demektir.
            if (uzaklık <= silindir.Cap && closestZ <= silindir.Z + silindir.Derinlik && closestZ >= silindir.Z)
            {
                return true;
            }

            return false;
        }


        public static bool DikdortgenPrizmaKure(DikdortgenPrizma prizma, Kure kure)
        {
            // Kurenin dışında kalan en yakın X, Y ve Z koordinatlarını belirler
            double closestX = Math.Max(prizma.X, Math.Min(kure.X, prizma.X + prizma.Yukseklik)); //DSJHUSGDAK
            double closestY = Math.Max(prizma.Y, Math.Min(kure.Y, prizma.Y + prizma.Genislik));
            double closestZ = Math.Max(prizma.Z, Math.Min(kure.Z, prizma.Z + prizma.Derinlik));

            // Kurenin en yakın X, Y ve Z koordinatlarına olan uzaklıklarını hesaplar
            double distanceX = kure.X - closestX;
            double distanceY = kure.Y - closestY;
            double distanceZ = kure.Z - closestZ;

            // Kurenin ve dikdörtgen prizmanın sınırları arasındaki mesafeyi hesaplar
            double distance = (double)Math.Sqrt(Math.Pow(distanceX, 2) + Math.Pow(distanceY, 2) + Math.Pow(distanceZ, 2));

            // Eğer kurenin merkezi dikdörtgen prizmanın içerisindeyse veya kurenin yüzeyi dikdörtgen prizmayla temas ediyorsa,
            // çarpışma gerçekleşmiş olur.
            if (distance <= kure.Cap || (closestX == prizma.X || closestX == prizma.X + prizma.Yukseklik) && distanceY <= kure.Cap &&
                distanceZ <= kure.Cap || (closestY == prizma.Y || closestY == prizma.Y + prizma.Genislik) && distanceX <= kure.Cap && 
                distanceZ <= kure.Cap || (closestZ == prizma.Z || closestZ == prizma.Z + prizma.Derinlik) && distanceX <= kure.Cap && distanceY <= kure.Cap)
            {
                return true;
            }

            return false;
        }


        public static bool DikdortgenPrizmaDikdortgenPrizma(DikdortgenPrizma prizma1, DikdortgenPrizma prizma2)
        {

            // Bir dikdörtgen prizmanın diğer dikdörtgen prizma ile temas edip etmediğini kontrol eder.
            // Her iki dikdörtgen prizmanın X, Y ve Z koordinatlarını ve boyutlarını dikkate alır.
            if (prizma1.X <= prizma2.X + prizma2.Yukseklik &&
                prizma1.X + prizma1.Yukseklik >= prizma2.X &&
                prizma1.Y <= prizma2.Y + prizma2.Genislik &&
                prizma1.Y + prizma1.Genislik >= prizma2.Y &&
                prizma1.Z <= prizma2.Z + prizma2.Derinlik &&
                prizma1.Z + prizma1.Derinlik >= prizma2.Z)
            {
                return true;
            }

            return false;
        }
    }

}
