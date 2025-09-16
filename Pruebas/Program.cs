namespace Pruebas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Declaración de variables
            string nombre1;
            string nombre2;
            int edad1;
            int edad2;
            float altura1;
            float altura2;
            float peso1;
            float peso2;
            string masJoven;
            string masAlto;
            string mayorIndiceMasaCorporal;

            //Función para calcular el indice de masa corporal
            double calcularIndiceMasaCorporal(float peso, float altura)
            {
                double resultado = peso / Math.Pow(altura, 2);
                return resultado;
            }

            //Ingreso de datos del primer usuario
            //Usamos try y catch para evitar que el usuario ponga datos erroneos
            //En el nombre no se puede porque readline recibe siempre un string sino lo cambiamos a otro tipo
            Console.WriteLine("Ingresa el primer nombre: ");
            nombre1 = Console.ReadLine();
        edadReintento:
            try
            {
                Console.WriteLine("Ingresa la primera edad: ");
                edad1 = int.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Ingresa una edad valida");
                goto edadReintento;
            }
        alturaReintento:
            try
            {
                Console.WriteLine("Ingresa la primera altura: ");
                altura1 = float.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Ingresa una altura valida");
                goto alturaReintento;
            }
        pesoReintento:
            try
            {
                Console.WriteLine("Ingresa el primer peso: ");
                peso1 = float.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Ingresa un peso valido");
                goto pesoReintento;
            }

            //Ingreso de datos del segundo usuario
            //Usamos try y catch para evitar que el usuario ponga datos erroneos
            //En el nombre no se puede porque readline recibe siempre un string sino lo cambiamos a otro tipo
            //Cambiamos los goto porque si los dejamos igual nos llevarian al reintento del primer usuario
            Console.WriteLine("Ingresa el segundo nombre: ");
            nombre2 = Console.ReadLine();
        edadReintento2:
            try
            {
                Console.WriteLine("Ingresa la segunda edad: ");
                edad2 = int.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Ingresa una edad valida");
                goto edadReintento2;
            }
        alturaReintento2:
            try {
                Console.WriteLine("Ingresa la segunda altura: ");
                altura2 = float.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Ingresa una altura valida");
                goto alturaReintento2;
            }
        pesoReintento2:
            try
            {
                Console.WriteLine("Ingresa el segundo peso: ");
                peso2 = float.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Ingresa un peso valido");
                goto pesoReintento2;
            }

            //Comparacion de edad
            if (edad1 < edad2)
            {
                masJoven = nombre1;
            }
            else if (edad2 < edad1)
            {
                masJoven = nombre2;
            }
            else
            {
                masJoven = "Son iguales";
            }

            //Comparacion de altura
            if (altura1 > altura2)
            {
                masAlto = nombre1;
            }
            else if (altura2 > altura1)
            {
                masAlto = nombre2;
            }
            else
            {
                masAlto = "Son iguales";
            }

            //Comparacion de indice de masa corporal
            if (calcularIndiceMasaCorporal(peso1, altura1) > calcularIndiceMasaCorporal(peso2, altura2))
            {
                mayorIndiceMasaCorporal = nombre1;
            }
            else if (calcularIndiceMasaCorporal(peso2, altura2) > calcularIndiceMasaCorporal(peso1, altura1))
            {
                mayorIndiceMasaCorporal = nombre2;
            }
            else
            {
                mayorIndiceMasaCorporal = "Son iguales";
            }

            //Resultados que se muestran en pantalla
            Console.WriteLine($"El mas joven es: {masJoven} ");
            Console.WriteLine($"El mas alto es: {masAlto}");
            Console.WriteLine($"El que tiene mayor indice de masa corporal es: {mayorIndiceMasaCorporal}");



        }
    }
}
