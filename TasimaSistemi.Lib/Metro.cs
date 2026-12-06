namespace TasimaSistemi.Lib
{
    public class Metro : ITasimaAraci
    {
        public int Kapasite { get; private set; }
        public string GuzergahNo { get; private set; }
        public int MevcutYolcu { get; private set; }
        public decimal BiletUcreti { get; private set; }
        public decimal ToplamKazanc { get; private set; }

        public Metro(string guzergahNo, int kapasite)
        {
            GuzergahNo = guzergahNo;
            Kapasite = kapasite;
            BiletUcreti = 15m;
        }

        public string YolcuAl(int adet)
        {
            if (adet <= 0)
                return "Geçersiz yolcu sayısı!";
            if (MevcutYolcu + adet > Kapasite)
                return "Metro kapasitesi yetersiz! Boş yer: " + (Kapasite - MevcutYolcu);

            MevcutYolcu += adet;
            return "[METRO " + GuzergahNo + "] İstasyonda " + adet +
                   " yolcu vagonlara alındı. Doluluk: " + MevcutYolcu + "/" + Kapasite;
        }

        public string UcretTahsilEt(int adet)
        {
            decimal tutar = adet * BiletUcreti;
            ToplamKazanc += tutar;
            return "[METRO " + GuzergahNo + "] " + adet + " yolcu turnikeden geçirildi. Tahsil edilen: " +
                   tutar + " TL (Toplam: " + ToplamKazanc + " TL)";
        }
    }
}