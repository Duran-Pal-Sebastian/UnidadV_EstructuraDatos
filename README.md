# Estructuras de Datos || UNIDAD 5

## Datos de los alumnos

Nombre: Sebastián Durán Palma 25410172

Nombre: Diego Alexander Nevárez Rodríguez 25410149

Nombre: Luis Emilio Coronado Silva 25410163

Carrera: Ingeniería en Sistemas Computacionales

Materia: Estructuras de Datos

Docente: Myrna Villegas Gaytán

Semestre: 3°

## Proyecto 01 Ordenamiento y estadísticas de calificaciones
### Descripción
Programa desarrollado en C# que permite capturar manualmente o generar de forma aleatoria un conjunto de calificaciones de estudiantes y ordenarlas mediante el algoritmo de ordenamiento Burbuja (Bubble Sort), implementado de forma manual sin emplear métodos de ordenamiento predefinidos del lenguaje. Permite elegir el sentido del ordenamiento (de menor a mayor o de mayor a menor), mostrar la lista original y la lista ordenada lado a lado, y registrar el número de comparaciones, intercambios y pasadas realizadas por el algoritmo. Adicionalmente calcula estadísticas básicas del grupo (promedio, mediana, calificación mayor y calificación menor), todo desde un menú en consola.

### Propósito didáctico
Practicar el algoritmo Burbuja y analizar su comportamiento mediante el conteo de comparaciones e intercambios, comparando los resultados obtenidos con el máximo teórico de comparaciones n(n-1)/2.

### Lenguaje
C#

### IDE
Visual Studio

### Funcionalidades
- Captura de nombres y calificaciones (rango de 0 a 100, con punto decimal).
- Generación de calificaciones aleatorias para un número de estudiantes definido por el usuario.
- Visualización de la lista original.
- Ordenamiento ascendente o descendente mediante Burbuja.
- Visualización comparativa de la lista original y la lista ordenada.
- Conteo de comparaciones, intercambios y pasadas del algoritmo.
- Cálculo de promedio, mediana, calificación mayor y calificación menor.

### Estructura del proyecto
- `Estudiante.cs`: clase que representa a un estudiante (nombre y calificación).
- `Burbuja.cs`: clase que implementa el algoritmo y almacena los contadores de comparaciones, intercambios y pasadas.
- `Program.cs`: menú principal, captura y validación de datos, y presentación de resultados.

### Análisis del algoritmo
- Se ordena una copia del arreglo, por lo que la lista original se conserva intacta y puede ordenarse nuevamente en el otro sentido.
- Después de cada pasada el recorrido se acorta, ya que el último elemento queda en su posición definitiva.
- Incluye una bandera de parada anticipada: si una pasada completa no realiza intercambios, el algoritmo termina.
- Es un algoritmo estable: los elementos con calificaciones iguales conservan su orden relativo.
- Complejidad temporal: O(n²) en el caso promedio y en el peor caso, y O(n) en el mejor caso (lista ya ordenada).
- El número de intercambios es igual al número de pares de elementos fuera de orden (inversiones) de la lista.

### Ejemplo de ejecución
Para las calificaciones `5, 1, 4, 2, 8` ordenadas de menor a mayor:

| Resultado | Valor |
|---|---|
| Lista ordenada | 1, 2, 4, 5, 8 |
| Pasadas | 3 |
| Comparaciones | 9 |
| Intercambios | 4 |

### Conceptos utilizados
- Algoritmos de ordenamiento (Burbuja / Bubble Sort)
- Arreglos y copia manual de arreglos
- Análisis de algoritmos mediante contadores de comparaciones e intercambios
- Programación Orientada a Objetos (Clases `Estudiante`, `Burbuja`, `Program`)
- Propiedades (`get` y `private set`) y sobreescritura de métodos (`ToString`)
- Estructuras de control (`for`, `do-while`, `while`, `switch`, condicionales)
- Validación de entrada de datos (`int.TryParse`, `double.TryParse`)
- Generación de números aleatorios (`Random`)

