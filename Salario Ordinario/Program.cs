//Se solicita realice un programa para calcular N aumentos salariales de una empresa hasta que el usuario desee.int

bool continuar_menu = true;
int opcion, cedula, tipo_empleado;
float cant_h_laboradas, precio_hora;
float salario_ordinario = 0, aumento = 0, salario_bruto = 0, salario_neto = 0, deduccion_ccss = 0;
string Nombre;

while (continuar_menu)
{
    Console.WriteLine("=== Menú de Aumento Salarial ===");// MENU DE AUMENTO SALARIAL
    Console.WriteLine("=== 1 Datos de usuarios      ===");
    Console.WriteLine("=== 2 Salir                  ===");

    Console.WriteLine("Digite la opción deseada: ");

    if (!int.TryParse(Console.ReadLine(), out opcion))
    {
        Console.WriteLine("Por favor, ingrese un número válido.");
        continue;
    }

    switch (opcion)
    {
        case 1:
            // VARIABLES ESTADÍSTICAS (Se reinician cada vez que entras a una nueva tanda de registros)
            int cant_operarios = 0, cant_tecnicos = 0, cant_profesionales = 0;
            float acum_neto_operarios = 0, acum_neto_tecnicos = 0, acum_neto_profesionales = 0;

            string continuar_registro = "S";


            while (continuar_registro.ToUpper() == "S")
            {
                Console.WriteLine("=== Ingreso de Datos de Usuarios ===");
                Console.WriteLine("Digite la cédula del empleado:");
                cedula = int.Parse(Console.ReadLine());
                Console.WriteLine("Digite el nombre del empleado:");
                Nombre = Console.ReadLine();
                Console.WriteLine("Digite el tipo de empleado (1: Operario, 2: Tecnico, 3: Profesional):");
                tipo_empleado = int.Parse(Console.ReadLine());
                Console.WriteLine("Digite la cantidad de horas laboradas:");
                cant_h_laboradas = float.Parse(Console.ReadLine());
                Console.WriteLine("Digite el precio por hora:");
                precio_hora = float.Parse(Console.ReadLine());

                bool tipoValido = true;

                if (tipo_empleado == 1)
                {
                    salario_ordinario = (cant_h_laboradas * precio_hora);
                    aumento = salario_ordinario * 0.15f;
                    salario_bruto = salario_ordinario + aumento;
                    deduccion_ccss = salario_bruto * 0.0917f;
                    salario_neto = salario_bruto - deduccion_ccss;

                    cant_operarios++;
                    acum_neto_operarios += salario_neto;

                }
                else if (tipo_empleado == 2)
                {
                    salario_ordinario = (cant_h_laboradas * precio_hora);
                    aumento = salario_ordinario * 0.10f;
                    salario_bruto = salario_ordinario + aumento;
                    deduccion_ccss = salario_bruto * 0.0917f;
                    salario_neto = salario_bruto - deduccion_ccss;

                    cant_tecnicos++;
                    acum_neto_tecnicos += salario_neto;

                }
                else if (tipo_empleado == 3)
                {
                    salario_ordinario = (cant_h_laboradas * precio_hora);
                    aumento = salario_ordinario * 0.05f;
                    salario_bruto = salario_ordinario + aumento;
                    deduccion_ccss = salario_bruto * 0.0917f;
                    salario_neto = salario_bruto - deduccion_ccss;

                    cant_profesionales++;
                    acum_neto_profesionales += salario_neto;

                }
                else
                {
                    Console.WriteLine("Tipo de empleado no válido. Por favor, ingrese un tipo válido.");
                    tipoValido = false;
                }


                if (tipoValido)
                {
                    Console.WriteLine(" ================================================");
                    Console.WriteLine(" Boleta de aumento salarial                   ");
                    Console.WriteLine($" Cédula: {cedula}                             ");
                    Console.WriteLine($" Nombre: {Nombre}                             ");
                    Console.WriteLine($" Tipo de empleado: {tipo_empleado}            ");
                    Console.WriteLine($" Salario por hora: {precio_hora}              ");
                    Console.WriteLine($" Horas laboradas: {cant_h_laboradas}          ");
                    Console.WriteLine($" Salario ordinario: {salario_ordinario}       ");
                    Console.WriteLine($" Aumento: {aumento}                           ");
                    Console.WriteLine($" Salario bruto: {salario_bruto}               ");
                    Console.WriteLine($" Deducción CCSS: {deduccion_ccss}             ");
                    Console.WriteLine($" Salario neto: {salario_neto}                 ");
                    Console.WriteLine(" ================================================");
                }


                Console.Write("\n¿Desea calcular el aumento de otro empleado? (S/N): ");
                continuar_registro = Console.ReadLine();
               
            }
            // CÁLCULO DE PROMEDIOS (Se usa un "if" para evitar dividir entre cero si no se ingresó algún tipo)
            //float prom_neto_operarios;
            //
            //if (cant_operarios > 0)
            //{
            //   prom_neto_operarios = acum_neto_operarios / cant_operarios;
            //}
            //else
            //{
            //    prom_neto_operarios = 0;
            // }
            // ES lo mismo pero mas compacto

            float prom_neto_operarios = cant_operarios > 0 ? acum_neto_operarios / cant_operarios : 0;
            float prom_neto_tecnicos = cant_tecnicos > 0 ? acum_neto_tecnicos / cant_tecnicos : 0;
            float prom_neto_profesionales = cant_profesionales > 0 ? acum_neto_profesionales / cant_profesionales : 0;

            // IMPRESIÓN DE LAS 9 ESTADÍSTICAS SOLICITADAS
            Console.WriteLine("\n ==================================================");
            Console.WriteLine("             ESTADÍSTICAS GENERALES                ");
            Console.WriteLine(" ==================================================");
            Console.WriteLine(" OPERARIOS:");
            Console.WriteLine($" 1) Cantidad de empleados Operarios: {cant_operarios}");
            Console.WriteLine($" 2) Acumulado Salario Neto Operarios: ₡{acum_neto_operarios:N2}");
            Console.WriteLine($" 3) Promedio Salario Neto Operarios: ₡{prom_neto_operarios:N2}");
            Console.WriteLine(" --------------------------------------------------");
            Console.WriteLine(" TÉCNICOS:");
            Console.WriteLine($" 4) Cantidad de empleados Técnicos: {cant_tecnicos}");
            Console.WriteLine($" 5) Acumulado Salario Neto Técnicos: ₡{acum_neto_tecnicos:N2}");
            Console.WriteLine($" 6) Promedio Salario Neto Técnicos: ₡{prom_neto_tecnicos:N2}");
            Console.WriteLine(" --------------------------------------------------");
            Console.WriteLine(" PROFESIONALES:");
            Console.WriteLine($" 7) Cantidad de empleados Profesionales: {cant_profesionales}");
            Console.WriteLine($" 8) Acumulado Salario Neto Profesionales: ₡{acum_neto_profesionales:N2}");
            Console.WriteLine($" 9) Promedio Salario Neto Profesionales: ₡{prom_neto_profesionales:N2}");
            Console.WriteLine(" ==================================================");

            Console.WriteLine("\nRegresando al menú principal...");
            break;

        case 2:
            continuar_menu = false;
            Console.WriteLine("Saliendo del programa...");
            break;
        default:
            Console.WriteLine("Opción no válida. Por favor, seleccione una opción válida.");
            break;
         
    }
}

