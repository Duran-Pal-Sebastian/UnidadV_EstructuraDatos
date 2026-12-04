# Estructuras de Datos || UNIDAD 5

## Datos de los alumnos (GUAYABA´S TEAM)

Nombre: Sebastián Durán Palma 25410172

Nombre: Diego Alexander Nevárez Rodríguez 25410149

Nombre: Luis Emilio Coronado Silva 25410163

Carrera: Ingeniería en Sistemas Computacionales

Materia: Estructuras de Datos

Docente: Myrna Villegas Gaytán

Semestre: 3°

## Proyecto 01 Ordenamiento y estadísticas de calificaciones (Algoritmo Burbuja)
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

## Programa 02 Ordenamiento de Inventario por Precio (Algoritmo Burbuja)

### Descripción
Programa desarrollado en C# que simula un inventario de productos y ordena sus precios de forma ascendente mediante el algoritmo de ordenamiento Burbuja (Bubble Sort), implementado de forma manual sin emplear métodos de ordenamiento predefinidos del lenguaje. Permite registrar el nombre y el precio de los productos (se requieren al menos 10 para ordenar), mostrar el inventario original y el inventario ordenado lado a lado, y conservar en todo momento la correspondencia entre cada nombre y su precio, ya que cada producto se intercambia como un registro completo. Una vez ordenado el inventario, permite localizar el producto más caro y el más barato, y registra el número de comparaciones, intercambios y pasadas realizadas por el algoritmo, todo desde un menú en consola.

### Propósito didáctico
Aplicar el algoritmo Burbuja a registros (objetos con varios datos) y cuidar que los datos asociados se intercambien de manera conjunta, de modo que ningún nombre quede con un precio que no le corresponde.

### Lenguaje
C#

### IDE
Visual Studio

### Funcionalidades
- Registro de productos con nombre y precio (hasta 100 productos), con validación de nombres repetidos y de precios válidos (mayores a 0, con punto decimal).
- Carga de un inventario de ejemplo de 12 productos para realizar pruebas rápidas.
- Visualización del inventario en el orden de captura.
- Ordenamiento ascendente por precio mediante Burbuja, con un mínimo de 10 productos.
- Visualización comparativa del inventario original y del inventario ordenado.
- Conteo de comparaciones, intercambios y pasadas del algoritmo.
- Verificación automática de la correspondencia nombre-precio después de ordenar.
- Búsqueda del producto más caro y del más barato, incluyendo los casos de empate en el precio.
- Vaciado del inventario con confirmación del usuario.

### Estructura del proyecto
- `Producto.cs`: clase que representa un registro del inventario (nombre y precio).
- `Burbuja.cs`: clase que implementa el algoritmo y almacena los contadores de comparaciones, intercambios y pasadas.
- `Program.cs`: menú principal, registro y validación de datos, verificación de correspondencia y presentación de resultados.

### Análisis del algoritmo
- El algoritmo compara únicamente el precio, pero intercambia el producto completo (nombre y precio), por lo que los datos asociados siempre se mueven de manera conjunta.
- Se ordena una copia del arreglo, por lo que el inventario original conserva su orden de captura.
- Después de cada pasada el recorrido se acorta, ya que el elemento de mayor precio restante queda en su posición definitiva.
- Incluye una bandera de parada anticipada: si una pasada completa no realiza intercambios, el algoritmo termina.
- Es un algoritmo estable: los productos con el mismo precio conservan su orden relativo de captura.
- Complejidad temporal: O(n²) en el caso promedio y en el peor caso, y O(n) en el mejor caso (inventario ya ordenado).
- Al estar el arreglo ordenado de forma ascendente, el producto más barato se encuentra en la primera posición y el más caro en la última, por lo que su localización no requiere recorrer todo el inventario.
- Si el inventario se modifica después de ordenar, el resultado anterior se invalida y es necesario ordenar nuevamente antes de consultar el más caro y el más barato.

### Ejemplo de ejecución
Con el inventario de ejemplo (12 productos), ordenado de menor a mayor precio:

| Resultado | Valor |
|---|---|
| Producto más barato | Cable HDMI ($95.00) |
| Producto más caro | Laptop ($12,500.00) |
| Pasadas | 11 |
| Comparaciones | 66 |
| Intercambios | 36 |

### Conceptos utilizados
- Algoritmos de ordenamiento (Burbuja / Bubble Sort)
- Arreglos con contador de elementos y copia manual de arreglos
- Ordenamiento de registros con intercambio conjunto de datos asociados
- Análisis de algoritmos mediante contadores de comparaciones e intercambios
- Programación Orientada a Objetos (Clases `Producto`, `Burbuja`, `Program`)
- Propiedades (`get` y `private set`) y sobreescritura de métodos (`ToString`)
- Estructuras de control (`for`, `do-while`, `while`, `switch`, condicionales)
- Validación de entrada de datos (`int.TryParse`, `decimal.TryParse`)
- Formato numérico independiente de la configuración regional (`CultureInfo.InvariantCulture`)

