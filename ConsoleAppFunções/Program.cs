internal class Program
{
    private static void Main(string[] args)
    {
        /*  Aqui eu declaro uma variavel do tipo decimal, atribuo ela a função "Precofinal"
            e coloco um valor que é 30m, 50m etc.. que será multiplicado pela função "Precofinal"  */

        Console.Write("\nO preco do Chocolate é: ");

        decimal Chocolate = Precofinal (30m);               
        Console.WriteLine(Chocolate);

        decimal Refrigerante = Precofinal (50m);
        Console.Write("\nO preco do Refrigerante é: ");
        Console.WriteLine(Refrigerante);

        decimal Bolo = Precofinal (45m);
        Console.Write("\nO preco do Bolo é: ");
        Console.WriteLine(Bolo);

        decimal Sorvete = Precofinal (45m);
        Console.Write("\nO preco do Sorvete é: ");
        Console.WriteLine(Sorvete);

        decimal Pao = Precofinal(45m);
        Console.Write("\nO preco do Pão é: ");
        Console.WriteLine(Pao);

        Console.ReadLine();
    }



    private static decimal Precofinal (decimal porcentagem) // Essa função "Precofinal" tem o intuito de multiplicação, como é preço a variavel precisa ser decimal.

    {

        return porcentagem * 1.25m;
        


        
        
    }
}