/****************************************************************************
**					SAKARYA ÜNİVERSİTESİ
**			         BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
**				    BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
**				          PROGRAMLAMAYA GİRİŞİ DERSİ
**	
**				ÖDEV NUMARASI…...: 2. Nesneye Dayalı Programlama Ödevi
**				ÖĞRENCİ ADI...............: Hansın Evren Taşel
**				ÖĞRENCİ NUMARASI.:G231210080
**				DERS GRUBU…………: 2. Öğretim C Grubu
****************************************************************************/


using WinFormsApp10.CarpısmaDenetimi;
using WinFormsApp10.Sekiller;

namespace WinFormsApp10
{
    public partial class CarpismaDenetimi : Form
    {
        public CarpismaDenetimi()
        {
            InitializeComponent();
        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCarpıstır_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();

            Nokta nokta = new Nokta();
            Nokta3D nokta3d = new Nokta3D();

            Dikdortgen dikdortgen = new Dikdortgen();
            Dikdortgen dikdortgen1 = new Dikdortgen();
            Dikdortgen dikdortgen2 = new Dikdortgen();

            Cember cember = new Cember();
            Cember cember1 = new Cember();
            Cember cember2 = new Cember();

            DikdortgenPrizma Prizma = new DikdortgenPrizma();
            DikdortgenPrizma Prizma1 = new DikdortgenPrizma();
            DikdortgenPrizma Prizma2 = new DikdortgenPrizma();

            Kure kure = new Kure();
            Kure kure1 = new Kure();
            Kure kure2 = new Kure();

            Silindir silindir = new Silindir();
            Silindir silindir1 = new Silindir();
            Silindir silindir2 = new Silindir();

            Yuzey yuzey = new Yuzey();

            //1. checkbox seçildiyse
            if (Secenek == 1)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.NoktaDikdortgen(nokta, dikdortgen))
                {
                    richTextBox1.AppendText($"Dikdörtgen=({dikdortgen.VeriDondur()}\n nokta = ({nokta.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"Dikdörtgen=({dikdortgen.VeriDondur()}\n nokta = ({nokta.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                nokta.NoktaCiz(panel1);
                dikdortgen.DikdortgenCiz(panel1);

            }

            //2. checkbox seçildiyse
            if (Secenek == 2)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.NoktaCember(nokta, cember))
                {
                    richTextBox1.AppendText($"Çember=({cember.VeriDondur()}\n nokta = ({nokta.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"Çember=({cember.VeriDondur()}\n nokta = ({nokta.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                nokta.NoktaCiz(panel1);
                cember.CemberCiz(panel1);

            }

            //3. checkbox seçildiyse
            if (Secenek == 3)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.DikdortgenDikdortgen(dikdortgen, dikdortgen))
                {
                    richTextBox1.AppendText($"1. Dikdörtgen=({dikdortgen1.VeriDondur()}\n 2. dikdörtgen = ({dikdortgen2.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"1. Dikdörtgen=({dikdortgen1.VeriDondur()}\n 2. dikdörtgen = ({dikdortgen2.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                dikdortgen1.DikdortgenCiz(panel1);
                dikdortgen2.DikdortgenCiz(panel1);

            }

            //4. checkbox seçildiyse
            if (Secenek == 4)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.DikdortgenCember(dikdortgen, cember))
                {
                    richTextBox1.AppendText($"Dikdörtgen=({dikdortgen.VeriDondur()}\n çember = ({cember.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"Dikdörtgen=({dikdortgen.VeriDondur()}\n çember = ({cember.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                cember.CemberCiz(panel1);
                dikdortgen.DikdortgenCiz(panel1);

            }

            //5. checkbox seçildiyse
            if (Secenek == 5)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.CemberCember(cember1, cember2))
                {
                    richTextBox1.AppendText($"1. Çember=({cember1.VeriDondur()}\n 2. çember = ({cember2.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"1. Çember=({cember1.VeriDondur()}\n 2. çember = ({cember2.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                cember1.CemberCiz(panel1);
                cember2.CemberCiz(panel1);

            }

            //6. checkbox seçildiyse
            if (Secenek == 6)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.NoktaKure(nokta3d, kure))
                {
                    richTextBox1.AppendText($"Nokta=({nokta3d.VeriDondur()}\n küre = ({kure.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"Nokta=({nokta3d.VeriDondur()}\n küre = ({kure.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                nokta3d.NoktaCiz(panel1);
                kure.KureCiz(panel1);

            }

            //7. checkbox seçildiyse
            if (Secenek == 7)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.NoktaDikdortgenPrizma(nokta3d, Prizma))
                {
                    richTextBox1.AppendText($"Nokta=({nokta3d.VeriDondur()}\n dikdörtgenler prizması = ({Prizma.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"Nokta=({nokta3d.VeriDondur()}\n dikdörtgenler prizması = ({Prizma.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                nokta3d.NoktaCiz(panel1);
                Prizma.PrizmaCiz(panel1);

            }

            //8. checkbox seçildiyse
            if (Secenek == 8)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.NoktaSilindir(nokta3d, silindir))
                {
                    richTextBox1.AppendText($"Nokta=({nokta3d.VeriDondur()}\n silindir = ({silindir.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"Nokta=({nokta3d.VeriDondur()}\n silindir = ({silindir.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                nokta3d.NoktaCiz(panel1);
                silindir.SilindirCiz(panel1);

            }

            //9. checkbox seçildiyse
            if (Secenek == 9)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.SilindirSilindir(silindir1, silindir2))
                {
                    richTextBox1.AppendText($"1. Silindir=({silindir1.VeriDondur()}\n 2. silindir = ({silindir2.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"1. Silindir=({silindir1.VeriDondur()}\n 2. silindir = ({silindir2.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                silindir1.SilindirCiz(panel1);
                silindir2.SilindirCiz(panel1);

            }

            //10. checkbox seçildiyse
            if (Secenek == 10)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.KureKure(kure1, kure2))
                {
                    richTextBox1.AppendText($"1. Küre=({kure1.VeriDondur()}\n 2. küre = ({kure2.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"1. Küre=({kure1.VeriDondur()}\n 2. küre = ({kure2.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                kure1.KureCiz(panel1);
                kure2.KureCiz(panel1);

            }

            //11. checkbox seçildiyse
            if (Secenek == 11)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.KureSilindir(kure, silindir))
                {
                    richTextBox1.AppendText($"Küre =({kure.VeriDondur()}\n silindir = ({silindir.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"Küre=({kure.VeriDondur()}\n silindir = ({silindir.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                kure.KureCiz(panel1);
                silindir.SilindirCiz(panel1);

            }

            //12. checkbox seçildiyse
            if (Secenek == 12)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.KureYuzey(kure, yuzey))
                {
                    richTextBox1.AppendText($"Küre=({kure.VeriDondur()}\n yüzey = ({yuzey.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"Küre=({kure.VeriDondur()}\n yüzey = ({yuzey.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                kure.KureCiz(panel1);
                yuzey.YuzeyCiz(panel1);

            }

            //13. checkbox seçildiyse
            if (Secenek == 13)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.YuzeyDikdortgenPrizma(yuzey, Prizma))
                {
                    richTextBox1.AppendText($"Yüzey=({yuzey.VeriDondur()}\n prizma = ({Prizma.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"Yüzey=({yuzey.VeriDondur()}\n prizma = ({Prizma.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                Prizma.PrizmaCiz(panel1);
                yuzey.YuzeyCiz(panel1);

            }

            //14. checkbox seçildiyse
            if (Secenek == 14)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.SilindirYuzey(silindir, yuzey))
                {
                    richTextBox1.AppendText($"Silindir=({silindir.VeriDondur()}\n yüzey = ({yuzey.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"Silindir=({silindir.VeriDondur()}\n yüzey = ({yuzey.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                silindir.SilindirCiz(panel1);
                yuzey.YuzeyCiz(panel1);

            }

            //15. checkbox seçildiyse
            if (Secenek == 15)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.DikdortgenPrizmaKure(Prizma, kure))
                {
                    richTextBox1.AppendText($"Küre=({kure.VeriDondur()}\n prizma = ({Prizma.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"Küre=({kure.VeriDondur()}\n prizma = ({Prizma.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                kure.KureCiz(panel1);
                Prizma.PrizmaCiz(panel1);

            }

            //16. checkbox seçildiyse
            if (Secenek == 16)
            {
                panel1.Invalidate();
                panel1.Refresh();
                //Çarpışma varsa Çarpışıyor çıktısı yoksa çarpışmıyor çıktısı
                if (CollisionDetection.DikdortgenPrizmaDikdortgenPrizma(Prizma1, Prizma2))
                {
                    richTextBox1.AppendText($"1. Prizma=({Prizma1.VeriDondur()}\n 2. prizma = ({Prizma2.VeriDondur()}\n Cisimler Çarpışıyor.");
                }
                else
                {
                    richTextBox1.AppendText($"1. Prizma=({Prizma1.VeriDondur()}\n 2. prizma = ({Prizma2.VeriDondur()}\n Cisimler Çarpışmıyor.");
                }
                Prizma1.PrizmaCiz(panel1);
                Prizma2.PrizmaCiz(panel1);

            }
        }

        int Secenek;
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 1;
        }

        private void NoktaCember_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 2;
        }

        private void DikdortgenDikdortgen_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 3;
        }

        private void DikdortgenCember_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 4;
        }

        private void CemberCember_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 5;
        }

        private void NoktaKure_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 6;
        }

        private void NoktaDikdortgenprizma_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 7;
        }

        private void NoktaSilindir_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 8;
        }

        private void SilindirSilindir_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 9;
        }

        private void KureKure_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 10;
        }

        private void KureSilindir_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 11;
        }

        private void YuzeyKure_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 12;
        }

        private void YuzeyDikdortgenprizma_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 13;
        }

        private void YuzeySilindir_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 14;
        }

        private void KureDikdortgenprizma_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 15;
        }

        private void DikdortgenprizmaDikdortgenprizma_CheckedChanged(object sender, EventArgs e)
        {
            Secenek = 16;
        }
    }
}