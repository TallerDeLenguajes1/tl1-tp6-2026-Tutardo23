Console.WriteLine("Hello, World!");
int a;
int b;
a=10;
b=a;
Console.WriteLine("valor de a:"+a);
Console.WriteLine("valor de b:"+b);


double numeroI;
bool esNumero;
int primer;
int segundo;

do {
    Console.WriteLine("Ingresa un numero:  ");
    string textoIngresado = Console.ReadLine();
    esNumero = double.TryParse(textoIngresado, out numeroI);
} while (esNumero == false);


Console.WriteLine("El valor absoluto es:"+ Math.Abs(numeroI));
Console.WriteLine("El cuadrado es:"+ Math.Pow(numeroI, 2));
Console.WriteLine("El la raíz cuadrada es:"+ Math.Sqrt(numeroI));
Console.WriteLine("El  seno es:"+ Math.Sin(numeroI));
Console.WriteLine("El Coseno es:"+ Math.Cos(numeroI));
Console.WriteLine("El la parte entera de un tipo float es:"+ Math.Truncate(numeroI));

do {
    Console.WriteLine("Ingresa el primer numero para ver el maximo:  ");
    string textoIngresado1 = Console.ReadLine();
    esNumero = int.TryParse(textoIngresado1, out primer);
} while (esNumero == false);
do {
    Console.WriteLine("Ingresa el segundo numero para ver el maximo:  ");
    string textoIngresado2 = Console.ReadLine();
    esNumero = int.TryParse(textoIngresado2, out segundo);
} while (esNumero == false);

    Console.WriteLine("El Maximo es:"+ Math.Max(primer,segundo));
    Console.WriteLine("El Minimo es:"+ Math.Min(primer,segundo));