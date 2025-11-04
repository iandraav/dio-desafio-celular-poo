using DesafioCelular.Models; // Importa as nossas classes da pasta Models

Console.WriteLine("Testando o Nokia:");
// Cria um objeto Nokia
Celular nokia = new Nokia(numero: "123456", modelo: "Nokia Tijolão", imei: "111111111", memoria: 64);
nokia.Ligar();
nokia.ReceberLigacao();
// Chama o método sobrescrito (Polimorfismo)
nokia.InstalarAplicativo("Whatsapp");

Console.WriteLine("\n" + new string('-', 20) + "\n"); // Linha separadora

Console.WriteLine("Testando o iPhone:");
// Cria um objeto Iphone
Celular iphone = new Iphone(numero: "987654", modelo: "iPhone 15", imei: "222222222", memoria: 128);
iphone.Ligar();
iphone.ReceberLigacao();
// Chama o método sobrescrito (Polimorfismo)
iphone.InstalarAplicativo("Telegram");

// Note que, embora estejamos chamando o mesmo método "InstalarAplicativo", 
// cada objeto (Nokia e Iphone) executa a sua própria versão especializada.
// Isso é Polimorfismo em tempo de execução!