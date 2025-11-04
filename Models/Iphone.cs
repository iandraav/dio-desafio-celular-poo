namespace DesafioCelular.Models
{
    // A outra classe "Filha"
    public class Iphone : Celular
    {
        // O construtor da filha (Iphone) também chama o construtor da mãe (base)
        public Iphone(string numero, string modelo, string imei, int memoria) 
            : base(numero, modelo, imei, memoria)
        {
        }

        // Implementação OBRIGATÓRIA do método abstrato (Polimorfismo)
        public override void InstalarAplicativo(string nomeApp)
        {
            Console.WriteLine($"Instalando o aplicativo \"{nomeApp}\" no iPhone (App Store).");
        }
    }
}