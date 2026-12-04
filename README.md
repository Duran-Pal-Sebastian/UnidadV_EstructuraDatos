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
