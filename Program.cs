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
int opcion;
int resultado = 0;
do {
    Console.WriteLine("\n--- CALCULADORA V1 ---");
    Console.WriteLine("Que queres hacer?");
    Console.WriteLine("1: Sumar");
    Console.WriteLine("2: Restar");
    Console.WriteLine("3: Multiplicar");
    Console.WriteLine("4: Dividir");
    Console.WriteLine("0: Para no hacer mas");
    Console.WriteLine("Ingresa el numero de lo que quieras hacer: ");
    
    string textoIngresado = Console.ReadLine();
    esNumero = int.TryParse(textoIngresado, out opcion);

    if (esNumero) {
        if (opcion >= 1 && opcion <= 4) {
            Console.WriteLine("Ingrese el primer numero");
            string primerTexto = Console.ReadLine();
            int primerNumero;
            int.TryParse(primerTexto, out primerNumero);

            Console.WriteLine("Ingrese el Segundo numero");
            string segundoTexto = Console.ReadLine();
            int segundoNumero;
            int.TryParse(segundoTexto, out segundoNumero);

            switch (opcion) {
                case 1:
                    resultado = primerNumero + segundoNumero;
                    Console.WriteLine("El resultado es: " + resultado);
                    break;
                case 2:
                    resultado = primerNumero - segundoNumero;
                    Console.WriteLine("El resultado es: " + resultado);
                    break;
                case 3:
                    resultado = primerNumero * segundoNumero;
                    Console.WriteLine("El resultado es: " + resultado);
                    break;
                case 4:
                    resultado = primerNumero / segundoNumero;
                    Console.WriteLine("El resultado es: " + resultado);
                    break;
            }
        }
    }
} while (opcion != 0 || esNumero == false);
do{    
    Console.WriteLine("Ingresa un numero:  ");
    string textoIngresadoMath = Console.ReadLine();
    esNumero = double.TryParse(textoIngresadoMath, out numeroI);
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