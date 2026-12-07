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

## Programa 06 Organización de Números de Matrícula (Algoritmo ShellSort)

### Descripción
Programa desarrollado en C# que permite capturar manualmente (mínimo 15) o generar de forma aleatoria números de matrícula y ordenarlos de forma ascendente mediante el algoritmo ShellSort, implementado de forma manual sin emplear métodos de ordenamiento predefinidos del lenguaje. Valida que cada matrícula sea numérica y única, muestra la lista original junto a la lista ordenada, reporta los intervalos utilizados y el número de comparaciones y movimientos, y permite repetir el proceso con otra secuencia de datos sin cerrar el programa, todo desde un menú en consola.

### Propósito didáctico
Implementar ShellSort sobre datos que representan identificadores numéricos, como los números de matrícula de los estudiantes.

### Lenguaje
C#

### IDE
Visual Studio

### Funcionalidades
- Captura de 15 a 100 matrículas numéricas, con validación de entrada (solo dígitos, mayores a 0 y de máximo 12 dígitos).
- Validación de unicidad: no se permite capturar dos veces la misma matrícula.
- Generación de matrículas aleatorias únicas de 8 dígitos.
- Ordenamiento ascendente con ShellSort.
- Visualización de la lista original y de la lista ordenada lado a lado.
- Visualización de los intervalos utilizados y del conteo de comparaciones y movimientos.
- Repetición del proceso con otra secuencia de datos, con un contador de secuencias procesadas.

### Estructura del proyecto
- `ShellSort.cs`: clase que implementa el algoritmo, calcula la secuencia de intervalos y almacena los contadores de comparaciones y movimientos.
- `Program.cs`: menú principal, captura y validación de datos, generación de matrículas y presentación de resultados.

### Análisis del algoritmo
- ShellSort es una generalización de la inserción simple: compara y desplaza elementos separados por un intervalo (gap), lo que permite mover los elementos a grandes distancias en pocos pasos.
- Se utiliza la secuencia de intervalos de Shell (n/2, n/4, ..., 1); el último intervalo siempre es 1, por lo que el resultado final es una lista completamente ordenada.
- Movimientos: se cuenta cada vez que un elemento se copia a otra posición, ya sea al desplazarlo o al colocar en su lugar final al elemento que se está insertando.
- Se utiliza el tipo `long` para almacenar las matrículas, de modo que el programa soporta identificadores de hasta 12 dígitos, más allá del rango de un `int`.
- Se ordena una copia del arreglo, por lo que la lista original se conserva intacta.
- Es un algoritmo que ordena en el mismo lugar (memoria adicional constante) y no es estable; en este caso no afecta, porque las matrículas son únicas.
- Complejidad temporal: depende de la secuencia de intervalos; con la secuencia original de Shell el peor caso es O(n²), aunque en la práctica supera a la inserción simple.

### Ejemplo de ejecución
Para las 15 matrículas `21520005 20210012 21520001 22110047 20190003 23050018 21520009 20250100 22000015 21999999 20180222 23110001 21520003 20170001 22220222`:

| Resultado | Valor |
|---|---|
| Intervalos utilizados | 7, 3, 1 |
| Comparaciones | 47 |
| Movimientos | 35 |
| Primera matrícula ordenada | 20170001 |
| Última matrícula ordenada | 23110001 |

### Conceptos utilizados
- Algoritmos de ordenamiento (ShellSort)
- Secuencia de intervalos (gaps) decrecientes
- Arreglos y copia manual de arreglos
- Identificadores numéricos y tipo de dato `long`
- Análisis de algoritmos mediante contadores de comparaciones y movimientos
- Programación Orientada a Objetos (Clases `ShellSort`, `Program`)
- Métodos estáticos y propiedades (`get` y `private set`)
- Estructuras de control (`for`, `foreach`, `while`, `do-while`, `switch`, condicionales)
- Validación de entrada de datos (`int.TryParse`, `long.TryParse` con `NumberStyles.None`)
- Generación de números aleatorios únicos (`Random`)

---

## Programa 07 Ordenamiento de Números de Identificación (Algoritmo Radix Sort)

### Descripción
Programa desarrollado en C# que permite capturar manualmente o generar de forma aleatoria números enteros no negativos y ordenarlos de forma ascendente mediante el algoritmo Radix Sort (ordenamiento por dígitos), implementado de forma manual sin emplear métodos de ordenamiento predefinidos del lenguaje. En lugar de comparar los números entre sí, el algoritmo los distribuye en cubetas (una cola por cada dígito del 0 al 9) según el dígito que se procesa en cada pasada, comenzando por las unidades y continuando con las decenas, centenas y demás posiciones. El programa muestra los números antes y después del ordenamiento, ofrece un modo paso a paso que muestra el contenido de cada cubeta en cada pasada, y reporta el número de pasadas y distribuciones, todo desde un menú en consola. El procesamiento de cada posición decimal se explica mediante comentarios en el código.

