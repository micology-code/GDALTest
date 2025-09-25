using OSGeo.GDAL;

namespace GDALTest;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        GdalConfiguration.ConfigureOgr();
        GdalConfiguration.ConfigureGdal();

        Console.WriteLine(GdalConfiguration.Usable);

        var driver = Gdal.GetDriverByName("DGN");
        Console.WriteLine(driver);

        var path = "./input.dgn";

        //https://github.com/OSGeo/gdal/blob/1b4a668b75b7b9c23284d722707e5b21cf80864b/gcore/gdal.h#L1112
        Gdal.OpenEx(path, 0x04, null, null, null);
    }
}
