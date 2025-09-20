using System;
namespace revemosarray
{
    class Program
    {
        static void Main(string[] args)
        {
            //vector . array. arreglo
            int[] numeros = new int[10];

            numeros[6] = 1;
            numeros[0] = 7;
            numeros[9] = 32450;

            //leemos los valores en los los indices

            Console.WriteLine("El valor en la posicion 0 es: " + numeros[0]);
            Console.WriteLine("El valor en la posicion 1 es: " + numeros[1]);
            Console.WriteLine("El valor en la posicion 2 es: " + numeros[2]);
            Console.WriteLine("El valor en la posicion 3 es: " + numeros[3]);
            Console.WriteLine("El valor en la posicion 4 es: " + numeros[4]);
            Console.WriteLine("El valor en la posicion 5 es: " + numeros[5]);
            Console.WriteLine("El valor en la posicion 6 es: " + numeros[6]);
            Console.WriteLine("El valor en la posicion 7 es: " + numeros[7]);
            Console.WriteLine("El valor en la posicion 8 es: " + numeros[8]);
            Console.WriteLine("El valor en la posicion 9 es: " + numeros[9]);


            //sino podemos hacer un for que segun la posicion de x, nos muestre el valor en el vector
            Console.WriteLine("Presione una tecla para hacerlo con un for");
            Console.ReadKey();


            Console.WriteLine("usamos el for para recorrer el array");
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("el valor ne la posicion" + i + "es: " + numeros[i]);
            }


            Console.WriteLine("vamos a crear y escribir otro array");
            Console.WriteLine("presione una tecla para continuar");
            Console.ReadKey();


            //lo creamos
            int[] nuevoArray = new int[10];

            //lo escribimos

            for (int f = 0; f < 10; f++)
            {
                Console.WriteLine("ingrse el valor para la posicion " + f);
                nuevoArray[f] = int.Parse(Console.ReadLine());

            }
            for (int f = 0; f < 10; f++)
            {
                Console.WriteLine("el valor ne la posicion" + f + "es: " + nuevoArray[f]);
            }

            //saquemos el promedio
            Console.WriteLine("presione una tecla para sacar promedio");
            Console.ReadKey();

            int acumulador = 0;
            for (int r = 0; r < 10; r++)
            {
                acumulador = acumulador + nuevoArray[r];
            }

            Console.WriteLine("el promedio es: " + (acumulador / 10));


            //sumamos algunos valores de distintos indices

            int sumamos = nuevoArray[4] + nuevoArray[2] + nuevoArray[7];
            Console.WriteLine("la suma de los indices 4,2 y 7 es: " + sumamos);

        }




    }
}