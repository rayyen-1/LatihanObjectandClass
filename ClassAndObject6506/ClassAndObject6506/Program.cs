using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassAndObject6506
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dosen dosen1 = new Dosen();
            Dosen dosen2 = new Dosen();

            //mengisi nilai untuk object dosen1
            dosen1.Nik = "5124516246154";
            dosen1.Nama = "Nadya";

            //mengambil method Mengajar dan Menulis
            dosen1.Mengajar();
            dosen1.Menulis();

            //mengisi nilai untuk object dosen2
            dosen2.Nik = "12346125346134";
            dosen2.Nama = "Iva";

            //mengambil method Mengajar dan Menulis
            dosen2.Mengajar();
            dosen2.Menulis();
        }
    }
}
