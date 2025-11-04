namespace DesafioCelular.Models
{
    // A classe "Filha" que herda de "Celular"
    public class Nokia : Celular
    {
        // O construtor da filha (Nokia) deve chamar o construtor da mãe (base)
        // Isso garante que o Nokia é inicializado com Numero, Modelo, etc.
        public Nokia(string numero, string modelo, string imei, int memoria) 
            : base(numero, modelo, imei, memoria)
        {
            // Construtor do Nokia (pode ter lógicas específicas do Nokia aqui, se necessário)
        }

        // Implementação OBRIGATÓRIA do método abstrato (Polimorfismo)
        // "override" significa que estamos a sobrescrever/implementar o método da classe mãe.
        public override void InstalarAplicativo(string nomeApp)
        {
            Console.WriteLine($"Instalando o aplicativo \"{nomeApp}\" no Nokia (Loja Nokia Store).");
        }
    }
}