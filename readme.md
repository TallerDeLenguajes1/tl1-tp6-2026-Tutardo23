### Respuestas Teóricas - Ejercicio 4

**1. ¿String es un tipo por valor o un tipo por referencia?**
En C#, `string` es un tipo por referencia (pertenece a la clase `System.String`). Sin embargo, tiene una particularidad: es *inmutable*. Esto significa que, aunque sea por referencia, cada vez que modificás un string, en realidad se crea uno nuevo en la memoria, comportándose de forma muy similar a un tipo por valor.

**2. ¿Qué secuencias de escape tiene el tipo string?**
Las secuencias de escape se escriben usando la barra invertida `\` para insertar caracteres especiales que de otra forma romperían el código. Las principales son:
* `\n` : Salto de línea (Enter).
* `\t` : Tabulación.
* `\"` : Comillas dobles (para incluirlas literalmente en el texto).
* `\\` : Barra invertida.

**3. ¿Qué sucede cuando utiliza el carácter `@` y `$` antes de una cadena de texto?**
* **El carácter `@`:** Le dice a C# que tome el texto de forma literal e ignore cualquier secuencia de escape. Es ideal para escribir rutas de archivos (ejemplo: `@"C:\Usuarios\Desktop"`).
* **El carácter `$`:** Te permite escribir variables directamente adentro del texto usando llaves `{ }`. Hace que el código sea mucho más limpio que usar el signo `+` (ejemplo: `$"El resultado es {resultadoSuma}"`).