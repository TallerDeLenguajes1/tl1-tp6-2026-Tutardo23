Console.WriteLine("Hello, World!");
int a;
int b;
a=10;
b=a;
Console.WriteLine("valor de a:"+a);
Console.WriteLine("valor de b:"+b);

// Ejercicio 1 
Console.WriteLine("Ingresa un texto: ");
string texto = Console.ReadLine();

Console.WriteLine("La longitud del texto es:"+ texto.Length);

Console.WriteLine("Ingresa el segundo texto: ");
string segundoTexto = Console.ReadLine();

 string concatena = texto + "" + segundoTexto;
 Console.WriteLine("Los textos concatenados son: " + concatena);
        if(texto.Length >3){
            string textoRecortado = texto.Substring(0,4);
            Console.WriteLine("Los primeros 4 caracteres son: " + textoRecortado);
        }

 Console.WriteLine("Ingresa el primer numero:");
string textoNum1 = Console.ReadLine();
int num1;
int.TryParse(textoNum1, out num1);

Console.WriteLine("Ingresa el segundo numero:");
string textoNum2 = Console.ReadLine();
int num2;
int.TryParse(textoNum2, out num2);
int resultadoSuma = num1 + num2;
string mensajeFinal = "la suma de " + num1.ToString() + " y de " + num2.ToString() + " es igual a: " + resultadoSuma.ToString();

Console.WriteLine(mensajeFinal);

Console.WriteLine("\n--- FOREACH ---");
Console.WriteLine("Ingresa una palabra para recorrer:");
string palabraRecorrer = Console.ReadLine();

Console.WriteLine("Deletreando:");
foreach (char letra in palabraRecorrer)
{
    Console.WriteLine(letra);
}
Console.WriteLine("\n--- BUSCAR PALABRA Y MAYÚSCULAS/MINÚSCULAS ---");
Console.WriteLine("Ingresa una frase completa:");
string frase = Console.ReadLine();

Console.WriteLine("Ingresa la palabra que querés buscar adentro de la frase:");
string palabraBuscar = Console.ReadLine();

int posicion = frase.IndexOf(palabraBuscar);

if (posicion != -1) {
    Console.WriteLine("¡Palabra encontrada! Arranca en la posición: " + posicion);
} else {
    Console.WriteLine("No se encontró la palabra en la frase.");
}
Console.WriteLine("Frase en MAYÚSCULAS: " + frase.ToUpper());
Console.WriteLine("Frase en minúsculas: " + frase.ToLower());

Console.WriteLine("\n--- SEPARAR CON SPLIT ---");
Console.WriteLine("Ingresa varias palabras separadas por un guion (ejemplo: perro-gato-loro):");
string textoSeparado = Console.ReadLine();
string[] partes = textoSeparado.Split('-');
Console.WriteLine("Las palabras por separado son:");
foreach (string pedazo in partes)
{
    Console.WriteLine(pedazo);
}
Console.WriteLine("\n--- ECUACIÓN EN TEXTO ---");
Console.WriteLine("Ingresa una suma simple (por ejemplo: 582+2):");
string ecuacion = Console.ReadLine();

string[] numerosString = ecuacion.Split('+');

int sumando1;
int.TryParse(numerosString[0], out sumando1);

int sumando2;
int.TryParse(numerosString[1], out sumando2);

int resultadoEcuacion = sumando1 + sumando2;

Console.WriteLine("El resultado de tu ecuación es: " + resultadoEcuacion);