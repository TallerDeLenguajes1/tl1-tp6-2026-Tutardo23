Console.WriteLine("Hello, World!");
int a;
int b;
a=10;
b=a;
Console.WriteLine("valor de a:"+a);
Console.WriteLine("valor de b:"+b);

// Ejercicio 1 
Console.WriteLine("Por favor, ingresa un número:");

string textoIngresado = Console.ReadLine();
int numeroReal;
int Invertido = 0;

bool esNumero = int.TryParse(textoIngresado, out numeroReal);
if (esNumero)
{
     int numeroOriginal = numeroReal;
    if(numeroReal > 0)
    {
        while (numeroReal > 0)
    {
        int ultimoDigito = numeroReal % 10; 

        Invertido = (Invertido * 10) + ultimoDigito; 

        numeroReal = numeroReal / 10; 
    }

    Console.WriteLine("El número original era: " + numeroOriginal);
    Console.WriteLine("El número invertido es: " + Invertido);
    }
    else
    {
        Console.WriteLine("El número " + numeroReal + " debe ser mayor que 0" );
    }
}
else
{
    Console.WriteLine("NOOOOOOO'" + textoIngresado + "' no es un número entero. Escribiste letras o símbolos.");
}