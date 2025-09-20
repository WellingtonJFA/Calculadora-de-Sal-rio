using System;

public class Program
{
    public static void Main()
    {
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.Title = "Calculadora de Descontos";
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("_________        .__               .__              .___                        .___         _________      .__        .__        \r\n\\_   ___ \\_____  |  |   ____  __ __|  | _____     __| _/________________      __| _/____    /   _____/____  |  |_______|__| ____  \r\n/    \\  \\/\\__  \\ |  | _/ ___\\|  |  \\  | \\__  \\   / __ |/  _ \\_  __ \\__  \\    / __ |/ __ \\   \\_____  \\\\__  \\ |  |\\_  __ \\  |/  _ \\ \r\n\\     \\____/ __ \\|  |_\\  \\___|  |  /  |__/ __ \\_/ /_/ (  <_> )  | \\// __ \\_ / /_/ \\  ___/   /        \\/ __ \\|  |_|  | \\/  (  <_> )\r\n \\______  (____  /____/\\___  >____/|____(____  /\\____ |\\____/|__|  (____  / \\____ |\\___  > /_______  (____  /____/__|  |__|\\____/ \r\n        \\/     \\/          \\/                \\/      \\/                 \\/       \\/    \\/          \\/     \\/                      \r\n");
        Console.WriteLine("Calculadora de Descontos");
        Console.WriteLine("------------------------");
        // Solicita o preço original do produto
        Console.Write("Digite o preço original do produto: R$ ");
        decimal precoOriginal = Convert.ToDecimal(Console.ReadLine());
        // Solicita a porcentagem de desconto
        Console.Write("Digite a porcentagem de desconto (%): ");
        decimal porcentagemDesconto = Convert.ToDecimal(Console.ReadLine());
        // Calcula o valor do desconto
        decimal valorDesconto = (precoOriginal * porcentagemDesconto) / 100;
        // Calcula o preço final após o desconto
        decimal precoFinal = precoOriginal - valorDesconto;
        // Exibe os resultados
        Console.WriteLine();
        Console.WriteLine($"Valor do Desconto: R$ {valorDesconto:F2}");
        Console.WriteLine($"Preço Final com Desconto: R$ {precoFinal:F2}");
    }
}