using examenDWES.Controller;
using examenDWES.Model;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace programMenu
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            List<Digimon>  savedList = new List<Digimon>();
            while (true) {
                try
                {

                    ShowMenu();

                    int? opc = Convert.ToInt32(Console.ReadLine()); ;
                    if (opc is null) continue; 
                    switch (opc)
                    {
                        case 1:
                            Console.WriteLine("¿Que digimon quieres mostrar?");
                            await MostrarDigimon(savedList);
                            break;
                        case 2:
                            Console.WriteLine("Mostrar digimon guardados");
                            ListItems(savedList);
                            break;
                        case 3:
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al elegir las opciones");
                }
            }
        }

        public static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("**=============================**");
            Console.WriteLine("         DigimonApi");
            Console.WriteLine("=================================");
            Console.WriteLine("         MENU PRINCIPAL");
            Console.WriteLine("=================================");
            Console.WriteLine("1. Buscar Digimon por nombre");
            Console.WriteLine("2. Listar mis Digimon guardados");
            Console.WriteLine("3. Salir");
            Console.WriteLine("**=============================**");
            
        }
        public static async Task MostrarDigimon(List<Digimon> savedList) { 
            string nombre = Console.ReadLine().Trim();
            
            while (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine("No se puede dejar vacio, introduce el nombre otra vez");
                nombre = Console.ReadLine();
            }
            DigimonController digimonController = new DigimonController();

            var digi = await digimonController.GetDigimonAsync(nombre);

            Console.WriteLine("=== RESULTADO ===");
            Console.WriteLine($"Nombre : {digi.Name}");
            Console.WriteLine($"Id : {digi.Id}");
            Console.WriteLine($"Tipo: {digi.Types}");
            Console.WriteLine($"Nivel: {digi.Levels}");
            Console.WriteLine();

            Console.WriteLine("¿Quieres guardarlo en tu lista? (s/n)");
            var confimacion = Console.ReadLine();

            while (string.IsNullOrEmpty(confimacion))
            {
                Console.WriteLine("No se puede dejar vacio, introduce el nombre otra vez");
                confimacion = Console.ReadLine();
            }

            if (confimacion =="s")
            {
                savedList.Add(digi);
                Console.WriteLine("Guardado");
            }
        }
        public static int? ValidateInput(string input)
        {
            if (!int.TryParse(input, out int opc) || (opc < 0 || opc > 6))
            {
                return null;
            }
            return opc;
        }

        public static void ListItems(List<Digimon> savedList)
        {
            if (savedList.Count == 0)
            {
                Console.WriteLine("No hay elementos guardados.");
                return;
            }

            Console.WriteLine("=== MIS DIGIMONS===");
            for (int i = 0; i < savedList.Count; i++)
            {
                var p = savedList[i];
                Console.WriteLine($"{i + 1}. {p.Name} \n {p.Id} \n {p.Types} \n  {p.Levels} ");
            }
        }

    }
}
