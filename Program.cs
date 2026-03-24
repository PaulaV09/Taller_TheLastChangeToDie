using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Collections;
using Frecuencia = Taller_TheLastChangeToDie.Frecuencia;
using Participante = Taller_TheLastChangeToDie.Participante;
using Taller = Taller_TheLastChangeToDie.Taller;
using InscripcionTaller = Taller_TheLastChangeToDie.InscripcionTaller;
using ResultadoRuta = Taller_TheLastChangeToDie.ResultadoRuta;
using Estudiante = Taller_TheLastChangeToDie.Estudiante;
class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== TALLER =====");
            Console.WriteLine("1. Ejercicio 1 - Filtrar datos");
            Console.WriteLine("2. Ejercicio 2 - Detectar numeros repetidos");
            Console.WriteLine("3. Ejercicio 3 - Generar contraseña aleatoria");
            Console.WriteLine("4. Ejercicio 4 - Frecuencia de caracteres");
            Console.WriteLine("5. Ejercicio 5 - Subconjunto con suma dada");
            Console.WriteLine("6. Ejercicio 6 - Permutaciones");
            Console.WriteLine("7. Ejercicio 7 - Signos equilibrados");
            Console.WriteLine("8. Ejercicio 8 - Anagramas");
            Console.WriteLine("9. Ejercicio 9 - Sistema de eventos");
            Console.WriteLine("10. Ejercicio 10 - Correos únicos");
            Console.WriteLine("11. Ejercicio 11 - Registro de estudiantes");
            Console.WriteLine("12. Ejercicio 12 - Números pares del 1 al 100");
            Console.WriteLine("13. Ejercicio 13 - Tabla de multiplicar");
            Console.WriteLine("14. Ejercicio 14 - Suma hasta 0");
            Console.WriteLine("15. Ejercicio 15 - Contador de números");
            Console.WriteLine("16. Ejercicio 16 - Mayor, menor y promedio");
            Console.WriteLine("17. Ejercicio 17 - Buscar nombre");
            Console.WriteLine("18. Ejercicio 18 - Filtrar números pares");
            Console.WriteLine("19. Ejercicio 19 - Registro de notas");
            Console.WriteLine("20. Ejercicio 20 - Menú interactivo");
            Console.WriteLine("21. Ejercicio 21 - Palabras únicas");
            Console.WriteLine("22. Ejercicio 22 - Registro de correos");
            Console.WriteLine("23. Ejercicio 23 - Números repetidos y únicos");
            Console.WriteLine("24. Ejercicio 24 - Inventario con ArrayList");
            Console.WriteLine("25. Ejercicio 25 - ArrayList con distintos tipos");
            Console.WriteLine("26. Ejercicio 26 - Múltiplos de 3");
            Console.WriteLine("27. Ejercicio 27 - Control de acceso");
            Console.WriteLine("28. Ejercicio 28 - Lista de compras");
            Console.WriteLine("29. Ejercicio 29 - Fibonacci con memoización");
            Console.WriteLine("30. Ejercicio 30 - Torre de Hanoi");
            Console.WriteLine("31. Ejercicio 31 - Backtracking para laberinto");
            Console.WriteLine("32. Ejercicio 32 - Dijkstra");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Ejercicio1();
                    break;

                case "2":
                    Ejercicio2();
                    break;

                case "3":
                    Ejercicio3();
                    break;

                case "4":
                    Ejercicio4();
                    break;

                case "5":
                    Ejercicio5();
                    break;

                case "6":
                    Ejercicio6();
                    break;

                case "7":
                    Ejercicio7();
                    break;

                case "8":
                    Ejercicio8();
                    break;

                case "9":
                    Ejercicio9();
                    break;

                case "10":
                    Ejercicio10();
                    break;

                case "11":
                    Ejercicio11();
                    break;

                case "12":
                    Ejercicio12();
                    break;

                case "13":
                    Ejercicio13();
                    break;

                case "14":
                    Ejercicio14();
                    break;

                case "15":
                    Ejercicio15();
                    break;

                case "16":
                    Ejercicio16();
                    break;

                case "17":
                    Ejercicio17();
                    break;

                case "18":
                    Ejercicio18();
                    break;

                case "19":
                    Ejercicio19();
                    break;

                case "20":
                    Ejercicio20();
                    break;

                case "21":
                    Ejercicio21();
                    break;

                case "22":
                    Ejercicio22();
                    break;

                case "23":
                    Ejercicio23();
                    break;

                case "24":
                    Ejercicio24();
                    break;

                case "25":
                    Ejercicio25();
                    break;

                case "26":
                    Ejercicio26();
                    break;

                case "27":
                    Ejercicio27();
                    break;

                case "28":
                    Ejercicio28();
                    break;

                case "29":
                    Ejercicio29();
                    break;

                case "30":
                    Ejercicio30();
                    break;

                case "31":
                    Ejercicio31();
                    break;

                case "32":
                    Ejercicio32();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Opción inválida");
                    break;
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
        }
    }

    static void Ejercicio1()
    {
        Console.WriteLine("Ejercicio 1: Filtrar datos en consola");

        List<string> filas = new List<string>
        {
            "Juan",
            "Maria",
            "Jose",
            "Pedro",
            "Ana",
            "Luis",
            "Sofia",
            "Carlos",
            "Marta",
            "Diego"
        };

        while (true)
        {
            Console.Write("\nEscribe un texto para filtrar (o escribe 'salir'): ");
            string busqueda = Console.ReadLine();

            if (busqueda.ToLower() == "salir")
            {
                break;
            }

            FilterTable(filas, busqueda);
        }
    }

    static void FilterTable(List<string> filas, string busqueda)
    {
        Console.WriteLine("\nResultados:");

        bool encontrado = false;

        foreach (string fila in filas)
        {
            if (fila.ToLower().Contains(busqueda.ToLower()))
            {
                Console.WriteLine(fila);
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("No se encontraron resultados.");
        }
    }

    static void Ejercicio2()
    {
        Console.WriteLine("Ejercicio 2: Detectar números repetidos");

        List<int> lista = new List<int>();

        while (true)
        {
            Console.Write("\nEscribe un número (o 'salir'): ");
            string input = Console.ReadLine();

            if (input.ToLower() == "salir")
            {
                break;
            }

            if (int.TryParse(input, out int numero))
            {
                lista.Add(numero);
            }
            else
            {
                Console.WriteLine("Entrada inválida. Intenta de nuevo.");
            }
        }

        int[] numeros = lista.ToArray();

        List<int> repetidos = ObtenerRepetidos(numeros);

        Console.WriteLine("\nNúmeros repetidos:");

        foreach (int num in repetidos)
        {
            Console.WriteLine(num);
        }
    }

    static List<int> ObtenerRepetidos(int[] arreglo)
    {
        List<int> repetidos = new List<int>();

        for (int i = 0; i < arreglo.Length; i++)
        {
            int contador = 0;

            for (int j = 0; j < arreglo.Length; j++)
            {
                if (arreglo[i] == arreglo[j])
                {
                    contador++;
                }
            }

            if (contador > 1 && !repetidos.Contains(arreglo[i]))
            {
                repetidos.Add(arreglo[i]);
            }
        }

        return repetidos;
    }

    static void Ejercicio3()
    {
        Console.WriteLine("Ejercicio 3: Generador de contraseñas");

        string password = GenerarPassword();

        Console.WriteLine($"\nContraseña generada: {password}");
    }

    static string GenerarPassword()
    {
        Random random = new Random();

        string mayus = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string minus = "abcdefghijklmnopqrstuvwxyz";
        string numeros = "0123456789";
        string especiales = "!@#$%&*?+=-/";

        string todos = mayus + minus + numeros + especiales;

        int longitud = random.Next(15, 88);

        List<char> password = new List<char>();

        password.Add(mayus[random.Next(mayus.Length)]);
        password.Add(minus[random.Next(minus.Length)]);
        password.Add(numeros[random.Next(numeros.Length)]);
        password.Add(especiales[random.Next(especiales.Length)]);

        for (int i = password.Count; i < longitud; i++)
        {
            password.Add(todos[random.Next(todos.Length)]);
        }

        return new string(password.ToArray());
    }

    static void Ejercicio4()
    {
        Console.WriteLine("Ejercicio 4: Frecuencia de caracteres");

        Console.Write("Ingrese un texto: ");
        string texto = Console.ReadLine();

        var resultado = ContarFrecuencias(texto);

        Console.WriteLine("\nResultado:");

        foreach (var item in resultado)
        {
            Console.WriteLine($"{{ Car = '{item.Car}', Veces = {item.Veces} }}");
        }
    }

    static List<Frecuencia> ContarFrecuencias(string texto)
    {
        Dictionary<char, int> conteo = new Dictionary<char, int>();

        texto = texto.ToLower();
        texto = QuitarTildes(texto);

        foreach (char c in texto)
        {
            if (char.IsLetterOrDigit(c))
            {
                if (conteo.ContainsKey(c))
                {
                    conteo[c]++;
                }
                else
                {
                    conteo[c] = 1;
                }
            }
        }

        List<Frecuencia> resultado = new List<Frecuencia>();

        foreach (var item in conteo)
        {
            resultado.Add(new Frecuencia
            {
                Car = item.Key,
                Veces = item.Value
            });
        }

        resultado.Sort((a, b) => a.Car.CompareTo(b.Car));

        return resultado;
    }

    static string QuitarTildes(string texto)
    {
        texto = texto.Replace("á", "a");
        texto = texto.Replace("é", "e");
        texto = texto.Replace("í", "i");
        texto = texto.Replace("ó", "o");
        texto = texto.Replace("ú", "u");

        return texto;
    }

    static void Ejercicio5()
    {
        Console.WriteLine("Ejercicio 5: Subconjunto con suma dada");

        List<int> lista = new List<int>();

        while (true)
        {
            Console.Write("\nEscribe un número (o 'salir' para no agregar mas numeros): ");
            string input = Console.ReadLine();

            if (input.ToLower() == "salir")
            {
                break;
            }

            if (int.TryParse(input, out int numero))
            {
                lista.Add(numero);
            }
            else
            {
                Console.WriteLine("Entrada inválida. Intenta de nuevo.");
            }
        }

        int[] numeros = lista.ToArray();

        Console.Write("\nIngrese la suma objetivo: ");
        int objetivo = int.Parse(Console.ReadLine());

        bool resultado = ExisteSuma(numeros, objetivo, 0);

        Console.WriteLine($"\n¿Existe subconjunto? {resultado}");
    }

    static bool ExisteSuma(int[] arr, int objetivo, int indice)
    {
        if (objetivo == 0)
            return true;

        if (indice >= arr.Length)
            return false;

        bool incluir = ExisteSuma(arr, objetivo - arr[indice], indice + 1);

        bool noIncluir = ExisteSuma(arr, objetivo, indice + 1);

        return incluir || noIncluir;
    }

    static void Ejercicio6()
    {
        Console.WriteLine("Ejercicio 6: Permutaciones");

        Console.Write("Ingrese una palabra: ");
        string texto = Console.ReadLine();

        Console.WriteLine("\nPermutaciones:");

        Permutar("", texto);
    }

    static void Permutar(string prefijo, string restante)
    {
        if (restante.Length == 0)
        {
            Console.WriteLine(prefijo);
            return;
        }

        for (int i = 0; i < restante.Length; i++)
        {
            char letra = restante[i];

            string nuevoRestante = restante.Remove(i, 1);

            Permutar(prefijo + letra, nuevoRestante);
        }
    }

    static void Ejercicio7()
    {
        Console.WriteLine("Ejercicio 7: Signos equilibrados");

        Console.Write("Ingrese una expresión: ");
        string texto = Console.ReadLine();

        int resultado = SimbEquilibrados(texto);

        Console.WriteLine($"\nResultado: {resultado}");
    }

    static int SimbEquilibrados(string texto)
    {
        List<char> pila = new List<char>();

        for (int i = 0; i < texto.Length; i++)
        {
            char c = texto[i];

            if (c == '(' || c == '[' || c == '{')
            {
                pila.Add(c);
            }

            else if (c == ')' || c == ']' || c == '}')
            {
                if (pila.Count == 0)
                    return i;

                char ultimo = pila[pila.Count - 1];
                pila.RemoveAt(pila.Count - 1);

                if (!EsPareja(ultimo, c))
                    return i;
            }
        }

        if (pila.Count > 0)
            return texto.Length;

        return -1;
    }

    static bool EsPareja(char apertura, char cierre)
    {
        return (apertura == '(' && cierre == ')') ||
               (apertura == '[' && cierre == ']') ||
               (apertura == '{' && cierre == '}');
    }

    static void Ejercicio8()
    {
        Console.WriteLine("Ejercicio 8: Anagramas");

        Console.Write("Palabra 1: ");
        string palabra1 = Console.ReadLine();

        Console.Write("Palabra 2: ");
        string palabra2 = Console.ReadLine();

        bool resultado = EsAnagrama(palabra1, palabra2);

        Console.WriteLine($"\n¿Son anagramas? {resultado}");
    }

    static bool EsAnagrama(string p1, string p2)
    {
        p1 = p1.Replace(" ", "").ToLower();
        p2 = p2.Replace(" ", "").ToLower();

        if (p1 == p2)
            return false;

        if (p1.Length != p2.Length)
            return false;

        char[] arr1 = p1.ToCharArray();
        char[] arr2 = p2.ToCharArray();

        Array.Sort(arr1);
        Array.Sort(arr2);

        for (int i = 0; i < arr1.Length; i++)
        {
            if (arr1[i] != arr2[i])
                return false;
        }

        return true;
    }

    static void Ejercicio9()
    {
        Console.WriteLine("Ejercicio 9: Sistema de eventos\n");


        var preregistrados = new HashSet<Participante>()
    {
        new Participante { Documento = "123", NombreCompleto = "Ana Torres", Email = "ana@gmail.com" },
        new Participante { Documento = "999", NombreCompleto = "Luis Díaz", Email = "LDiaz@correo.com" }
    };

        var registroManual = new HashSet<Participante>()
    {
        new Participante { Documento = "123", NombreCompleto = "Ana T.", Email = "anatorres@gmail.com" }
    };

        var invitadosVip = new HashSet<Participante>()
    {
        new Participante { Documento = "555", NombreCompleto = "Carlos Ruiz", Email = "carlos@correo.com", EsVip = true }
    };

        var listaNegra = new HashSet<Participante>()
    {
        new Participante { Documento = "555", NombreCompleto = "Carlos Ruiz", Email = "carlos@correo.com" }
    };

        var asistentesReales = new HashSet<Participante>()
    {
        new Participante { Documento = "123", NombreCompleto = "Ana Torres", Email = "ana@gmail.com" },
        new Participante { Documento = "888", NombreCompleto = "Persona X", Email = "x@correo.com" }
    };

        var autorizados = new HashSet<Participante>(preregistrados);
        autorizados.UnionWith(registroManual);
        autorizados.UnionWith(invitadosVip);
        autorizados.ExceptWith(listaNegra);

        var noAutorizados = new HashSet<Participante>(asistentesReales);
        noAutorizados.ExceptWith(autorizados);

        var ausentes = new HashSet<Participante>(autorizados);
        ausentes.ExceptWith(asistentesReales);

        var taller1 = new Taller
        {
            Nombre = "Microservicios",
            HoraInicio = new TimeOnly(9, 0),
            HoraFin = new TimeOnly(11, 0),
            Capacidad = 1
        };

        var taller2 = new Taller
        {
            Nombre = "Docker",
            HoraInicio = new TimeOnly(10, 0),
            HoraFin = new TimeOnly(12, 0),
            Capacidad = 1
        };

        var inscripciones = new List<InscripcionTaller>();
        var rechazados = new List<string>();

        // Intento de inscripción
        foreach (var p in asistentesReales)
        {
            // validar autorizado
            if (!autorizados.Contains(p))
            {
                rechazados.Add($"{p.NombreCompleto} -> No autorizado");
                continue;
            }

            // validar cupo
            if (inscripciones.Count(i => i.Taller == taller1) >= taller1.Capacidad)
            {
                rechazados.Add($"{p.NombreCompleto} -> Taller lleno");
                continue;
            }

            // validar cruce
            bool tieneCruce = inscripciones.Any(i =>
                i.Participante.Equals(p) &&
                SeCruzan(i.Taller, taller2)
            );

            if (tieneCruce)
            {
                rechazados.Add($"{p.NombreCompleto} -> Cruce de horario");
                continue;
            }

            inscripciones.Add(new InscripcionTaller
            {
                Participante = p,
                Taller = taller1
            });
        }


        Console.WriteLine("===== REPORTE =====");
        Console.WriteLine($"Autorizados: {autorizados.Count}");
        Console.WriteLine($"Asistentes: {asistentesReales.Count}");

        Console.WriteLine("\nNo autorizados:");
        foreach (var p in noAutorizados)
            Console.WriteLine($"- {p.NombreCompleto}");

        Console.WriteLine("\nAusentes:");
        foreach (var p in ausentes)
            Console.WriteLine($"- {p.NombreCompleto}");

        Console.WriteLine("\nRechazados:");
        foreach (var r in rechazados)
            Console.WriteLine($"- {r}");
    }

    static bool SeCruzan(Taller a, Taller b)
    {
        return a.HoraInicio < b.HoraFin && b.HoraInicio < a.HoraFin;
    }

    static void Ejercicio10()
    {
        Console.WriteLine("Ejercicio 10: Correos únicos\n");

        HashSet<string> correos = new HashSet<string>();

        while (true)
        {
            Console.Write("Ingrese un correo (o 'salir'): ");
            string email = Console.ReadLine();

            if (email.ToLower() == "salir")
                break;

            email = email.Trim().ToLower();

            if (correos.Add(email))
            {
                Console.WriteLine("Correo agregado correctamente.");
            }
            else
            {
                Console.WriteLine("El correo ya estaba registrado.");
            }
        }

        Console.WriteLine("\nCorreos registrados:");

        foreach (var correo in correos)
        {
            Console.WriteLine($"- {correo}");
        }
    }

    static void Ejercicio11()
    {
        Console.WriteLine("Ejercicio 11: Registro de estudiantes\n");

        HashSet<Estudiante> estudiantes = new HashSet<Estudiante>();

        while (true)
        {
            Console.Write("Ingrese código (o 'salir'): ");
            string codigo = Console.ReadLine();

            if (codigo.ToLower() == "salir")
                break;

            Console.Write("Ingrese nombre: ");
            string nombre = Console.ReadLine();

            var estudiante = new Estudiante
            {
                Codigo = codigo.Trim(),
                Nombre = nombre
            };

            if (estudiantes.Add(estudiante))
            {
                Console.WriteLine("Estudiante agregado correctamente.");
            }
            else
            {
                Console.WriteLine("El estudiante ya está registrado.");
            }
        }

        Console.WriteLine("\nEstudiantes registrados:");

        foreach (var e in estudiantes)
        {
            Console.WriteLine($"- Código: {e.Codigo} | Nombre: {e.Nombre}");
        }
    }

    static void Ejercicio12()
    {
        Console.WriteLine("Ejercicio 12: Números pares del 1 al 100\n");

        int contador = 0;

        for (int i = 1; i <= 100; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
                contador++;
            }
        }

        Console.WriteLine($"\nCantidad de números pares: {contador}");
    }

    static void Ejercicio13()
    {
        Console.WriteLine("Ejercicio 13: Tabla de multiplicar\n");

        Console.Write("Ingrese un número: ");
        int numero = int.Parse(Console.ReadLine());

        for (int i = 1; i <= 10; i++)
        {
            int resultado = numero * i;

            Console.WriteLine(numero + " x " + i + " = " + resultado);
        }
    }

    static void Ejercicio14()
    {
        Console.WriteLine("Ejercicio 14: Suma hasta 0\n");

        int suma = 0;

        while (true)
        {
            Console.Write("Ingrese un número (0 para salir): ");
            int numero = int.Parse(Console.ReadLine());

            if (numero == 0)
                break;

            suma += numero;
        }

        Console.WriteLine($"\nSuma total: {suma}");
    }

    static void Ejercicio15()
    {
        Console.WriteLine("Ejercicio 15: Contador de números\n");

        int positivos = 0;
        int negativos = 0;
        int ceros = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Ingrese el número {i}: ");
            int numero = int.Parse(Console.ReadLine());

            if (numero > 0)
            {
                positivos++;
            }
            else if (numero < 0)
            {
                negativos++;
            }
            else
            {
                ceros++;
            }
        }

        Console.WriteLine("\nResultados:");
        Console.WriteLine($"Positivos: {positivos}");
        Console.WriteLine($"Negativos: {negativos}");
        Console.WriteLine($"Ceros: {ceros}");
    }

    static void Ejercicio16()
    {
        Console.WriteLine("Ejercicio 16: Mayor, menor y promedio\n");

        List<int> numeros = new List<int>();

        for (int i = 1; i <= 8; i++)
        {
            Console.Write($"Ingrese el número {i}: ");
            int num = int.Parse(Console.ReadLine());
            numeros.Add(num);
        }

        int mayor = numeros[0];
        int menor = numeros[0];
        int suma = 0;

        foreach (int n in numeros)
        {
            if (n > mayor)
                mayor = n;

            if (n < menor)
                menor = n;

            suma += n;
        }

        double promedio = (double)suma / numeros.Count;

        Console.WriteLine($"\nMayor: {mayor}");
        Console.WriteLine($"Menor: {menor}");
        Console.WriteLine($"Promedio: {promedio}");
    }

    static void Ejercicio17()
    {
        Console.WriteLine("Ejercicio 17: Buscar nombre\n");

        List<string> nombres = new List<string>();

        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Ingrese el nombre {i}: ");
            string nombre = Console.ReadLine();

            nombres.Add(nombre.Trim().ToLower());
        }

        Console.Write("\nIngrese un nombre a buscar: ");
        string buscar = Console.ReadLine().Trim().ToLower();

        if (nombres.Contains(buscar))
        {
            Console.WriteLine("El nombre SÍ existe en la lista.");
        }
        else
        {
            Console.WriteLine("El nombre NO existe en la lista.");
        }
    }

    static void Ejercicio18()
    {
        Console.WriteLine("Ejercicio 18: Filtrar números pares\n");

        List<int> numeros = new List<int>();

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Ingrese el número {i}: ");
            int num = int.Parse(Console.ReadLine());
            numeros.Add(num);
        }

        List<int> pares = new List<int>();

        foreach (int n in numeros)
        {
            if (n % 2 == 0)
            {
                pares.Add(n);
            }
        }

        Console.WriteLine("\nNúmeros pares:");

        foreach (int p in pares)
        {
            Console.WriteLine(p);
        }
    }

    static void Ejercicio19()
    {
        Console.WriteLine("Ejercicio 19: Registro de notas\n");

        List<double> notas = new List<double>();

        while (true)
        {
            Console.Write("Ingrese una nota (-1 para salir): ");
            double nota = double.Parse(Console.ReadLine());

            if (nota == -1)
                break;

            notas.Add(nota);
        }

        if (notas.Count == 0)
        {
            Console.WriteLine("No se ingresaron notas.");
            return;
        }

        double suma = 0;
        int mayoresIgual3 = 0;

        foreach (double n in notas)
        {
            suma += n;

            if (n >= 3.0)
            {
                mayoresIgual3++;
            }
        }

        double promedio = suma / notas.Count;

        Console.WriteLine("\nNotas ingresadas:");
        foreach (double n in notas)
        {
            Console.WriteLine(n);
        }

        Console.WriteLine($"\nPromedio: {promedio}");
        Console.WriteLine($"Notas >= 3.0: {mayoresIgual3}");
    }

    static void Ejercicio20()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("===== MENÚ =====");
            Console.WriteLine("1. Saludar");
            Console.WriteLine("2. Mostrar fecha");
            Console.WriteLine("3. Calcular cuadrado");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");

            opcion = int.Parse(Console.ReadLine());

            Console.WriteLine();

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("¡Hola! Bienvenido al programa.");
                    break;

                case 2:
                    Console.WriteLine("Fecha simulada: 01/01/2025");
                    break;

                case 3:
                    Console.Write("Ingrese un número: ");
                    int num = int.Parse(Console.ReadLine());
                    Console.WriteLine($"Cuadrado: {num * num}");
                    break;

                case 4:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción inválida");
                    break;
            }

            if (opcion != 4)
            {
                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 4);
    }

    static void Ejercicio21()
    {
        Console.WriteLine("Ejercicio 21: Palabras únicas\n");

        HashSet<string> palabras = new HashSet<string>();

        for (int i = 1; i <= 8; i++)
        {
            Console.Write($"Ingrese la palabra {i}: ");
            string palabra = Console.ReadLine().Trim().ToLower();

            bool agregado = palabras.Add(palabra);

            if (!agregado)
            {
                Console.WriteLine("Palabra repetida, no se agregó.");
            }
        }

        Console.WriteLine("\nPalabras únicas:");

        foreach (var p in palabras)
        {
            Console.WriteLine(p);
        }

        Console.WriteLine($"\nCantidad de palabras únicas: {palabras.Count}");
    }

    static void Ejercicio22()
    {
        Console.WriteLine("Ejercicio 22: Registro de correos\n");

        HashSet<string> correos = new HashSet<string>();

        while (true)
        {
            Console.Write("Ingrese un correo (o 'salir'): ");
            string input = Console.ReadLine().Trim().ToLower();

            if (input == "salir")
                break;

            bool agregado = correos.Add(input);

            if (agregado)
            {
                Console.WriteLine("Correo agregado correctamente.");
            }
            else
            {
                Console.WriteLine("El correo ya está registrado.");
            }
        }

        Console.WriteLine("\nCorreos registrados:");

        foreach (var correo in correos)
        {
            Console.WriteLine("- " + correo);
        }
    }

    static void Ejercicio23()
    {
        Console.WriteLine("Ejercicio 23: Números repetidos y únicos\n");

        List<int> numeros = new List<int>();

        for (int i = 1; i <= 12; i++)
        {
            Console.Write($"Ingrese el número {i}: ");
            int num = int.Parse(Console.ReadLine());
            numeros.Add(num);
        }

        Console.WriteLine("\nNúmeros ingresados:");
        foreach (int n in numeros)
        {
            Console.WriteLine(n);
        }

        HashSet<int> unicos = new HashSet<int>(numeros);

        Console.WriteLine("\nNúmeros únicos:");
        foreach (int u in unicos)
        {
            Console.WriteLine(u);
        }

        Console.WriteLine($"\nCantidad de números únicos: {unicos.Count}");
    }

    static void Ejercicio24()
    {
        Console.WriteLine("Ejercicio 24: Inventario con ArrayList\n");

        ArrayList productos = new ArrayList();

        while (true)
        {
            Console.Write("Ingrese un producto (o 'salir'): ");
            string producto = Console.ReadLine();

            if (producto.ToLower() == "salir")
                break;

            productos.Add(producto);
        }

        Console.WriteLine("\nProductos registrados:");

        foreach (var item in productos)
        {
            Console.WriteLine(item);
        }
    }

    static void Ejercicio25()
    {
        Console.WriteLine("Ejercicio 25: ArrayList con distintos tipos\n");

        ArrayList datos = new ArrayList();

        datos.Add("Paula");
        datos.Add(22);
        datos.Add(1.63);
        datos.Add(true);

        Console.WriteLine("Contenido del ArrayList:\n");

        foreach (var item in datos)
        {
            Console.WriteLine($"Valor: {item} | Tipo: {item.GetType()}");
        }
    }

    static void Ejercicio26()
    {
        Console.WriteLine("Ejercicio 26: Múltiplos de 3\n");

        List<int> numeros = new List<int>();

        for (int i = 1; i <= 15; i++)
        {
            Console.Write($"Ingrese el número {i}: ");
            int num = int.Parse(Console.ReadLine());
            numeros.Add(num);
        }

        List<int> multiplos3 = new List<int>();

        foreach (int n in numeros)
        {
            if (n % 3 == 0)
            {
                multiplos3.Add(n);
            }
        }

        Console.WriteLine("\nLista original:");
        foreach (int n in numeros)
        {
            Console.WriteLine(n);
        }

        Console.WriteLine("\nMúltiplos de 3:");
        foreach (int m in multiplos3)
        {
            Console.WriteLine(m);
        }
    }

    static void Ejercicio27()
    {
        Console.WriteLine("Ejercicio 27: Control de acceso\n");

        HashSet<string> codigos = new HashSet<string>();

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Ingrese el código {i}: ");
            string codigo = Console.ReadLine().Trim().ToUpper();

            bool agregado = codigos.Add(codigo);

            if (agregado)
            {
                Console.WriteLine("Código registrado correctamente.");
            }
            else
            {
                Console.WriteLine("El código ya fue registrado.");
            }
        }

        Console.WriteLine("\nCódigos registrados:");

        foreach (var c in codigos)
        {
            Console.WriteLine(c);
        }
    }

    static void Ejercicio28()
    {
        List<string> productos = new List<string>();
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("===== LISTA DE COMPRAS =====");
            Console.WriteLine("1. Agregar producto");
            Console.WriteLine("2. Mostrar productos");
            Console.WriteLine("3. Eliminar producto");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");

            opcion = int.Parse(Console.ReadLine());

            Console.WriteLine();

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese el nombre del producto: ");
                    string producto = Console.ReadLine().Trim();
                    productos.Add(producto);
                    Console.WriteLine("Producto agregado.");
                    break;

                case 2:
                    Console.WriteLine("Lista de productos:");

                    if (productos.Count == 0)
                    {
                        Console.WriteLine("No hay productos.");
                    }
                    else
                    {
                        foreach (var p in productos)
                        {
                            Console.WriteLine("- " + p);
                        }
                    }
                    break;

                case 3:
                    Console.Write("Ingrese el producto a eliminar: ");
                    string eliminar = Console.ReadLine().Trim();

                    bool eliminado = productos.Remove(eliminar);

                    if (eliminado)
                    {
                        Console.WriteLine("Producto eliminado.");
                    }
                    else
                    {
                        Console.WriteLine("No se encontró el producto.");
                    }
                    break;

                case 4:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción inválida");
                    break;
            }

            if (opcion != 4)
            {
                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 4);
    }

    static void Ejercicio29()
    {
        Console.WriteLine("Ejercicio 29: Detectar duplicados\n");

        List<string> nombres = new List<string>();

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Ingrese el nombre {i}: ");
            string nombre = Console.ReadLine().Trim().ToLower();
            nombres.Add(nombre);
        }

        HashSet<string> vistos = new HashSet<string>();
        HashSet<string> duplicados = new HashSet<string>();

        foreach (string n in nombres)
        {
            if (!vistos.Add(n))
            {
                duplicados.Add(n);
            }
        }

        Console.WriteLine("\nNombres duplicados:");

        if (duplicados.Count == 0)
        {
            Console.WriteLine("No hay nombres repetidos.");
        }
        else
        {
            foreach (var d in duplicados)
            {
                Console.WriteLine(d);
            }
        }
    }

    static void Ejercicio30()
    {
        Console.WriteLine("Ejercicio 30: Gestión de edades\n");

        List<int> edades = new List<int>();

        while (true)
        {
            Console.Write("Ingrese una edad (-1 para salir): ");
            int edad = int.Parse(Console.ReadLine());

            if (edad == -1)
                break;

            edades.Add(edad);
        }

        if (edades.Count == 0)
        {
            Console.WriteLine("No se ingresaron edades.");
            return;
        }

        int suma = 0;
        int mayores = 0;
        int menores = 0;

        foreach (int e in edades)
        {
            suma += e;

            if (e >= 18)
                mayores++;
            else
                menores++;
        }

        double promedio = (double)suma / edades.Count;

        Console.WriteLine("\nResultados:");
        Console.WriteLine($"Cantidad de edades: {edades.Count}");
        Console.WriteLine($"Promedio: {promedio:F2}");
        Console.WriteLine($"Mayores de edad: {mayores}");
        Console.WriteLine($"Menores de edad: {menores}");
    }

    static void Ejercicio31()
    {
        Console.WriteLine("Ejercicio 31: Consolidador de números\n");

        List<int> lista1 = new List<int>();
        List<int> lista2 = new List<int>();

        Console.WriteLine("Ingrese 5 números para la lista 1:");
        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Número {i}: ");
            lista1.Add(int.Parse(Console.ReadLine()));
        }

        Console.WriteLine("\nIngrese 5 números para la lista 2:");
        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Número {i}: ");
            lista2.Add(int.Parse(Console.ReadLine()));
        }

        Console.WriteLine("\nLista 1:");
        foreach (var n in lista1)
            Console.WriteLine(n);

        Console.WriteLine("\nLista 2:");
        foreach (var n in lista2)
            Console.WriteLine(n);

        HashSet<int> todos = new HashSet<int>(lista1);
        todos.UnionWith(lista2);

        Console.WriteLine("\nValores únicos:");
        foreach (var t in todos)
            Console.WriteLine(t);

        int repetidos = 0;

        foreach (int n in lista1)
        {
            if (lista2.Contains(n))
            {
                repetidos++;
            }
        }

        Console.WriteLine($"\nCantidad de elementos repetidos entre listas: {repetidos}");
    }
    static void Ejercicio32()
    {
        Console.WriteLine("Ejercicio 32: Dijkstra\n");

        var grafo = CrearGrafo();

        Console.Write("Punto inicio: ");
        string inicio = Console.ReadLine().ToUpper();

        Console.Write("Punto destino: ");
        string destino = Console.ReadLine().ToUpper();

        var resultado = Dijkstra(grafo, inicio, destino);

        if (resultado == null)
        {
            Console.WriteLine("No existe ruta.");
            return;
        }

        Console.WriteLine("\nRuta de menor consumo:");
        Console.WriteLine(string.Join(" -> ", resultado.Ruta));

        Console.WriteLine($"Consumo total: {resultado.Costo}");
    }

    static Dictionary<string, Dictionary<string, int>> CrearGrafo()
    {
        return new Dictionary<string, Dictionary<string, int>>
    {
        { "A", new Dictionary<string, int> { { "B", 4 }, { "C", 2 } } },
        { "B", new Dictionary<string, int> { { "D", 5 } } },
        { "C", new Dictionary<string, int> { { "B", 1 }, { "D", 8 }, { "E", 10 } } },
        { "D", new Dictionary<string, int> { { "E", 2 }, { "F", 6 } } },
        { "E", new Dictionary<string, int> { { "F", 3 } } },
        { "F", new Dictionary<string, int>() }
    };
    }

    static ResultadoRuta Dijkstra(
    Dictionary<string, Dictionary<string, int>> grafo,
    string inicio,
    string destino)
    {
        var distancias = new Dictionary<string, int>();
        var anteriores = new Dictionary<string, string>();
        var visitados = new HashSet<string>();

        // Inicializar distancias
        foreach (var nodo in grafo.Keys)
        {
            distancias[nodo] = int.MaxValue;
        }

        distancias[inicio] = 0;

        while (true)
        {
            // Buscar el nodo no visitado con menor distancia
            string actual = null;
            int menorDistancia = int.MaxValue;

            foreach (var nodo in distancias)
            {
                if (!visitados.Contains(nodo.Key) && nodo.Value < menorDistancia)
                {
                    menorDistancia = nodo.Value;
                    actual = nodo.Key;
                }
            }

            if (actual == null)
                break;

            if (actual == destino)
                break;

            visitados.Add(actual);

            // Revisar vecinos
            foreach (var vecino in grafo[actual])
            {
                int nuevaDistancia = distancias[actual] + vecino.Value;

                if (nuevaDistancia < distancias[vecino.Key])
                {
                    distancias[vecino.Key] = nuevaDistancia;
                    anteriores[vecino.Key] = actual;
                }
            }
        }

        // Si no hay ruta
        if (!anteriores.ContainsKey(destino) && inicio != destino)
            return null;

        // Construir ruta
        var ruta = new List<string>();
        string nodoActual = destino;

        while (nodoActual != null)
        {
            ruta.Insert(0, nodoActual);

            if (anteriores.ContainsKey(nodoActual))
                nodoActual = anteriores[nodoActual];
            else
                break;
        }

        return new ResultadoRuta
        {
            Ruta = ruta,
            Costo = distancias[destino]
        };
    }
}