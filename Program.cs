using System;

class RegistroAcademico
{
    static void Main()
    {
        int opcion = 0;
        int contador = 0;

        string[] carnets = new string[50];
        string[] nombres = new string[50];
        string[] carreras = new string[50];
        string[] facultades = new string[50];
        string[] generos = new string[50];

        double[,] notas = new double[50, 12];
        int[,] asistencia = new int[50, 3];

        nombres[0] = "Diego Villanueva"; carnets[0] = "DV01"; carreras[0] = "Sistemas"; facultades[0] = "Ingenieria"; generos[0] = "M";
        notas[0, 0] = 8; notas[0, 1] = 8; notas[0, 2] = 8; notas[0, 3] = 8;
        notas[0, 4] = 8; notas[0, 5] = 8; notas[0, 6] = 8; notas[0, 7] = 8;
        notas[0, 8] = 8; notas[0, 9] = 8; notas[0, 10] = 8; notas[0, 11] = 8;
        asistencia[0, 0] = 1; asistencia[0, 1] = 0; asistencia[0, 2] = 1;
        contador++;

        nombres[1] = "Adriana Martinez"; carnets[1] = "AM02"; carreras[1] = "Industrial"; facultades[1] = "Ingenieria"; generos[1] = "F";
        notas[1, 0] = 4; notas[1, 1] = 5; notas[1, 2] = 4; notas[1, 3] = 5;
        notas[1, 4] = 4; notas[1, 5] = 5; notas[1, 6] = 4; notas[1, 7] = 5;
        notas[1, 8] = 4; notas[1, 9] = 5; notas[1, 10] = 4; notas[1, 11] = 5;
        asistencia[1, 0] = 1; asistencia[1, 1] = 2; asistencia[1, 2] = 1;
        contador++;

        nombres[2] = "Gabriela Vanegas"; carnets[2] = "GV03"; carreras[2] = "Negocios Internacionales"; facultades[2] = "Ciencias Empresariales"; generos[2] = "F";
        notas[2, 0] = 10; notas[2, 1] = 9; notas[2, 2] = 10; notas[2, 3] = 10;
        notas[2, 4] = 9; notas[2, 5] = 10; notas[2, 6] = 10; notas[2, 7] = 9;
        notas[2, 8] = 10; notas[2, 9] = 10; notas[2, 10] = 9; notas[2, 11] = 10;
        asistencia[2, 0] = 0; asistencia[2, 1] = 0; asistencia[2, 2] = 0;
        contador++;

        nombres[3] = "Justin Martinez"; carnets[3] = "JM04"; carreras[3] = "Contabilidad"; facultades[3] = "Ciencias Empresariales"; generos[3] = "M";
        notas[3, 0] = 7; notas[3, 1] = 7; notas[3, 2] = 7; notas[3, 3] = 7;
        notas[3, 4] = 7; notas[3, 5] = 7; notas[3, 6] = 7; notas[3, 7] = 7;
        notas[3, 8] = 7; notas[3, 9] = 7; notas[3, 10] = 7; notas[3, 11] = 7;
        asistencia[3, 0] = 4; asistencia[3, 1] = 4; asistencia[3, 2] = 3;
        contador++;

        do
        {
            Console.WriteLine("BIENVENIDO A REGISTRO ACADEMICO");
            Console.WriteLine("1.Registrar alumno/a");
            Console.WriteLine("2.Ver alumno/a");
            Console.WriteLine("3.Modificar notas");
            Console.WriteLine("4.Modificar asistencia");
            Console.WriteLine("5.Eliminar estudiante");
            Console.WriteLine("6.Reportes");
            Console.WriteLine("7. Salir");


            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                opcion = 0;
            }
            switch (opcion)
            { 
                case 1:
                    if (contador < 50)
                    {
                        Console.WriteLine("Registrar alumno");
                        Console.WriteLine("Ingrese el nombre");
                        nombres[contador] = Console.ReadLine();

                        Console.WriteLine("Ingrese el carnet");
                        carnets[contador] = Console.ReadLine();

                        Console.WriteLine("Ingrese la carrera");
                        carreras[contador] = Console.ReadLine();

                        Console.WriteLine("Ingrese la facultad");
                        facultades[contador] = Console.ReadLine();

                        Console.WriteLine("Ingrese genero (M o F)");
                        generos[contador] = Console.ReadLine();

                        int posicionNota = 0;
                        for (int periodo = 1; periodo <= 3; periodo++)
                        {
                            for (int n = 1; n <= 4; n++)
                            {
                                double notaIngresada;
                                Console.WriteLine($"Ingrese la nota {n} del periodo {periodo}:");

                                while (!double.TryParse(Console.ReadLine(), out notaIngresada) || notaIngresada < 0 || notaIngresada > 10)
                                {
                                    Console.WriteLine("Nota invalida. Ingrese un numero entre 0 y 10:");
                                }
                                notas[contador, posicionNota] = notaIngresada;
                                posicionNota++;
                            }

                            int faltasIngresadas;
                            Console.WriteLine($"Ingrese el numero de faltas en el periodo {periodo}:");

                            // la asistencia debe ser mayor que 0 

                            while (!int.TryParse(Console.ReadLine(), out faltasIngresadas) || faltasIngresadas < 0)
                            {
                                Console.WriteLine("Faltas invalidas. Ingrese un numero valido:");
                            }
                            asistencia[contador, periodo - 1] = faltasIngresadas;
                        }
                        contador++;
                        Console.WriteLine("Estudiante registrado");
                    }
                    else
                    {
                        Console.WriteLine("No hay cupo disponible");
                    }
                    break;

                case 2:
                    Console.WriteLine("Ver estudiante");
                    Console.WriteLine("Ingrese el carnet del estudiante");
                    string carnetBuscar = Console.ReadLine();
                    bool encontrado2 = false;

                    for (int i = 0; i < contador; i++)
                    {
                        if (carnets[i] == carnetBuscar)
                        {
                            encontrado2 = true;
                            Console.WriteLine($"Nombre: {nombres[i]}");
                            Console.WriteLine($"Carnet: {carnets[i]}");
                            Console.WriteLine($"Carrera: {carreras[i]}");
                            Console.WriteLine($"Facultad: {facultades[i]}");
                            Console.WriteLine($"Genero: {generos[i]}");

                            Console.WriteLine("Notas:");
                            int pos = 0;
                            for (int p = 1; p <= 3; p++)
                            {
                                Console.WriteLine($"Periodo {p}:");
                                for (int n = 1; n <= 4; n++)
                                {
                                    Console.WriteLine($"Nota {n}: {notas[i, pos]}");
                                    pos++;
                                }
                            }

                            Console.WriteLine("Faltas:");
                            for (int p = 1; p <= 3; p++)
                            {
                                Console.WriteLine($"Periodo {p}: {asistencia[i, p - 1]}");
                            }
                            break;
                        }
                    }

                    if (encontrado2 == false)
                    {
                        Console.WriteLine("Estudiante no encontrado");
                    }
                    break;

                case 3:
                    Console.WriteLine("Modificar notas");
                    Console.WriteLine("Ingrese el carnet del estudiante");
                    string carnetModNota = Console.ReadLine();
                    bool encontrado3 = false;

                    for (int i = 0; i < contador; i++)
                    {
                        if (carnets[i] == carnetModNota)
                        {
                            encontrado3 = true;
                            Console.WriteLine("Ingrese el numero de nota que desea cambiar (1 a 12)");
                            int numNota;

                            // el n de notas debe ser de 0 a 12

                            if (int.TryParse(Console.ReadLine(), out numNota) && numNota >= 1 && numNota <= 12)
                            {
                                Console.WriteLine($"La nota actual es {notas[i, numNota - 1]}");
                                Console.WriteLine("Ingrese la nueva nota");

                                double nuevaNota;
                                while (!double.TryParse(Console.ReadLine(), out nuevaNota) || nuevaNota < 0 || nuevaNota > 10)
                                {
                                    Console.WriteLine("Nota invalida. Ingrese un numero entre 0 y 10:");
                                }

                                notas[i, numNota - 1] = nuevaNota;
                                Console.WriteLine("Nota modificada con exito");
                            }
                            else
                            {
                                Console.WriteLine("Numero de nota invalido (Debe ser entre 1 y 12)");
                            }
                            break;
                        }
                    }

                    if (encontrado3 == false)
                    {
                        Console.WriteLine("Estudiante no encontrado");
                    }
                    break;

                case 4:
                    Console.WriteLine("Modificar asistencia");
                    Console.WriteLine("Ingrese el carnet del estudiante");
                    string carnetModAsis = Console.ReadLine();
                    bool encontrado4 = false;

                    for (int i = 0; i < contador; i++)
                    {
                        if (carnets[i] == carnetModAsis)
                        {
                            encontrado4 = true;
                            Console.WriteLine("Ingrese el periodo a modificar (1 a 3)");
                            int p;

                            // periodos
                            if (int.TryParse(Console.ReadLine(), out p) && p >= 1 && p <= 3)
                            {
                                Console.WriteLine($"Las faltas actuales son {asistencia[i, p - 1]}");
                                Console.WriteLine("Ingrese el nuevo numero de faltas");

                                int nuevasFaltas;
                                while (!int.TryParse(Console.ReadLine(), out nuevasFaltas) || nuevasFaltas < 0)
                                {
                                    Console.WriteLine("Numero invalido. Ingrese un numero de faltas valido:");
                                }

                                asistencia[i, p - 1] = nuevasFaltas;
                                Console.WriteLine("Asistencia modificada con exito");
                            }
                            else
                            {
                                Console.WriteLine("Periodo invalido (Debe ser entre 1 y 3)");
                            }
                            break;
                        }
                    }

                    if (encontrado4 == false)
                    {
                        Console.WriteLine("Estudiante no encontrado");
                    }
                    break;

                case 5:
                    Console.WriteLine("Eliminar estudiante");
                    Console.WriteLine("Ingrese el carnet del estudiante a eliminar");
                    string carnetEliminar = Console.ReadLine();
                    bool encontrado5 = false;

                    for (int i = 0; i < contador; i++)
                    {
                        if (carnets[i] == carnetEliminar)
                        {
                            encontrado5 = true;

                            carnets[i] = carnets[contador - 1];
                            nombres[i] = nombres[contador - 1];
                            carreras[i] = carreras[contador - 1];
                            facultades[i] = facultades[contador - 1];
                            generos[i] = generos[contador - 1];

                            for (int col = 0; col < 12; col++)
                            {
                                notas[i, col] = notas[contador - 1, col];
                            }

                            for (int col = 0; col < 3; col++)
                            {
                                asistencia[i, col] = asistencia[contador - 1, col];
                            }

                            contador--;
                            Console.WriteLine("Estudiante eliminado");
                            break;
                        }
                    }

                    if (encontrado5 == false)
                    {
                        Console.WriteLine("Estudiante no encontrado");
                    }
                    break;

                case 6:
                    Console.WriteLine("Reportes");

                    if (contador == 0)
                    {
                        Console.WriteLine("No hay estudiantes registrados");
                    }
                    else
                    {
                        double sumaGeneral = 0;
                        int aprobados = 0;
                        int reprobados = 0;

                        double sumaFemeninas = 0;
                        int totalFemeninas = 0;

                        double sumaMasculinos = 0;
                        int totalMasculinos = 0;

                        double notaMasAlta = -1;
                        string mejorEstudiante = "";
                        string carreraNotaMasAlta = "";

                        double notaMasBaja = 11;
                        string peorEstudiante = "";
                        string carreraNotaMasBaja = "";

                        for (int i = 0; i < contador; i++)
                        {
                            double sumaNotas = 0;
                            for (int n = 0; n < 12; n++)
                            {
                                sumaNotas += notas[i, n];
                            }

                            double promedio = sumaNotas / 12.0;
                            sumaGeneral += promedio;

                            int totalFaltas = 0;
                            for (int p = 0; p < 3; p++)
                            {
                                totalFaltas += asistencia[i, p];
                            }

                            if (promedio >= 6.0 && totalFaltas <= 9)
                            {
                                aprobados++;
                            }
                            else
                            {
                                reprobados++;
                            }

                            if (generos[i] == "F" || generos[i] == "f")
                            {
                                sumaFemeninas += promedio;
                                totalFemeninas++;
                            }
                            if (generos[i] == "M" || generos[i] == "m")
                            {
                                sumaMasculinos += promedio;
                                totalMasculinos++;
                            }

                            if (promedio > notaMasAlta)
                            {
                                notaMasAlta = promedio;
                                mejorEstudiante = nombres[i];
                                carreraNotaMasAlta = carreras[i];
                            }

                            if (promedio < notaMasBaja)
                            {
                                notaMasBaja = promedio;
                                peorEstudiante = nombres[i];
                                carreraNotaMasBaja = carreras[i];
                            }
                        }

                        Console.WriteLine($"Promedio general de estudiantes: {sumaGeneral / contador}");
                        Console.WriteLine($"Cantidad de aprobados: {aprobados}");
                        Console.WriteLine($"Cantidad de reprobados: {reprobados}");
                        Console.WriteLine($"Porcentaje de aprobados: {(aprobados * 100) / contador}%");

                        Console.WriteLine($"Mejor estudiante: {mejorEstudiante} con promedio de {notaMasAlta}");
                        Console.WriteLine($"Carrera con la nota mas alta: {carreraNotaMasAlta}");

                        Console.WriteLine($"Peor estudiante: {peorEstudiante} con promedio de {notaMasBaja}");
                        Console.WriteLine($"Carrera con la nota mas baja: {carreraNotaMasBaja}");

                        if (totalFemeninas > 0)
                        {
                            Console.WriteLine($"Promedio de señoritas: {sumaFemeninas / totalFemeninas}");
                        }
                        if (totalMasculinos > 0)
                        {
                            Console.WriteLine($"Promedio de varones: {sumaMasculinos / totalMasculinos}");
                        }

                        Console.WriteLine("Ranking de promedios por estudiante:");
                        for (int i = 0; i < contador; i++)
                        {
                            double sumaNotas = 0;
                            for (int n = 0; n < 12; n++)
                            {
                                sumaNotas += notas[i, n];
                            }
                            double prom = sumaNotas / 12.0;
                            Console.WriteLine($"Estudiante: {nombres[i]} - Carnet: {carnets[i]} - Carrera: {carreras[i]} - Facultad: {facultades[i]} - Promedio: {prom}");
                        }

                        Console.WriteLine("Estudiantes por carrera y facultad:");
                        for (int i = 0; i < contador; i++)
                        {
                            Console.WriteLine($"El estudiante {nombres[i]} esta en la carrera {carreras[i]} de la facultad {facultades[i]}");
                        }
                    }
                    break;

                case 7:
                    Console.WriteLine("Saliendo del programa");
                    break;

                default:
                    Console.WriteLine("Opcion no valida");
                    break;
            }

        } while (opcion != 7);
    }
}