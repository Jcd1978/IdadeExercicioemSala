Console.Clear();
Console.WriteLine("Olá usuário!\n");
Console.Write("Digite a sua idade: ");
int idade = Convert.ToInt32(Console.ReadLine());
Console.WriteLine();

if (idade >= 18)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Você é maior de idade!");    
}

else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Você é menor de idade!");
}   

Console.ResetColor();
Console.WriteLine();
Console.WriteLine("O b r i g a d a !");
Console.WriteLine();