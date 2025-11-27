using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Projekt_ALM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MujLinkedList denik = new MujLinkedList();
            
            Node aktualniZaznam = null;

            while (true)
            {
                Vykresli(denik, ref aktualniZaznam);
                string prikaz = Console.ReadLine().Trim().ToLower();

                switch (prikaz)
                {
                    case "zacatek": aktualniZaznam = denik.head; break;
                    case "konec": aktualniZaznam = denik.tail; break;
                    case "dalsi": if (aktualniZaznam?.dalsi != null) aktualniZaznam = aktualniZaznam.dalsi; break;
                    case "predchozi": if (aktualniZaznam?.predchozi != null) aktualniZaznam = aktualniZaznam.predchozi; break;
                    case "novy": VytvorZaznam(denik, ref aktualniZaznam); break;
                    case "smaz": aktualniZaznam = PotvrditSmazani(denik, aktualniZaznam); Vykresli(denik,ref aktualniZaznam); break;
                    case "zavri": return;
                }
            }
            static Node SmazZaznam(MujLinkedList denik, Node aktualniZaznam)
            {
                Node toDelete = aktualniZaznam;

                // delete head
                if (toDelete.predchozi == null)
                    denik.head = toDelete.dalsi;
                else
                    toDelete.predchozi.dalsi = toDelete.dalsi;

                // delete tail
                if (toDelete.dalsi == null)
                    denik.tail = toDelete.predchozi;
                else
                    toDelete.dalsi.predchozi = toDelete.predchozi;

                denik.pocet--;

                
                if (toDelete.dalsi != null)
                    return toDelete.dalsi;

                if (toDelete.predchozi != null)
                    return toDelete.predchozi;

                return null; 
            }

            static void VykresliZaznam(Node zaznam)
            {
                Console.WriteLine("----------------------------");

                if (zaznam == null || zaznam.data == null)
                {
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine($"Datum: {zaznam.data.datum:dd.MM.yyyy}");
                    Console.WriteLine();
                    Console.WriteLine(zaznam.data.text);
                }

                Console.WriteLine("----------------------------");
            }





            static Node PotvrditSmazani(MujLinkedList denik, Node aktualniZaznam)
            {
                Console.Clear();

                Console.WriteLine("Záznam na smazání:\n");
                VykresliZaznam(aktualniZaznam);

                Console.WriteLine();
                Console.WriteLine("Chcete opravdu smazat tento záznam? (a/n)");

                while (true)
                {
                    var key = Console.ReadKey(true).Key;

                    if (key == ConsoleKey.A)
                    {
                        return SmazZaznam(denik, aktualniZaznam);
                    }
                    else if (key == ConsoleKey.N)
                    {
                        return aktualniZaznam;
                    }
                }
            }


            static void VykresliInstrukce()
            {
                Console.Clear();
                Console.WriteLine("****************************************************");
                Console.WriteLine("Deník lze ovládat těmito příkazy:");
                Console.WriteLine("predchozi - ukáže předchozí záznam");
                Console.WriteLine("dalsi     - ukáže následující záznam");
                Console.WriteLine("zacatek   - zobrazí první záznam");
                Console.WriteLine("konec     - zobrazí poslední záznam");
                Console.WriteLine("novy      - vytvoří nový záznam za momentálně zobrazeným");
                Console.WriteLine("smaz      - smaže momentálně zobrazený záznam");
                Console.WriteLine("uloz      - uloží nově vytvořený záznam");
                Console.WriteLine("zavri     - zavře program");
                Console.WriteLine("****************************************************");
                Console.WriteLine();

            }
            static void Vykresli(MujLinkedList denik, ref Node aktualniZaznam)
            {
                VykresliInstrukce();
                Console.WriteLine($"Počet záznamů: {denik.pocet}");
                if (denik.pocet > 0 && aktualniZaznam != null)
                {
                    Console.WriteLine();
                    VykresliZaznam(aktualniZaznam);
                    
                }
                else
                {
                    Console.WriteLine();
                }


                Console.Write("Zadej příkaz: ");
            }
            

            static void VytvorZaznam(MujLinkedList denik, ref Node aktualniZaznam)
            {
                
                    DateTime datum;
               
                    Console.Clear();

                    VykresliInstrukce();
                    Console.WriteLine($"Počet záznamů: {denik.pocet}");
                    Console.WriteLine();


                    while (true) {
                        Console.Write("Zadej datum: (dd.mm.yyyy): ");
                        string datumInput = Console.ReadLine() ?? "";

                        if (DateTime.TryParseExact(
                                    datumInput,
                                    "dd.MM.yyyy",
                                    null,
                                    System.Globalization.DateTimeStyles.None,
                                    out datum))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Neplatné datum, zkuste znovu.");
                        }
                    }
                    
                    
                    string text = "";
                    Console.WriteLine();
                    Console.WriteLine("Zadejte text záznamu: (pro uložení napište slovo \"uloz\" na samostatný řádek)");


                    while (true)    
                    {

                        string line = Console.ReadLine();

                        if (line.Trim().Equals("uloz", StringComparison.OrdinalIgnoreCase))
                            break;


                        text += line + Environment.NewLine;

                    }

                    Zaznam novyZaznam = new Zaznam(datum, text);

                    Node novyNode = new Node(novyZaznam);

                    if (aktualniZaznam == null)
                    {

                        denik.head = novyNode;
                        denik.tail = novyNode;
                    }
                    else
                    {

                        novyNode.predchozi = aktualniZaznam;
                        novyNode.dalsi = aktualniZaznam.dalsi;

                        if (aktualniZaznam.dalsi != null)
                            aktualniZaznam.dalsi.predchozi = novyNode;
                        else
                            denik.tail = novyNode;

                        aktualniZaznam.dalsi = novyNode;
                    }

                    aktualniZaznam = novyNode;

                    denik.pocet++;

            }
            
            
        }
    }
}
