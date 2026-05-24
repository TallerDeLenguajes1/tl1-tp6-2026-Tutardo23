Console.WriteLine("Hello, World!");
int a;
int b;
a=10;
b=a;
Console.WriteLine("valor de a:"+a);
Console.WriteLine("valor de b:"+b);

// Ejercicio 1 
int opcion;
bool esNumero;
int resultado = 0;

do {
    Console.WriteLine("Que queres hacer?");
    Console.WriteLine("1: Sumar");
    Console.WriteLine("2: Restar");
    Console.WriteLine("3: Multiplicar");
    Console.WriteLine("4: Dividir");
    Console.WriteLine("0: Para no hacer mas");
    Console.WriteLine("Ingresa el numero de lo que quieras hacer: ");
    
    // Le agregamos el ? para que no tire la advertencia
    string? textoIngresado = Console.ReadLine();
    esNumero = int.TryParse(textoIngresado, out opcion);

    if (esNumero) {
        // SOLO pedimos los números si la opción es 1, 2, 3 o 4
        if (opcion >= 1 && opcion <= 4) {
            Console.WriteLine("Ingrese el primer numero");
            string? primerTexto = Console.ReadLine();
            int primerNumero;
            int.TryParse(primerTexto, out primerNumero);

            Console.WriteLine("Ingrese el Segundo numero");
            string? segundoTexto = Console.ReadLine();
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
                    // Ojo: Si el segundoNumero es 0, el programa explotará por dividir por cero.
                    resultado = primerNumero / segundoNumero;
                    Console.WriteLine("El resultado es: " + resultado);
                    break;
            }
        }
    }
} while (opcion != 0 || esNumero == false);