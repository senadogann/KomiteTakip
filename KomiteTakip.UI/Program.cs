using System;
using System.Windows.Forms;
using KomiteTakip.BLL;

namespace KomiteTakip.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            Application.Run(new AnaForm());
        }
        catch (Exception hata)
        {
            MessageBox.Show(Servisler.HataAciklamasi(hata));
        }
    }
}
