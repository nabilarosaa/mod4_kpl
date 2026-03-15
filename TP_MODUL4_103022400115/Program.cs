using System;

namespace TP_MODUL4_103022400115
{

    class KodePos
    {
        public string getKodePos(string kelurahan)
        {
            if(kelurahan == "Batununggal")
            {
                return "40266";
            } 
            else if(kelurahan == "Kujangsari")
            {
                return "40287";
            }
            else if(kelurahan == "Mengger")
            {
                return "40267";
            }
            else if(kelurahan == "Wates")
            {
                return "40256";
            }
            else if(kelurahan == "Cijaura")
            {
                return "40287";
            }
            else if(kelurahan == "Jatisari")
            {
                return "40286";
            }
            else if(kelurahan == "Margasari")
            {
                return "40286";
            }
            else if(kelurahan == "Sekejati")
            {
                return "40286";
            }
            else if(kelurahan == "Kebonwaru")
            {
                return "40272";
            }
            else if(kelurahan == "Maleer")
            {
                return "40274";
            }
            else
            {
                return "Tidak ada";
            }
        }
    }

    class DoorMachine
    {
        string state = "Terkunci";

        public void BukaPintu()
        {
            if (state == "Terkunci")
            {
                state = "Terbuka";
                Console.WriteLine("Pintu tidak terkunci");
            }
            else
            {
                Console.WriteLine("Pintu sudah terbuka");
            }
        }

        public void KunciPintu()
        {
            if (state == "Terbuka")
            {
                state = "Terkunci";
                Console.WriteLine("Pintu terkunci");
            }
            else
            {
                Console.WriteLine("Pintu sudah terkunci");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            KodePos kp = new KodePos();
            string kode = kp.getKodePos("Margasari");

            Console.WriteLine(kode);

            DoorMachine pintu = new DoorMachine();

            pintu.BukaPintu();
            pintu.KunciPintu();
            pintu.KunciPintu();
            pintu.BukaPintu();
        }
    }
}