### Propósito didáctico
Comprender un ordenamiento por distribución que evita las comparaciones directas entre claves, utilizando una estructura auxiliar (las cubetas) para repartir los números según sus dígitos.

### Lenguaje
C#

### IDE
Visual Studio

### Funcionalidades
- Captura de 2 a 100 números enteros no negativos, con validación de entrada (solo dígitos; se rechazan negativos y decimales).
- Generación de números aleatorios de 0 a 99999.
- Visualización de la lista actual.
- Ordenamiento ascendente con Radix Sort.
- Visualización de los números antes y después del ordenamiento.
- Modo paso a paso: nombre de la posición procesada (unidades, decenas, centenas...), fórmula del dígito, contenido de las 10 cubetas y lista después de recogerlas.
- Conteo de pasadas, distribuciones en cubetas y comparaciones.

### Estructura del proyecto
- `PasoRadix.cs`: clase que guarda el resultado de cada pasada (posición procesada, divisor, contenido de las cubetas y lista resultante).
- `RadixSort.cs`: clase que implementa el algoritmo, con los comentarios que explican el procesamiento de unidades, decenas y centenas, y que almacena los contadores y la traza del ordenamiento.
- `Program.cs`: menú principal, captura y validación de datos, y presentación de resultados.

### Análisis del algoritmo
- Se utiliza la variante LSD (Least Significant Digit): se procesa un dígito por pasada, del menos al más significativo.
- El dígito de cada posición se obtiene con la fórmula `(número / divisor) % 10`, donde el divisor es 1 para las unidades, 10 para las decenas, 100 para las centenas, y así sucesivamente. Si el número ya no tiene ese dígito, el resultado es 0.
- La estructura auxiliar de distribución es un arreglo de 10 colas (cubetas), una por cada dígito. Por ser colas (FIFO), los elementos salen en el mismo orden en que entraron, lo que hace que cada pasada respete el orden de la anterior y que el algoritmo sea estable.
- El número de pasadas es igual al número de dígitos del mayor de los números.
- Radix Sort no compara los números entre sí para ordenarlos. Las únicas comparaciones se hacen en un paso previo, para encontrar el mayor y saber cuántas pasadas se necesitan.
- Se utiliza el tipo `long` para el divisor, de modo que el programa soporta números de hasta 10 dígitos (hasta 2147483647) sin desbordamiento.
- Se ordena una copia del arreglo, por lo que la lista original se conserva intacta.
- Complejidad temporal: O(d · (n + k)), donde d es el número de dígitos del mayor, n la cantidad de números y k = 10 (cubetas). Requiere memoria auxiliar para las cubetas.
- Solo funciona con claves enteras no negativas; las claves negativas o no numéricas se abordan en el Programa 8.

### Ejemplo de ejecución
Para la lista `170 45 75 90 802 24 2 66`:

| Pasada | Posición | Lista después de recoger las cubetas |
|---|---|---|
| 1 | Unidades | 170 90 802 2 24 45 75 66 |
| 2 | Decenas | 802 2 24 45 66 170 75 90 |
| 3 | Centenas | 2 24 45 66 75 90 170 802 |

Conteo del algoritmo: 3 pasadas, 24 distribuciones en cubetas (8 números x 3 pasadas), 0 comparaciones entre claves al distribuir y 7 comparaciones para hallar el mayor.

### Conceptos utilizados
- Algoritmos de ordenamiento por distribución (Radix Sort)
- Estructuras auxiliares: arreglo de colas (`Queue<int>`) como cubetas
- Procesamiento de dígitos con división entera y residuo (`/` y `%`)
- Arreglos y copia manual de arreglos
- Análisis de algoritmos mediante contadores de pasadas, distribuciones y comparaciones
- Programación Orientada a Objetos (Clases `PasoRadix`, `RadixSort`, `Program`)
- Colecciones genéricas (`Queue<T>`, `List<T>`) y propiedades (`get` y `private set`)
- Estructuras de control (`for`, `do-while`, `while`, `switch`, condicionales)
- Validación de entrada de datos (`int.TryParse` con `NumberStyles.None`)
- Generación de números aleatorios (`Random`)

---

## Programa 08 Ordenamiento de Registros de Ventas por Folio (Algoritmo Radix Sort)

### Descripción
Programa desarrollado en C# que genera o registra ventas, cada una con un folio numérico, una descripción y un monto, y las ordena por folio de forma ascendente mediante el algoritmo Radix Sort, implementado de forma manual sin emplear métodos de ordenamiento predefinidos del lenguaje. El algoritmo distribuye en cubetas el registro completo de cada venta según los dígitos de su folio, de modo que el folio, la descripción y el monto permanecen siempre asociados. El programa muestra el orden resultante antes y después de ordenar, verifica automáticamente que cada folio conserve sus datos, y explica las limitaciones de Radix Sort con claves negativas o no numéricas, rechazando al registrar los folios que el algoritmo no puede procesar e indicando el motivo, todo desde un menú en consola.

