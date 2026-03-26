# Ejercicios de Práctica en C#

Este proyecto contiene una colección de 32 ejercicios en C# diseñados para practicar conceptos fundamentales y avanzados de programación en consola. Cada ejercicio está implementado en su propia carpeta con un proyecto independiente de .NET.

## Prerrequisitos

- [.NET SDK](https://dotnet.microsoft.com/download) instalado en tu sistema.
- Un editor de código como Visual Studio Code, Visual Studio o cualquier IDE compatible con C#.

## Estructura del Proyecto

Cada ejercicio tiene su propia carpeta (Ejercicio1, Ejercicio2, ..., Ejercicio32), que incluye:
- `Program.cs`: El código fuente del ejercicio.
- `EjercicioX.csproj`: Archivo de proyecto de .NET.
- `EjercicioX.sln`: Archivo de solución (en algunos casos).
- `bin/` y `obj/`: Carpetas generadas por la compilación.

## Lista de Ejercicios

### 1. Filtrar datos en consola
Implementa una función `FilterTable()` que filtra filas de una tabla según un texto de búsqueda, sin distinguir mayúsculas y minúsculas.

### 2. Detectar números repetidos en un arreglo
Crea una función que recibe un arreglo de números enteros y devuelve los valores repetidos, sin modificar el arreglo original.

### 3. Generador de contraseñas seguras
Genera contraseñas aleatorias que cumplan con requisitos de longitud, mayúsculas, minúsculas, dígitos y caracteres especiales.

### 4. Contar frecuencia de caracteres en una cadena
Calcula la frecuencia de caracteres alfanuméricos en una cadena, ordenada alfabéticamente, sin diferenciar mayúsculas y tildes.

### 5. Verificar si existe un subconjunto con suma dada
Implementa una función recursiva que determina si existe un subconjunto de números que sume exactamente un valor objetivo.

### 6. Generar permutaciones de una cadena
Genera todas las permutaciones posibles de los caracteres de una cadena.

### 7. Verificar signos de agrupamiento equilibrados
Analiza expresiones con paréntesis, corchetes y llaves para verificar que estén correctamente emparejados y anidados.

### 8. Determinar si dos palabras son anagramas
Verifica si dos palabras son anagramas, considerando las mismas letras en la misma cantidad, pero no idénticas.

### 9. Sistema de conciliación de asistentes y talleres para un evento tecnológico
Construye un sistema que consolida participantes de diferentes fuentes, valida autorizaciones y gestiona inscripciones a talleres usando `HashSet<T>` con objetos personalizados.

### 10. Validar correos electrónicos sin duplicados usando `HashSet`
Registra correos electrónicos únicos en un `HashSet<string>`, evitando duplicados.

### 11. Control de estudiantes registrados con `HashSet`
Registra estudiantes únicos en un `HashSet<Estudiante>`, detectando duplicados por código.

### 12. Números pares del 1 al 100
Muestra todos los números pares del 1 al 100 y cuenta cuántos hay.

### 13. Tabla de multiplicar personalizada
Solicita un número y muestra su tabla de multiplicar del 1 al 10.

### 14. Suma de números hasta que el usuario escriba 0
Acumula la suma de números ingresados hasta que se ingrese 0.

### 15. Contador de positivos, negativos y ceros
Cuenta cuántos de 10 números son positivos, negativos o cero.

### 16. Mayor y menor de una lista de números
Guarda 8 números en una `List<int>` y muestra el mayor, menor y promedio.

### 17. Lista de nombres y búsqueda
Crea una lista de 5 nombres y busca si un nombre dado existe.

### 18. Eliminar números impares de una lista
Crea una lista de 10 números y genera otra con solo los pares.

### 19. Registro de notas y cálculo de promedio
Registra notas en una `List<double>` hasta -1 y calcula promedio y notas >= 3.0.

### 20. Menú básico con estructuras de control
Implementa un menú con opciones para saludar, mostrar fecha, calcular cuadrado y salir.

### 21. Palabras únicas con `HashSet`
Registra 8 palabras en un `HashSet<string>` y muestra las únicas.

### 22. Registro de correos sin repetidos
Registra correos en un `HashSet<string>` hasta "salir", evitando duplicados.

### 23. Números repetidos y únicos
Registra 12 números en una lista y muestra únicos usando `HashSet<int>`.

### 24. Inventario simple con `ArrayList`
Guarda productos en un `ArrayList` y muestra la lista.

### 25. `ArrayList` con mezcla de tipos
Almacena diferentes tipos de datos en un `ArrayList` y muestra cada uno con su tipo.

### 26. Filtrar múltiplos de 3 en una lista
Registra 15 números y filtra los múltiplos de 3.

### 27. Control de acceso con `HashSet`
Registra 10 códigos de estudiantes en un `HashSet<string>`.

### 28. Lista de compras con menú
Gestiona una lista de compras con menú para agregar, mostrar, eliminar y salir.

### 29. Detectar duplicados en nombres
Registra 10 nombres y detecta duplicados usando `HashSet<string>`.

### 30. Gestión de edades
Registra edades hasta -1 y calcula estadísticas.

### 31. Consolidador de números
Combina dos listas de números y muestra únicos y repetidos.

### 32. Sistema de optimización de rutas para entrega de paquetes
Implementa el algoritmo de Dijkstra para encontrar la ruta de menor consumo de combustible en un grafo.

## Cómo Ejecutar un Ejercicio

1. Navega a la carpeta del ejercicio deseado, por ejemplo:
   ```
   cd Ejercicio1
   ```

2. Restaura las dependencias (si es necesario):
   ```
   dotnet restore
   ```

3. Ejecuta el programa:
   ```
   dotnet run
   ```

Cada ejercicio es independiente y puede ejecutarse por separado.

## Detalles Completos

Para descripciones detalladas de cada ejercicio, incluyendo ejemplos y requisitos específicos, consulta el archivo adjunto `TallerCSharp_TheLastChangeToDie.md`.

## Contribuciones

Si deseas contribuir, puedes implementar ejercicios adicionales o mejorar los existentes. Asegúrate de seguir la estructura de carpetas y documentar los cambios.

## Licencia

Este proyecto es para fines educativos. Siéntete libre de usarlo y modificarlo.