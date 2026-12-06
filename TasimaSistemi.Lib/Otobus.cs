namespace TasimaSistemi.Lib
{
    public class Otobus : ITasimaAraci
    {
        public int Kapasite { get; private set; }
        public string GuzergahNo { get; private set; }
        public int MevcutYolcu { get; private set; }
        public decimal BiletUcreti { get; private set; }
        public decimal ToplamKazanc { get; private set; }

        public Otobus(string guzergahNo, int kapasite)
        {
            GuzergahNo = guzergahNo;
            Kapasite = kapasite;
            BiletUcreti = 20m;
        }

        public string YolcuAl(int adet)
        {
            if (adet <= 0)
                return "Geçersiz yolcu sayısı!";
            if (MevcutYolcu + adet > Kapasite)
                return "Otobüs kapasitesi yetersiz! Boş yer: " + (Kapasite - MevcutYolcu);

            MevcutYolcu += adet;
            return "[OTOBÜS " + GuzergahNo + "] Ön kapıdan " + adet +
                   " yolcu alındı. Doluluk: " + MevcutYolcu + "/" + Kapasite;
        }

        public string UcretTahsilEt(int adet)
        {
            decimal tutar = adet * BiletUcreti;
            ToplamKazanc += tutar;
            return "[OTOBÜS " + GuzergahNo + "] " + adet + " kart kart okuyucuya okutuldu. Tahsil edilen: " +
                   tutar + " TL (Toplam: " + ToplamKazanc + " TL)";
        }
    }
}