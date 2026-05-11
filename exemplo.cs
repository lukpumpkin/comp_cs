using System.Security.Cryptography.X509Certificates;

namespace Exemplo{
    class CaniveteSuico{
        public static char ReturnConceito(double nota){
            if(nota < 5){
                return 'D';
            } else if(nota < 7){
                return 'C';
            } else if(nota < 9){
                return 'B';
            } else {
                return 'A';
            }       
            }

        public static void lerNumero(double numero)
            {
             if(numero > 0){
            Console.WriteLine("O numero é positivo.");
        } else {
            Console.WriteLine("O numero é negativo ou zero.");
        }
        }


        
        public static bool TrueOrFalse(double numero){
            if(numero > 0){
                return true;
            } else {
                return false;
            }
        }

        public static double CalcMDC(double a, double b){
            while (b != 0){
                double t = b;
                b = a % b;
                a = t;
            }
            return a;
        }
    }
}