using AccesoDatos.Data;
using AccesoDatos.Entidades;
using AccesoDatos.Repositorios;
using Microsoft.EntityFrameworkCore;

// Crea la base y aplica las migraciones pendientes al iniciar
using (var context = new ApplicationDbContext())
{
    context.Database.Migrate();
}

var clienteRepo = new ClienteRepository();
var polizaRepo = new PolizaRepository();

int opcion;
do
{
    Console.WriteLine();
    Console.WriteLine("1. Alta cliente");
    Console.WriteLine("2. Alta póliza");
    Console.WriteLine("3. Ver pólizas");
    Console.WriteLine("4. Mostrar pólizas con mayor monto asegurado");
    Console.WriteLine("5. Cantidad total de pólizas");
    Console.WriteLine("6. Mostrar pólizas ordenadas por número de póliza");
    Console.WriteLine("7. Verificar si existen pólizas registradas");
    Console.WriteLine("0. Salir");
    Console.Write("Opción: ");

    if (!int.TryParse(Console.ReadLine(), out opcion))
        opcion = -1;

    Console.WriteLine();

    switch (opcion)
    {
        case 1:
            AltaCliente();
            break;
        case 2:
            AltaPoliza();
            break;
        case 3:
            MostrarPolizas(polizaRepo.ObtenerConCliente());
            break;
        case 4:
            MostrarPolizas(polizaRepo.ObtenerMayorMonto());
            break;
        case 5:
            Console.WriteLine($"Cantidad total de pólizas: {polizaRepo.Cantidad()}");
            break;
        case 6:
            MostrarPolizas(polizaRepo.ObtenerOrdenadasPorNumero());
            break;
        case 7:
            Console.WriteLine(polizaRepo.Existen()
                ? "Sí, hay pólizas registradas."
                : "No hay pólizas registradas.");
            break;
        case 0:
            Console.WriteLine("Hasta luego.");
            break;
        default:
            Console.WriteLine("Opción inválida.");
            break;
    }
} while (opcion != 0);

void AltaCliente()
{
    Console.Write("Nombre: ");
    string nombre = (Console.ReadLine() ?? "").Trim();
    if (nombre == "")
    {
        Console.WriteLine("El nombre no puede estar vacío.");
        return;
    }

    Console.Write("DNI: ");
    string dni = (Console.ReadLine() ?? "").Trim();
    if (dni == "")
    {
        Console.WriteLine("El DNI no puede estar vacío.");
        return;
    }

    if (clienteRepo.ExisteDni(dni))
    {
        Console.WriteLine("Ya existe un cliente con ese DNI.");
        return;
    }

    clienteRepo.Agregar(new Cliente { Nombre = nombre, Dni = dni });
    Console.WriteLine("Cliente registrado.");
}

void AltaPoliza()
{
    var clientes = clienteRepo.ObtenerTodos();

    if (clientes.Count == 0)
    {
        Console.WriteLine("Primero tenés que registrar un cliente.");
        return;
    }

    Console.WriteLine("Clientes registrados:");
    foreach (var c in clientes)
        Console.WriteLine($"{c.Id} - {c.Nombre} (DNI {c.Dni})");

    Console.Write("Id del cliente: ");
    if (!int.TryParse(Console.ReadLine(), out int clienteId) || clienteRepo.ObtenerPorId(clienteId) == null)
    {
        Console.WriteLine("Cliente inexistente.");
        return;
    }

    Console.Write("Número de póliza: ");
    if (!int.TryParse(Console.ReadLine(), out int numero) || numero <= 0)
    {
        Console.WriteLine("Número de póliza inválido.");
        return;
    }

    if (polizaRepo.ExisteNumero(numero))
    {
        Console.WriteLine("Ya existe una póliza con ese número.");
        return;
    }

    Console.Write("Monto asegurado: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal monto) || monto <= 0)
    {
        Console.WriteLine("Monto inválido.");
        return;
    }

    polizaRepo.Agregar(new Poliza
    {
        NumeroPoliza = numero,
        MontoAsegurado = monto,
        ClienteId = clienteId
    });
    Console.WriteLine("Póliza registrada.");
}

void MostrarPolizas(List<Poliza> polizas)
{
    if (polizas.Count == 0)
    {
        Console.WriteLine("No hay pólizas registradas.");
        return;
    }

    foreach (var p in polizas)
        Console.WriteLine($"Póliza N° {p.NumeroPoliza} - {p.Cliente.Nombre} (DNI {p.Cliente.Dni}) - Monto asegurado: ${p.MontoAsegurado}");
}