## Programa 03 Clasificación de Números con Quicksort

### Descripción
Programa desarrollado en C# que permite capturar manualmente o generar de forma aleatoria una lista de 20 números enteros y ordenarla de forma ascendente mediante el algoritmo Quicksort, implementado de forma manual sin emplear métodos de ordenamiento predefinidos del lenguaje. El algoritmo aplica la estrategia divide y vencerás: elige un pivote, particiona el arreglo y ordena recursivamente cada una de las dos partes resultantes. El programa muestra los datos antes y después del ordenamiento, contabiliza las comparaciones, los intercambios, las particiones y las llamadas recursivas, y ofrece un modo paso a paso que muestra cada partición con su pivote, todo desde un menú en consola.

### Propósito didáctico
Comprender la estrategia divide y vencerás, la partición y la recursividad, y observar cómo la elección del pivote influye en el rendimiento del algoritmo al comparar una lista aleatoria con una lista ya ordenada (peor caso).

### Lenguaje
C#

### IDE
Visual Studio

### Funcionalidades
- Captura de 20 números enteros con validación de entrada.
- Generación de 20 números aleatorios (del 1 al 100).
- Generación de 20 números ya ordenados para observar el peor caso del algoritmo.
- Visualización de la lista actual.
- Ordenamiento ascendente mediante Quicksort.
- Visualización de los datos antes y después del ordenamiento.
- Modo paso a paso que muestra cada partición: rango, pivote, estado del arreglo antes y después, y posición final del pivote.
- Conteo de comparaciones, llamadas recursivas, llamadas totales, particiones, intercambios y profundidad máxima de recursión.

### Estructura del proyecto
- `Quicksort.cs`: clase que implementa el algoritmo (método recursivo y método de partición) y almacena los contadores y la traza del ordenamiento.
- `Program.cs`: menú principal, captura y validación de datos, y presentación de resultados.

### Análisis del algoritmo
- Estrategia divide y vencerás: dividir (partición alrededor del pivote), vencer (ordenar recursivamente ambos lados) y combinar (no es necesario, porque el arreglo se ordena en el mismo lugar).
- Esquema de partición de Lomuto: el pivote es el último elemento del rango; al terminar, queda en su posición definitiva, con los elementos menores o iguales a su izquierda y los mayores a su derecha.
- Caso base de la recursión: un rango de cero o un elemento ya está ordenado.
- Cada partición genera exactamente dos llamadas recursivas, por lo que las llamadas recursivas son el doble de las particiones.
- Se ordena una copia del arreglo, por lo que la lista original se conserva intacta.
- No es un algoritmo estable: los elementos con valores iguales pueden cambiar su orden relativo.
- Complejidad temporal: O(n log n) en el caso promedio y O(n²) en el peor caso, que ocurre con este pivote cuando la lista ya viene ordenada (ascendente o descendente).
- Para n = 20, el peor caso teórico es n(n-1)/2 = 190 comparaciones.

### Ejemplo de ejecución
Resultados obtenidos para dos listas de 20 elementos:

| Resultado | Lista de ejemplo (aleatoria) | Lista ya ordenada (peor caso) |
|---|---|---|
| Comparaciones | 58 | 190 |
| Llamadas recursivas | 24 | 38 |
| Llamadas totales (con la inicial) | 25 | 39 |
| Particiones | 12 | 19 |
| Intercambios | 32 | 0 |
| Profundidad máxima de recursión | 6 | 20 |

La lista de ejemplo es: `34 7 23 32 5 62 32 7 -4 15 90 1 44 8 23 57 3 71 12 40`.

### Conceptos utilizados
- Algoritmos de ordenamiento (Quicksort)
- Estrategia divide y vencerás
- Recursividad y profundidad de recursión
- Partición de un arreglo alrededor de un pivote
- Arreglos y copia manual de arreglos
- Análisis de algoritmos mediante contadores de comparaciones, intercambios y llamadas recursivas
- Programación Orientada a Objetos (Clases `Quicksort`, `Program`)
- Propiedades (`get` y `private set`)
- Colecciones (`List<string>`) y `StringBuilder` para construir la traza del algoritmo
- Estructuras de control (`for`, `do-while`, `while`, `switch`, condicionales)
- Validación de entrada de datos (`int.TryParse`)
- Generación de números aleatorios (`Random`)


## Programa 04 Ranking Deportivo (Ordenamiento con Quicksort)

