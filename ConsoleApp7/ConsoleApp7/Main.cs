using Barcode;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml.Schema;
using Vetrina1;




//ЛР1
bool flag = true;
Console.CursorVisible = false;
while (flag)
{
    Console.Write("Введите название:");
    string name = Console.ReadLine();
    Console.WriteLine($"\n{BarcodeHelper.GetCode(name)}");
    Console.WriteLine("Нажмите esc чтобы завершить работу, D чтобы напечатать дефолтные штрихкоды, любую другую для создания нового штрихкода");
    ConsoleKey stopper = Console.ReadKey().Key;
    Console.Clear();
    switch (stopper)
    {
        case ConsoleKey.Escape:
            flag = false;
            break;
        case ConsoleKey.D:
            Console.WriteLine($"{BarcodeHelper.GetCode("10")}\n");
            Console.WriteLine($"{BarcodeHelper.GetCode("123456")}\n");
            Console.WriteLine($"{BarcodeHelper.GetCode("Hello world!")}\n");
            Console.WriteLine($"{BarcodeHelper.GetCode("10203 text 2")}\n");
            Console.WriteLine($"{BarcodeHelper.GetCode("100000 10 20")}\n");
            Console.WriteLine($"{BarcodeHelper.GetCode("102030405060 text !")}");
            Console.ReadLine();
            Console.Clear();
            break;
        default:
            break;
    }
}



//ЛР2

//Vetrina.CreateShowcase(5);
//Vetrina.AddToShowcase(0, "10", 0);
//Vetrina.AddToShowcase(0, "d", 1);
//Vetrina.AddToShowcase(0, "c", 2);
//Vetrina.AddToShowcase(0, "b", 3);
//Vetrina.AddToShowcase(0, "a", 4);

//Vetrina.CreateShowcase(7);
//Vetrina.AddToShowcase(1, "10", 0);
//Vetrina.AddToShowcase(1, "ddsa", 1);
//Vetrina.AddToShowcase(1, "22", 2);
//Vetrina.AddToShowcase(1, "dewdsadsd", 3);
//Vetrina.AddToShowcase(1, "da344dsd", 4);


//Vetrina.TakeAllBarcode(0);
//Vetrina.TakeAllBarcode(1);

//Console.ReadKey();
//Console.Clear();






