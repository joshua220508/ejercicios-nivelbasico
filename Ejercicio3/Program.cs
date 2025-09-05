//Suma de los primeros N números naturales
//Solicita al usuario un número entero positivo y usa un bucle while para calcular la suma de todos los números desde 1 hasta ese número.

int num;
int suma = 0;

Console.Write("Ingrese un numero entero positivo: ");
num = int.Parse(Console.ReadLine());

while (num > 0) ;
{
    suma = suma + 1;
}

Console.WriteLine("" + suma);