### Descripción
Programa desarrollado en C# que gestiona el registro de participantes de un torneo (nombre y puntuación) y genera su ranking ordenándolos de mayor a menor puntuación mediante el algoritmo Quicksort, implementado de forma manual sin emplear métodos de ordenamiento predefinidos del lenguaje. El algoritmo se adapta para trabajar con registros: compara únicamente la puntuación, pero intercambia al participante completo, de modo que cada nombre conserva siempre su puntuación. El programa muestra la posición de cada participante en el ranking, maneja los empates asignando la misma posición a los participantes con igual puntuación, y reporta el número de comparaciones e intercambios realizados, todo desde un menú en consola.

### Propósito didáctico
Adaptar Quicksort para ordenar registros y producir un ranking, cuidando que los datos asociados de cada participante se muevan de manera conjunta.

### Lenguaje
C#

### IDE
Visual Studio

### Funcionalidades
- Registro de participantes con nombre y puntuación (hasta 50), con validación de nombres repetidos y de puntuaciones válidas (con punto decimal).
- Carga de 10 participantes de ejemplo para realizar pruebas rápidas.
- Visualización de los participantes en el orden de registro.
- Generación del ranking de mayor a menor puntuación con Quicksort (mínimo 2 participantes).
- Visualización de la posición de cada participante, con manejo de empates.
- Conteo de comparaciones e intercambios del algoritmo.
- Vaciado del torneo con confirmación del usuario.

### Estructura del proyecto
- `Participante.cs`: clase que representa un registro del torneo (nombre y puntuación).
- `Quicksort.cs`: clase que implementa el algoritmo (método recursivo y método de partición) y almacena los contadores de comparaciones e intercambios.
- `Program.cs`: menú principal, registro y validación de datos, cálculo de posiciones y presentación del ranking.

### Análisis del algoritmo
- El algoritmo compara únicamente la puntuación, pero intercambia el participante completo (nombre y puntuación), por lo que los datos asociados siempre se mueven de manera conjunta.
- Para ordenar de mayor a menor, la partición coloca a la izquierda del pivote a los participantes con puntuación mayor o igual a la del pivote.
- Esquema de partición de Lomuto: el pivote es el último elemento del rango y queda en su posición definitiva al terminar la partición.
- Se ordena una copia del arreglo, por lo que el orden de registro original se conserva.
- No es un algoritmo estable: los participantes con la misma puntuación pueden cambiar su orden relativo, pero comparten la misma posición en el ranking.
- Manejo de empates: los participantes con igual puntuación reciben la misma posición y el siguiente participante salta las posiciones ocupadas (por ejemplo: 1, 2, 3, 4, 4, 6).
- Complejidad temporal: O(n log n) en el caso promedio y O(n²) en el peor caso (lista que ya viene ordenada).

### Ejemplo de ejecución
Con los 10 participantes de ejemplo:

| Posición | Participante | Puntos |
|---|---|---|
| 1 | Valeria | 99 |
| 2 | Ana | 95 |
| 3 | Marta | 92 |
| 4 | Sofía (empate) | 88 |
| 4 | Luis (empate) | 88 |
| 6 | Elena | 82.5 |
| 7 | Pedro | 75 |
| 8 | Carlos | 70 |
| 9 | Diego | 60 |
| 10 | Jorge | 55 |

Conteo del algoritmo: 30 comparaciones y 5 intercambios.

### Conceptos utilizados
- Algoritmos de ordenamiento (Quicksort)
- Estrategia divide y vencerás y recursividad
- Ordenamiento de registros con intercambio conjunto de datos asociados
- Arreglos con contador de elementos y copia manual de arreglos
- Análisis de algoritmos mediante contadores de comparaciones e intercambios
- Programación Orientada a Objetos (Clases `Participante`, `Quicksort`, `Program`)
- Propiedades (`get` y `private set`)
- Estructuras de control (`for`, `do-while`, `while`, `switch`, condicionales)
- Validación de entrada de datos (`int.TryParse`, `double.TryParse`)
- Formato numérico independiente de la configuración regional (`CultureInfo.InvariantCulture`)

## Programa 05 Ordenamiento de Tiempos de Ejecución (Algoritmo ShellSort)

### Descripción
Programa desarrollado en C# que permite capturar manualmente o generar de forma aleatoria mediciones de tiempo de ejecución de programas (en milisegundos) y ordenarlas de menor a mayor mediante el algoritmo ShellSort, implementado de forma manual sin emplear métodos de ordenamiento predefinidos del lenguaje. El algoritmo ordena elementos separados por intervalos (gaps) decrecientes, y permite elegir entre la secuencia de Shell (n/2, n/4, ..., 1) y la secuencia de Knuth (..., 40, 13, 4, 1). El programa muestra la lista original y la ordenada, contabiliza las comparaciones y los movimientos por cada intervalo y en total, ofrece un modo paso a paso que muestra la lista después de cada intervalo, y compara los resultados con los de la inserción simple (un solo intervalo igual a 1) para analizar la mejora obtenida, todo desde un menú en consola.

