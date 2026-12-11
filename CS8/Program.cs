using System;
namespace CS8
{
    class Program
    {
        static void Main(string[] args)
        {
            //Sesión 25: Introducción a la recursividad 26/11/2026
            //Inicialización
            int producto = 1;
            int i = 4;
            while (i >= 1)
            {
                producto *= i;
                i -= 1;
            }
            Console.WriteLine($"Factorial: {producto}");
            //Recursividad:Cualidad de recursivo
            //Recursivo:[Algo] que se contiene a si mismo un numero definido de veces
            //Función recursiva: Función que se contiene si misma.
            //Sintaxis: Función recursiva
            /*
            tipo_dato_devuelto identificador_funcion(parametros)
            {
                caso base
                caso recursivo
            }
            */
            //Ejemplo 1: Función recursiva
            int Factorial(int n)
            {
                if (n == 0)//Caso base
                {
                    return 1;
                }
                else//Caso rescursivo
                {
                    return n * Factorial(n - 1);
                }
            }
            Console.WriteLine($"Factorial:{Factorial(5)}");
            /*
            Invocaciones.  Devoluciones.  Evaluaciones
            Factorial(5).   5*Factorial(4) 4*24=120
            Factorial(4).   4*Factorial(3) 4*6=24
            Factorial(3).   3*Factorial(2) 3*2=6
            Factorial(2).   2*Factorial(1) 2*1=2
            Factorial(1).   1*Factorial(0) 1*1=1
            Factorial(0).   1              1
            */
            //Alejandra Arcega Calderon 331-01

            // Sesión 26: Funciones recursivas
            int m = 8;
            // Definición
            int FunciónR(int m, int i)
            {
                // Bloque de instrucciones
                if (i == 1) // Caso base
                {
                    return 1;
                }
                else // Caso recursivo
                {
                    if (m % i == 0)
                    {
                        return 1 + FunciónR(m, i - 1);
                    }
                    else
                    {
                        return 0 + FunciónR(m, i - 1);
                    }
                }
            }
            //Invocación e impresión
            Console.WriteLine($"Devolución: {FunciónR(m, m)}");
            /*
            Invocaciones.   Devoluciones.   Evaluaciones
            FunciónR(8,8)   1+FunciónR(8,7) 3+1=4
            FunciónR(8,7)   0+FunciónR(8,6) 3+0=3
            FunciónR(8,6)   0+FunciónR(8,5) 3+0=3
            FunciónR(8,5)   0+FunciónR(8,4) 3+0=3
            FunciónR(8,4)   1+FunciónR(8,3) 2+1=3
            FunciónR(8,3)   0+FunciónR(8,2) 2+0=2
            FunciónR(8,2)   1+FunciónR(8,1) 1+1=2
            FunciónR(8,1)   1               1
            */

            //Sesión 27: Invocaciones, devoluciones y evaluaciones
            //Alejandra Arcega Calderon 331-01
            int a = 8, b = 9;
            int FuncionS(int a, int b)
            {
                if (a == 0 && b == 0) //caso base
                {
                    return 0;
                }
                else //caso recursivo
                {
                    if (a > 0)
                    {
                        return a + FuncionS(a - 1, b);
                    }
                    else
                    {
                        return b + FuncionS(a, b - 1);
                    }

                }
            }
            Console.WriteLine($"Devolucion:{FuncionS(a, b)}");
            //Escribir las invocaciones, devoluciones y evaluaciones para obtener la devolución impresa
            /*
            Invocaciones.   Devoluciones.   Evaluaciones
            FuncionS(8,9)   8+FuncionS(7,9) 73+8=81
            FuncionS(7,9)   7+FuncionS(6,9) 66+7=73
            FuncionS(6,9)   6+FuncionS(5,9) 60+6=66
            FuncionS(5,9)   5+FuncionS(4,9) 55+5=60
            FuncionS(4,9)   4+FuncionS(3,9) 51+4=55
            FuncionS(3,9)   3+FuncionS(2,9) 48+3=51
            FuncionS(2,9)   2+FuncionS(1,9) 46+2=48
            FuncionS(1,9)   1+FuncionS(0,9) 45+1=46
            FuncionS(0,9)   9+FuncionS(0,8) 36+9=45
            FuncionS(0,8)   8+FuncionS(0,7) 28+8=36
            FuncionS(0,7)   7+FuncionS(0,6) 21+7=28
            FuncionS(0,6)   6+FuncionS(0,5) 15+6=21
            FuncionS(0,5)   5+FuncionS(0,4) 10+5=15
            FuncionS(0,4)   4+FuncionS(0,3) 6+4=10
            FuncionS(0,3)   3+FuncionS(0,2) 3+3=6
            FuncionS(0,2)   2+FuncionS(0,1) 1+2=3
            FuncionS(0,1)   1+FuncionS(0,0) 0+1=1
            FuncionS(0,0)   0               0

            */

            //Resolver examen 10/12/2026
            //Alejandra Arcega 331-01
            int numeroperfecto(int n, int p)
            {
                if (n - 1 == 1)
                {
                    return n - 1;
                }
                else
                {
                    if (p % (n - 1) == 0)
                    {
                        return (n - 1) + numeroperfecto(n - 1, p);
                    }
                    else
                    {
                        return (n - n) + numeroperfecto(n - 1, p);
                    }
                }
            }
            Console.WriteLine($"Numero perfecto:{numeroperfecto(28, 28)}");
            /*
            Invocaciones.           Devoluciones.              Evaluaciones
            numeroperfecto(28,28)   0+numeroperfecto(27,28)       28+0=28
            numeroperfecto(27,28)   0+numeroperfecto(26,28)       28+0=28
            numeroperfecto(26,28)   0+numeroperfecto(25,28)       28+0=28
            numeroperfecto(25,28)   0+numeroperfecto(24,28)       28+0=28
            numeroperfecto(24,28)   0+numeroperfecto(23,28)       28+0=28
            numeroperfecto(23,28)   0+numeroperfecto(22,28)       28+0=28
            numeroperfecto(22,28)   0+numeroperfecto(21,28)       28+0=28
            numeroperfecto(21,28)   0+numeroperfecto(20,28)       28+0=28
            numeroperfecto(20,28)   0+numeroperfecto(19,28)       28+0=28
            numeroperfecto(19,28)   0+numeroperfecto(18,28)       28+0=28
            numeroperfecto(18,28)   0+numeroperfecto(17,28)       28+0=28
            numeroperfecto(17,28)   0+numeroperfecto(16,28)       28+0=28
            numeroperfecto(16,28)   0+numeroperfecto(15,28)       28+0=28
            numeroperfecto(15,28)   14+numeroperfecto(14,28)      14+14=28
            numeroperfecto(14,28)   0+numeroperfecto(13,28)       14+0=14
            numeroperfecto(13,28)   0+numeroperfecto(12,28)       14+0=14
            numeroperfecto(12,28)   0+numeroperfecto(11,28)       14+0=14
            numeroperfecto(11,28)   0+numeroperfecto(10,28)       14+0=14
            numeroperfecto(10,28)   0+numeroperfecto(9,28)       14+0=14
            numeroperfecto(9,28)   0+numeroperfecto(8,28)       14+0=14
            numeroperfecto(8,28)   7+numeroperfecto(7,28)       7+7=14
            numeroperfecto(7,28)   0+numeroperfecto(6,28)       7+0=3
            numeroperfecto(6,28)   0+numeroperfecto(5,28)       7+0=3
            numeroperfecto(5,28)   4+numeroperfecto(4,28)       3+4=7
            numeroperfecto(4,28)   0+numeroperfecto(3,28)       3+0=3
            numeroperfecto(3,28)   2+numeroperfecto(2,28)       1+2=3
            numeroperfecto(2,28)   2-1                          1


            */

        }
    }
}
