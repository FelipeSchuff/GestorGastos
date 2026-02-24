using GestorGastos;
using ClosedXML.Excel;

bool ejecutando = true;

Console.WriteLine("=== SISTEMA FINANCIERO ===");

while (ejecutando)
{
    Console.WriteLine("\n¿Qué deseas hacer?");
    Console.WriteLine("1. Agregar un nuevo gasto ");
    Console.WriteLine("2. Eliminar un gasto");
    Console.WriteLine("3. Editar un gasto");
    Console.WriteLine("4. Ver historial de gastos");
    Console.WriteLine("5. Exportar a Excel");
    Console.WriteLine("6. Salir del sistema");
    Console.Write("Elige una opción (1, 2, 3, 4, 5 o 6): ");

    string opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            Console.WriteLine("\n--- REGISTRAR NUEVO GASTO ---");
            Gasto gastonuevo = new Gasto();
            gastonuevo.Fecha = DateTime.Now;

            Console.Write("Ingrese la descripción: ");
            gastonuevo.Descripcion = Console.ReadLine();

            Console.Write("Ingrese el monto: ");
            gastonuevo.Monto = decimal.Parse(Console.ReadLine());

            Console.Write("Ingrese la categoría (Ej: Comida, Transporte, Inversión): ");
            gastonuevo.Categoria = Console.ReadLine();

            // Abrimos el puente solo para guardar
            using (ApplicationDbContext context = new ApplicationDbContext())
            {
                context.Gastos.Add(gastonuevo);
                context.SaveChanges();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("¡Gasto guardado en la base de datos con éxito!");
                Console.ResetColor();
            }
            break;

        case "2":
            Console.WriteLine("\n--- ELIMINAR GASTO ---");
            Console.Write("Ingresa el ID del gasto que deseas eliminar: ");

            // Leemos el ID que el usuario quiere borrar
            int idEliminar = int.Parse(Console.ReadLine());

            using (ApplicationDbContext context = new ApplicationDbContext())
            {
                // Buscamos el ID
                Gasto gastoAEliminar = context.Gastos.Find(idEliminar);

                // VERIFICAR: Si es distinto de nulo, significa que sí lo encontró
                if (gastoAEliminar != null)
                {
                    // Le mostramos al usuario qué estamos a punto de borrar
                    Console.WriteLine($"Borrando: {gastoAEliminar.Descripcion} (${gastoAEliminar.Monto})...");

                    // DESTRUIR: Lo quitamos de la fila y guardamos los cambios
                    context.Gastos.Remove(gastoAEliminar);
                    context.SaveChanges();

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("¡Gasto eliminado correctamente de la base de datos!");
                    Console.ResetColor();
                }
                else
                {
                    // Si nos devolvió null, es porque ese ID no existe
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Error: No se encontró ningún gasto con el ID {idEliminar}.");
                    Console.ResetColor();
                }
            }
            break;

        case "3":
            Console.WriteLine("\n--- EDITAR GASTO ---");
            Console.Write("Ingresa el ID del gasto que deseas editar: ");

            int idEditar = int.Parse(Console.ReadLine());

            using (ApplicationDbContext context = new ApplicationDbContext())
            {
                // Encontramos el registro original
                Gasto gastoAEditar = context.Gastos.Find(idEditar);

                // VERIFICAR: Si existe, procedemos
                if (gastoAEditar != null)
                {
                    Console.WriteLine($"Editando registro actual: {gastoAEditar.Descripcion} (${gastoAEditar.Monto})");

                    // MODIFICAR: Sobrescribimos los datos en la memoria
                    Console.Write("Ingresa la nueva descripción: ");
                    gastoAEditar.Descripcion = Console.ReadLine();

                    Console.Write("Ingresa el nuevo monto: ");
                    gastoAEditar.Monto = decimal.Parse(Console.ReadLine());

                    Console.Write("Ingrese la categoría (Ej: Comida, Transporte, Inversión): ");
                    gastoAEditar.Categoria = Console.ReadLine();

                    // GUARDAR: EF Core detecta el cambio de los datos y hace el UPDATE en SQL
                    context.SaveChanges();

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("¡Gasto actualizado correctamente en la base de datos!");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Error: No se encontró ningún gasto con el ID {idEditar}.");
                    Console.ResetColor();
                }
            }
            break;

        case "4":
            // Abrimos el puente
            using (ApplicationDbContext context = new ApplicationDbContext())
            {
                Console.WriteLine("Consultando la base de datos...\n");

                // hacemos lo equivalente a un SELECT * FROM Gastos de SQL convirtiendo todas las filas en una Lista 
                var todosLosGastos = context.Gastos.ToList();

                Console.WriteLine($"¡Se encontraron {todosLosGastos.Count} movimientos registrados!");
                Console.WriteLine("---------------------------------------------------");

                // Se Imprimimen los Resultados con un bucle foreach 
                foreach (var gasto in todosLosGastos)
                {
                    Console.WriteLine($"[ID: {gasto.Id}] {gasto.Fecha.ToShortDateString()} | {gasto.Categoria.ToUpper()} | {gasto.Descripcion}: ${gasto.Monto}");
                }
                // sumamos los montos y ocupamos la expresion lambda para la suma 
                decimal totalGastado = context.Gastos.Sum(g => g.Monto);

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\nTOTAL ACUMULADO: ${totalGastado}");
                Console.ResetColor();
                Console.WriteLine("---------------------------------------------------");
            }
            break;

        case "5":
            Console.WriteLine("\n--- GENERANDO REPORTE EXCEL ---");

            using (ApplicationDbContext context = new ApplicationDbContext())
            {
                // Traemos todos los datos de la base de datos
                var gastosExcel = context.Gastos.ToList();

                // Creamos un archivo de Excel virtual en la memoria
                using (var workbook = new XLWorkbook())
                {
                    // Creamos una hoja llamada "Mis Gastos"
                    var worksheet = workbook.Worksheets.Add("Mis Gastos");

                    // Escribimos los títulos (Fila 1, Columnas 1 al 5)
                    worksheet.Cell(1, 1).Value = "ID";
                    worksheet.Cell(1, 2).Value = "Fecha";
                    worksheet.Cell(1, 3).Value = "Categoría";
                    worksheet.Cell(1, 4).Value = "Descripción";
                    worksheet.Cell(1, 5).Value = "Monto";

                    // Llenamos los datos con un bucle
                    int fila = 2; // Empezamos en la fila 2 para no borrar los títulos

                    foreach (var g in gastosExcel)
                    {
                        worksheet.Cell(fila, 1).Value = g.Id;
                        worksheet.Cell(fila, 2).Value = g.Fecha.ToShortDateString();
                        worksheet.Cell(fila, 3).Value = g.Categoria;
                        worksheet.Cell(fila, 4).Value = g.Descripcion;
                        worksheet.Cell(fila, 5).Value = g.Monto;

                        fila++; // Bajamos a la siguiente fila
                    }

                    // Guardamos el archivo 
                    workbook.SaveAs("ReporteGastos.xlsx");
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("¡Archivo 'ReporteGastos.xlsx' generado con éxito!");
                Console.ResetColor();
            }
            break;

        case "6":

            Console.WriteLine("Cerrando el sistema... ¡Hasta pronto!");
            ejecutando = false; // Esto rompe el bucle while
            break;

        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Error: Ingresa una opción válida.");
            Console.ResetColor();
            break;
    }
}