### Propósito didáctico
Analizar la mejora que ShellSort obtiene al ordenar elementos separados por intervalos, comparando su número de comparaciones y movimientos contra la inserción simple.

### Lenguaje
C#

### IDE
Visual Studio

### Funcionalidades
- Captura de 2 a 100 tiempos de ejecución en milisegundos, con validación de entrada.
- Generación de tiempos aleatorios entre 1 y 500 ms.
- Visualización de la lista actual.
- Ordenamiento ascendente con ShellSort, eligiendo la secuencia de intervalos (Shell o Knuth).
- Visualización de la lista original y de la lista ordenada.
- Modo paso a paso: lista después de cada intervalo, con sus comparaciones y movimientos.
- Conteo de comparaciones y movimientos por intervalo y en total.
- Comparación con la inserción simple, con el porcentaje de diferencia.

### Estructura del proyecto
- `PasoIntervalo.cs`: clase que guarda el resultado de cada intervalo (comparaciones, movimientos y estado de la lista).
- `ShellSort.cs`: clase que implementa el algoritmo, genera las secuencias de intervalos y almacena los contadores.
- `Program.cs`: menú principal, captura y validación de datos, y presentación de resultados.

### Análisis del algoritmo
- ShellSort es una generalización de la inserción simple: en lugar de comparar elementos vecinos, compara y desplaza elementos separados por un intervalo, lo que permite mover los elementos grandes distancias en pocos pasos.
- Se recorre una secuencia de intervalos decrecientes; con cada intervalo, la lista queda "casi ordenada" respecto a ese intervalo.
- El último intervalo siempre es 1, por lo que el resultado final es una lista completamente ordenada. Para ese momento la lista ya está casi ordenada y la inserción simple trabaja muy poco.
- Si se usa un solo intervalo igual a 1, el algoritmo equivale exactamente a la inserción simple, lo que permite una comparación directa.
- Movimientos: se cuenta cada vez que un elemento se copia a otra posición, ya sea al desplazarlo o al colocar en su lugar final al elemento que se está insertando.
- Se ordena una copia del arreglo, por lo que la lista original se conserva intacta.
- Es un algoritmo que ordena en el mismo lugar (memoria adicional constante) y no es estable.
- Complejidad temporal: depende de la secuencia de intervalos. Con la secuencia original de Shell el peor caso es O(n²); con la de Knuth es O(n^(3/2)). La inserción simple es O(n²).
- Con pocas mediciones la mejora es pequeña; con listas más grandes, la diferencia frente a la inserción simple crece de manera notable.
- En una lista que ya viene ordenada, la inserción simple realiza menos comparaciones (n-1) que ShellSort, porque este recorre además los intervalos mayores.

### Ejemplo de ejecución
Para la lista de 12 mediciones `45.5 12.3 78 5.2 33.1 90.4 21 66.6 54.8 9.9 72.3 38.7`:

| Método | Intervalos | Comparaciones | Movimientos |
|---|---|---|---|
| ShellSort (secuencia de Shell) | 6, 3, 1 | 38 | 28 |
| ShellSort (secuencia de Knuth) | 4, 1 | 35 | 34 |
| Inserción simple | 1 | 40 | 40 |

Resultado ordenado: `5.2 9.9 12.3 21 33.1 38.7 45.5 54.8 66.6 72.3 78 90.4`.

Con una lista de 100 mediciones aleatorias (los valores varían en cada ejecución), una ejecución dio:

| Método | Comparaciones | Movimientos |
|---|---|---|
| ShellSort (secuencia de Shell) | 888 | 670 |
| ShellSort (secuencia de Knuth) | 771 | 673 |
| Inserción simple | 2682 | 2682 |

### Conceptos utilizados
- Algoritmos de ordenamiento (ShellSort e inserción simple)
- Secuencias de intervalos (gaps): Shell y Knuth
- Arreglos y copia manual de arreglos
- Análisis de algoritmos mediante contadores de comparaciones y movimientos
- Programación Orientada a Objetos (Clases `PasoIntervalo`, `ShellSort`, `Program`)
- Métodos estáticos, propiedades (`get` y `private set`) y colecciones (`List<T>`)
- Estructuras de control (`for`, `foreach`, `while`, `do-while`, `switch`, condicionales)
- Validación de entrada de datos (`int.TryParse`, `double.TryParse`)
- Generación de números aleatorios (`Random`) y redondeo (`Math.Round`)
- Formato numérico independiente de la configuración regional (`CultureInfo.InvariantCulture`)
