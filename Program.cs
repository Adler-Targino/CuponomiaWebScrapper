using HtmlAgilityPack;

string? url = null;

HtmlDocument document;
var web = new HtmlWeb();

while (true)
{
    Console.Clear();
    Console.WriteLine("Link da página:");
    url = Console.ReadLine();

    try
    {
        // loading the target web page 
        document = web.Load(url);
        break;
    }
    catch
    {
        Console.Clear();

        Console.WriteLine("URL inválida");
        Console.ReadLine();
    }

}

var spans = document.DocumentNode.SelectNodes(
        "//span[contains(@class, 'item-code-link')]"
    );

if (spans == null)
{
    Console.Clear();
    Console.WriteLine("Nenhum cupom identificado na página");
    Console.WriteLine("Aperte qualquer tecla para finalizar o programa.");
    Console.ReadLine();
    Environment.Exit(0);
}

Console.Clear();
Console.WriteLine($"{spans.Count} códigos encontrados: \n");
foreach (var span in spans)
{
    Console.WriteLine(span.InnerText.Trim());
}

Console.ReadLine();
Environment.Exit(0);