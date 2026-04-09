string fraseResposta, memeToNervoso = "Seu infeliz";

Console.Write("Usuário, oque voce acha de mim?");
fraseResposta = Console.ReadLine()!;
 memeToNervoso = 
    $"{memeToNervoso.Remove(10)}... NÃO PERA. \n to Nervoso"!;

Console.WriteLine(memeToNervoso);
