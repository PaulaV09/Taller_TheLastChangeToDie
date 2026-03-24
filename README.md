# **🧠 Taller Completo de Programación en C# (.NET Console)**

## **📌 Descripción**

Este proyecto contiene el desarrollo de **32 ejercicios prácticos en C#**, implementados en una aplicación de consola.

El objetivo del taller es fortalecer las bases de programación desde un enfoque progresivo, abarcando:

- lógica de programación
- estructuras de control
- estructuras de datos
- colecciones
- algoritmos
- recursividad

El programa está diseñado con un **menú interactivo** que permite ejecutar cada ejercicio de forma independiente.

------

## **⚙️ Tecnologías utilizadas**

- **Lenguaje:** C#
- **Framework:** .NET (Console Application)
- **Entorno de desarrollo:** Visual Studio Code

------

## **▶️ Ejecución del proyecto**

1. Abrir la carpeta del proyecto
2. Ejecutar en terminal:

```
dotnet run
```

3. Seleccionar el ejercicio desde el menú en consola

------

## **📁 Estructura del proyecto**

El proyecto está organizado de forma simple y clara:

- Program.cs
  - Contiene el **menú principal**
  - Contiene todos los métodos EjercicioX()

Ejemplo:

```
static void Ejercicio1() { }
static void Ejercicio2() { }
...
static void Ejercicio32() { }
```

------

## **📚 Temas abordados**

### **🔹 1. Estructuras de control**

Se trabajaron las bases de la programación:

- if, else
- switch
- ciclos for, while, do-while
- condiciones de salida (break, continue)

📌 Aplicado en:

- validaciones de datos
- menús interactivos
- control de flujo del programa

------

### **🔹 2. Colecciones dinámicas**

Se utilizaron diferentes tipos de colecciones:

#### **✔** **List<T>**

- Almacenamiento dinámico de datos
- Recorridos con foreach
- Métodos como Add, Remove, Contains

#### **✔** **HashSet<T>**

- Manejo de datos **únicos**
- Eliminación automática de duplicados
- Operaciones de conjuntos:
  - UnionWith()
  - IntersectWith()
  - ExceptWith()

#### **✔** **ArrayList**

- Colección no genérica
- Permite múltiples tipos de datos
- Uso de GetType() para identificar tipos

------

### **🔹 3. Manipulación y validación de datos**

Se implementaron procesos como:

- filtrado de información
- búsqueda de elementos
- normalización de texto (ToLower(), Trim())
- validación de entradas del usuario

------

### **🔹 4. Lógica de programación**

Se resolvieron problemas como:

- detección de duplicados
- conteo de frecuencias
- comparación entre listas
- cálculo de promedios y acumuladores
- clasificación de datos

------

### **🔹 5. Recursividad**

Se introdujo el concepto de **funciones recursivas**, donde una función se llama a sí misma para resolver un problema.

📌 Aplicaciones en el taller:

- verificación de subconjuntos con suma dada
- generación de permutaciones
- algoritmos de ordenamiento (como Quick Sort y Merge Sort)



💡 Idea clave:

> Dividir el problema en subproblemas más pequeños hasta llegar a un caso base.

------

### **🔹 6. Algoritmos sobre grafos**

Se implementó el algoritmo de:

### **✔ Dijkstra**

Para encontrar la **ruta de menor costo** en un grafo ponderado.

📌 Aplicación:

- optimización de rutas
- cálculo de caminos mínimos

------

### **🔹 7. Modelado de datos**

Se trabajó con clases personalizadas para representar información:

- objetos con propiedades
- uso de Equals() y GetHashCode()
- implementación de identidad lógica

📌 Aplicado en:

- participantes
- estudiantes
- sistemas de registro

------

### **🔹 8. Operaciones con conjuntos**

Se aplicaron operaciones matemáticas sobre colecciones:

- unión
- intersección
- diferencia

Esto permitió resolver problemas como:

- detección de duplicados
- comparación entre listas
- consolidación de información

------

## **🧠 Conceptos clave aprendidos**

### **✔ Diferencia entre estructuras**

| **Estructura** | **Permite duplicados** | **Tipo**    |
| -------------- | ---------------------- | ----------- |
| List           | Sí                     | Genérica    |
| HashSet        | No                     | Genérica    |
| ArrayList      | Sí                     | No genérica |

------

### **✔ Detección eficiente de duplicados**

```
if (!set.Add(elemento))
{
    // Elemento duplicado
}
```

------

### **✔ Recursividad**

```
// Caso base
if (condicion)
    return;

// Llamada recursiva
Funcion(menorProblema);
```

------

### **✔ Operaciones de conjuntos**

```
set1.UnionWith(set2);
set1.IntersectWith(set2);
set1.ExceptWith(set2);
```

------

## **📊 Conclusión**

Este taller permitió desarrollar una base sólida en programación con C#, abordando desde conceptos básicos hasta estructuras y algoritmos más avanzados.

Se fortalecieron habilidades como:

- pensamiento lógico
- resolución de problemas
- uso eficiente de colecciones
- implementación de algoritmos

------

## **✨ Autor**

**Paula Andrea Viviescas Jaimes**

Ingeniera de Sistemas 💻