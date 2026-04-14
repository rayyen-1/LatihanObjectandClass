using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassAndObject6506
{
    internal class Dosen
    {
        //atribut
        public string Nik { get; set; }
        public string Nama { get; set; }

        //behavior
        public void Mengajar()
        {
            Console.WriteLine("{0} mengajar Kalkulus", Nama);
        }
        public void Menulis()
        {
            Console.WriteLine("{0} menulis riset", Nama);
        }
    }
}
