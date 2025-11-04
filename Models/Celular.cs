namespace DesafioCelular.Models
{
    // A classe "Mãe" ou "Base"
    // "abstract" significa que esta classe não pode ser instanciada, serve apenas como modelo
    public abstract class Celular
    {
        public string Numero { get; set; }
        // TODO: Implementar as propriedades faltantes de acordo com o diagrama
        // (Diagrama não fornecido no desafio, mas adicionamos propriedades comuns)
        public string Modelo { get; set; }
        public string IMEI { get; set; }
        public int Memoria { get; set; }

        // Construtor que força as filhas a fornecerem estas informações
        public Celular(string numero, string modelo, string imei, int memoria)
        {
            Numero = numero;
            Modelo = modelo;
            IMEI = imei;
            Memoria = memoria;
        }

        // Métodos que podem ser partilhados (Herança)
        public void Ligar()
        {
            Console.WriteLine("Ligando...");
        }

        public void ReceberLigacao()
        {
            Console.WriteLine("Recebendo ligação...");
        }

        // Método Abstrato (Polimorfismo)
        // "abstract" significa que esta classe não diz *como* fazer,
        // apenas obriga as classes filhas (Nokia, Iphone) a implementar este método.
        public abstract void InstalarAplicativo(string nomeApp);
    }
}