### Propósito didáctico
Aplicar Radix Sort a registros con una clave numérica, cuidando la asociación entre la clave y el resto de los datos, y comprender sus limitaciones para claves negativas o no numéricas.

### Lenguaje
C#

### IDE
Visual Studio

### Funcionalidades
- Generación de 2 a 100 ventas aleatorias con folios únicos de 1 a 99999, descripción y monto.
- Registro manual de ventas (folio, descripción y monto), con validación de folios repetidos.
- Rechazo de folios negativos, no numéricos, decimales o demasiado grandes, con un mensaje que explica por qué Radix Sort no puede procesarlos.
- Visualización de las ventas en el orden de registro.
- Ordenamiento ascendente por folio con Radix Sort.
- Visualización de la tabla antes y después del ordenamiento.
- Modo paso a paso: contenido de las cubetas y folios después de cada pasada.
- Conteo de pasadas, distribuciones y comparaciones.
- Verificación automática de la asociación folio-registro.
- Explicación de las limitaciones de Radix Sort (opción dedicada en el menú).
- Vaciado de las ventas con confirmación del usuario.

### Estructura del proyecto
- `Venta.cs`: clase que representa un registro de venta (folio, descripción y monto).
- `PasoRadix.cs`: clase que guarda el resultado de cada pasada (posición procesada, divisor, folios de cada cubeta y folios resultantes).
- `RadixSort.cs`: clase que implementa el algoritmo sobre registros y almacena los contadores y la traza del ordenamiento.
- `Program.cs`: menú principal, registro y validación de datos, verificación de la asociación y presentación de resultados.

### Análisis del algoritmo
- La clave de ordenamiento es el folio, pero a cada cubeta se envía la venta completa, por lo que el folio, la descripción y el monto nunca se separan.
- Se utiliza la variante LSD (Least Significant Digit) con 10 cubetas implementadas como colas (`Queue<Venta>`); el dígito de cada posición se obtiene con `(folio / divisor) % 10`.
- Al ser las cubetas colas (FIFO), el algoritmo es estable.
- El número de pasadas es igual al número de dígitos del folio mayor, y no se comparan folios entre sí al distribuir; las únicas comparaciones sirven para hallar el folio mayor.
- Se ordena una copia del arreglo de ventas, por lo que el orden de registro original se conserva.
- Limitaciones de Radix Sort con las claves:
  - Claves negativas: el signo no es un dígito; si se ignora, se ordena por valor absoluto. Se resuelve sumando el valor absoluto del menor para volver todas las claves no negativas (y restándolo al final) o separando negativos y positivos.
  - Claves no numéricas (letras o símbolos): no hay dígitos que repartir; se puede adaptar procesando carácter por carácter con más cubetas, pero las claves de distinta longitud requieren relleno.
  - Cantidad de dígitos: el costo crece con la longitud de la clave mayor.
  - Memoria auxiliar: requiere las cubetas además del arreglo original.
- Complejidad temporal: O(d · (n + k)), donde d es el número de dígitos del folio mayor, n la cantidad de ventas y k = 10.

### Ejemplo de ejecución
Para las ventas registradas en este orden: folio 1042 (Laptop, $12,500.00), folio 7 (Mouse, $250.50) y folio 305 (Teclado, $899.90):

| Pasada | Posición | Folios después de recoger las cubetas |
|---|---|---|
| 1 | Unidades | 1042 305 7 |
| 2 | Decenas | 305 7 1042 |
| 3 | Centenas | 7 1042 305 |
| 4 | Millares | 7 305 1042 |

Resultado ordenado por folio:

| Folio | Descripción | Monto |
|---|---|---|
| 7 | Mouse | $250.50 |
| 305 | Teclado | $899.90 |
| 1042 | Laptop | $12,500.00 |

Conteo del algoritmo: 4 pasadas, 12 distribuciones en cubetas (3 ventas x 4 pasadas), 0 comparaciones entre folios al distribuir y 2 comparaciones para hallar el folio mayor. La verificación folio-registro resulta correcta.

### Conceptos utilizados
- Algoritmos de ordenamiento por distribución (Radix Sort)
- Ordenamiento de registros con una clave numérica y conservación de datos asociados
- Limitaciones de Radix Sort: claves negativas y no numéricas
- Estructuras auxiliares: arreglo de colas (`Queue<Venta>`) como cubetas
- Arreglos con contador de elementos y copia manual de arreglos
- Análisis de algoritmos mediante contadores de pasadas, distribuciones y comparaciones
- Programación Orientada a Objetos (Clases `Venta`, `PasoRadix`, `RadixSort`, `Program`)
- Colecciones genéricas (`Queue<T>`, `List<T>`) y propiedades (`get` y `private set`)
- Estructuras de control (`for`, `do-while`, `while`, `switch`, condicionales)
- Validación de entrada de datos (`int.TryParse` con `NumberStyles.None`, `decimal.TryParse`)
- Formato numérico independiente de la configuración regional (`CultureInfo.InvariantCulture`)
- Generación de números aleatorios (`Random`)
