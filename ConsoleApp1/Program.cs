// See https://aka.ms/new-console-template for more information

using System.Collections;

ArrayList sehirler = new ArrayList(); 
sehirler.Add("Ankara");
sehirler.Add("İstanbul");
sehirler.Add("İzmir");
sehirler.Remove("İzmir");   
sehirler.Sort();// alfabetik sıralama yapar
sehirler.Insert(0,"Adana"); // 0. indexe Adana yı ekler
sehirler.RemoveAt(1); // 1. indexi siler    
foreach (string s in sehirler)
    {
    Console.WriteLine(s);
}