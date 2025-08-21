using System.Globalization;

namespace Exercicio136;

using System.IO;

public class Program
{
    static void Main(string[] args)
    {
        //1) Passo: Guardar o Caminho do Arquivo existente
        string sourcePath =
            @"C:\Users\gamer\OneDrive\Documentos\Curso C# POO UDEMY\Exercicios\Seção 10\ExercicioProposto136\Itens.csv.txt";

        //2) Passo: Guardar o caminho do arquivo que quero criar
        string targetPath =
            @"C:\Users\gamer\OneDrive\Documentos\Curso C# POO UDEMY\Exercicios\Seção 10\ExercicioProposto136\Out\Summary.csv.txt";

        try
        {
            //3) Ler as linhas do meu arquivo, e guardar em, um vetor/array
            string[] lines = File.ReadAllLines(sourcePath);

            foreach (var line in lines)
            {
                //4) Separar pelas virgulas
                string[] fields = line.Split(',');

                //5) Guardar cada lugar em uma variavel, nome, preco e quantidade
                string nameProduct = fields[0];

                double priceProduct = double.Parse(fields[1], CultureInfo.InvariantCulture);

                int quantityProduct = int.Parse(fields[2]);

                double total = priceProduct * quantityProduct;

                string lineSource = $"{nameProduct}, {total.ToString(CultureInfo.InvariantCulture)}";

                //6) Escrever um novo texto baseado no caminho do arquivo que quero criar
                using (StreamWriter sw = File.AppendText(targetPath))
                {
                    sw.WriteLine(lineSource);
                }
            }

            Console.WriteLine("Criado com Sucesso!");
        }
        catch (IOException e)
        {
            Console.WriteLine("Um erro Aconteceu!");
            Console.WriteLine($"ERRO: {e.Message}");
        }
    }
}