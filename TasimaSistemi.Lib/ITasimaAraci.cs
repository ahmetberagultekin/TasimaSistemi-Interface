namespace TasimaSistemi.Lib
{
    public interface ITasimaAraci
    {
        int Kapasite { get; }
        string GuzergahNo { get; }
        int MevcutYolcu { get; }

        string YolcuAl(int adet);
        string UcretTahsilEt(int adet);
    }
}