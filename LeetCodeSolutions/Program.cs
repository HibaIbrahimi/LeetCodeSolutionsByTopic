using LeetCodeSolutions.Arrays;
using LeetCodeSolutions.Strings;
using System.Windows.Markup;
using System.Xml.Linq;
using static LeetCodeSolutions.LINQ.InitialPractice;


namespace LeetCodeSolutions
{
    internal class Program
    {
        static void Main(string[] args)
        {   //exos1
            //var A = FirstPractice.IndiceGrand(new int[] { 1, 2, 2, 4, 5, 6, 8, 1 });
            //Console.WriteLine(A);

            ////exos2
            //var B = FirstPractice.PositiveCount(new int[] { 1, -1, 0, 3, 5, -1, -2 });
            //Console.WriteLine(B);

            ////exos3
            //var C = new int[] { 1, -1, 0, 3, 5, -1, -2 };
            //FirstPractice.NegativeToFin(C);
            //Console.WriteLine(string.Join(',',C));


            ////exos4
            //var D = FirstPractice.IsStrictCroissant(new int[] { 1, 2, 2, 4, 5, 6, 8, 1 });
            //Console.WriteLine(D);

            ////exos5
            //var E = FirstPractice.SecondBig(new int[] { 1, 2, 2, 4, 5, 6, 8, 1 });

            //Console.WriteLine(E);

            ////exos6
            //var F = new int[] { 2, 3, 5, 4, 1, 9, 6, 0, -1, 8 };
            //FirstPractice.PairImprair(F);
            //Console.WriteLine(string.Join (",",F));


            ////exos 7
            //var G = FirstPractice.SecondMax(new int[] { -5,-6,-5,-5 });
            //Console.WriteLine(G);

            ////exos8

            //var H = FirstPractice.SecondMin(new int[] { 1, 1, 1, 2 });
            //Console.WriteLine(H);

            ////exos9

            //var J = FirstPractice.MinPair(new int[] { -5,3,7});
            //Console.WriteLine(J);

            //var maxValue = BestTimeToBuyAndSell.MaxProfit(new int[] { 7, 1, 5, 3, 6, 4 });
            //Console.WriteLine(maxValue);

            //Arrays

            //Exo1
            //string t = FirstPractice1.ReverseString("");
            //Console.WriteLine(t);

            //exos2

            //bool result = FirstPractice1.isPalindrome("mad am");
            //Console.WriteLine(result);

            //exos3

            //var freq = FirstPractice1.CharFrequency("hello");

            //foreach (var kv in freq)
            //{
            //    Console.WriteLine($"{kv.Key} -> {kv.Value}");
            //}

            //exos4 

            //var s = "hiba";
            //int result = FirstPractice1.FirstUniqueChar(s);
            //Console.WriteLine(result);

            ////exos5
            //var t = "abih";
            //var h = "hiba";

            //bool res = FirstPractice1.IsAnagram(t,h);
            //Console.WriteLine(res);

            //bool result = StringManipulation.IsValidPalindrome("maahaam");
            //Console.WriteLine(result);

            //exos2
            //string s = "dfdv";
            //var x = StringManipulation.LengthOfLongestSubstring2(s);
            //Console.WriteLine(x);

            List<Person> people = new List<Person>
            {
                new Person { Id = 1, Name = "Sara",  Age = 23, City = "Casa" },
                new Person { Id = 2, Name = "Yassine", Age = 31, City = "Rabat" },
                new Person { Id = 3, Name = "Omar",  Age = 31, City = "Casa" },
                new Person { Id = 4, Name = "Mina",  Age = 19, City = "Agadir" },
                new Person { Id = 5, Name = "Aya",   Age = 27, City = "Rabat" }
            };



            //Any & All
            //exos1

            ////retourne true s’il existe au moins une personne qui vit à "Casa".

            //var ex1 = people
            //    .Any(p => p.City == "Casa");

            //Console.WriteLine(ex1);

            ////exos2
            ////retourne true s’il existe au moins une personne
            ////dont le Name commence par la lettre 'A'.

            //var ex2 = people
            //    .Any(p => p.Name.StartsWith("A"));

            //Console.WriteLine(ex2);

            ////exos3

            ////retourne true si toutes les personnes ont Age >= 18.

            //var ex3 = people
            //    .All(p => p.Age >= 18);
            //Console.WriteLine(ex3);


            ////wherre
            ////exos 1
            ////Retourne une liste contenant uniquement
            ////les personnes qui vivent à "Casa".

            //var ex4 = people
            //    .Where(p => p.City == "Casa")
            //    .ToList();

            //foreach (var p in ex4)
            //{
            //    Console.WriteLine($"{p.Name} - {p.City}");
            //}

            ////exos 2

            ////Retourne une liste des personnes qui ont Age > 25.

            //var exos5 = people
            //    .Where(p => p.Age > 25)
            //    .ToList();

            //foreach (var p in exos5)
            //{
            //    Console.WriteLine($"{p.Name} - {p.Age}");
            //}

            ////exos3
            ///*Retourne une liste des personnes dont :
            //City == "Rabat"
            //ET Age > 25*/
            //var exos6 = people
            //    .Where(p => p.City == "Rabat" && p.Age > 25)
            //    .ToList();

            //foreach (var p in exos6)
            //{
            //    Console.WriteLine($"{p.Name}");
            //}

            ////Select

            ////exos1
            ////Retourne une liste contenant uniquement les noms (List<string>).

            //var exos7 = people
            //    .Select(p => p.Name)
            //    .ToList();  

            //foreach (var p in exos7)
            //{
            //    Console.WriteLine($"{p}");
            //}

            ////exos2
            ///*Retourne une liste contenant :
            //Name
            //Age
            //Mais pas City ni Id.*/

            //var exos8 = people
            //    .Select(p => new
            //    {
            //        p.Name,
            //        p.Age
            //    })
            //    .ToList();

            //foreach (var p in exos8)
            //{
            //    Console.WriteLine($"{p.Name} - {p.Age}");
            //}

            ////exos3
            ////Retourne une liste contenant uniquement les âges multipliés par 2.

            //var exos9 = people
            //    .Select(p => p.Age * 2)
            //    .ToList();

            //foreach (var age in exos9)
            //{
            //    Console.WriteLine(age);
            //}

            ////exos1again
            ////Retourne une liste contenant
            ////Name en majuscules
            ////Indice : .ToUpper()

            //var exos10 = people
            //    .Select(p => p.Name.ToUpper())
            //    .ToList();

            //foreach (var name in exos10)
            //{
            //    Console.WriteLine(name);
            //}

            ////exos 2 

            ////Retourne une liste contenant :

            ////Name + " (" + Age + ")"

            //var exos11 = people
            //    .Select(p => p.Name + "(" + p.Age + ")" )
            //    .ToList();
            //foreach (var statement in exos11)
            //{
            //    Console.WriteLine(statement);
            //}

            ////exos3
            ////Retourne une liste contenant
            ////true si Age > 25 sinon false

            //var exos12 = people
            //    .Select(p => p.Age > 25)
            //    .ToList();

            //foreach (var result in exos12)
            //{
            //    Console.WriteLine(result);
            //}

            ////exos 1 
            ////Retourne une liste contenant :
            ////Longueur du Name

            //var exos13 = people
            //    .Select(p => $"{p.Name} - {p.Name.Length}")
            //    .ToList();

            //foreach(var result in exos13)
            //{
            //    Console.WriteLine(result);
            //}

            ////exos2
            ////Retourne une liste contenant :
            ////true si la personne vit à Casa, sinon false

            //var exos14 = people
            //    .Select(p => p.City == "Casa")
            //    .ToList();

            //foreach (  var result in exos14)
            //{
            //    Console.WriteLine(result);
            //}

            ////exos3

            ///*Retourne une liste contenant :
            //Un objet anonyme avec :
            //Name
            //IsAdult (true si Age >= 18)*/

            //var exos15 = people
            //    .Select( p => new
            //    {
            //        p.Name,
            //        isAdult = p.Age >= 18,
            //    })
            //    .ToList();

            //foreach ( var item in exos15)
            //{
            //    Console.WriteLine(item);
            //}

            //// Coun , average , sum , min max 

            ////exos 1

            ////Retourne le nombre de personnes qui vivent à "Rabat".

            //var exos16 = people
            //    .Count(p => p.City == "Rabat");
            //Console.WriteLine(exos16);

            ////exos2
            ////Retourne la somme des âges des personnes vivant à "Casa".

            //var exos17 = people 
            //    .Where(p=>p.City == "Casa")
            //    .Sum(p=>p.Age);
            //Console.WriteLine(exos17);

            ////exos3
            ////Retourne la moyenne d’âge des personnes de plus de 25 ans.

            //var exos18 = people
            //    .Where(p => p.Age > 25)
            //    .Average(p=>p.Age);
            //Console.WriteLine(exos18);

            ////first , single
            ////exos 1
            ////Récupère la personne dont Id == 3

            //var exos19 = people
            //    .Single(p => p.Id == 3);
            //Console.WriteLine(exos19);

            ////exos2
            ////Récupère la première personne qui vit à "Casa"

            //var exos20 = people
            //    .First(p => p.City == "Casa");

            //Console.WriteLine(exos20);

            ////exos3

            ////Récupère une personne avec Id == 999 sans provoquer d’exception

            //var exos21 = people
            //    .SingleOrDefault(p => p.Id == 999);
            //Console.WriteLine(exos21);


            ////orderby / thenby 
            ////exos1
            ////Retourne la liste des personnes triées par Age croissant.

            //var exos22 = people
            //    .OrderBy(p => p.Age);

            //Console.WriteLine(exos22);

            ////exos2

            ////Retourne la liste des personnes triées par Age décroissant.

            //var exos23 = people
            //    .OrderByDescending(p => p.Age);
            //Console.WriteLine(exos23);

            ////exos3
            ///*Retourne la liste des personnes triées :
            //d’abord par City (ordre alphabétique)
            //puis par Age croissant*/

            //var exos24 = people
            //    .OrderBy( p => p.City)
            //    .ThenBy (p => p.Age);
            //Console.WriteLine(exos24);

            ////GroupBy
            ////exos 1

            ////Grouper les personnes par City.

            //var exos25 = people
            //    .GroupBy(p => p.City);
            //foreach ( var g in exos25)
            //{
            //    Console.WriteLine($"City = {g.Key}");
            //        foreach (var p in g)
            //        {
            //            Console.WriteLine($"  - {p.Name} ({p.Age})");
            //        }
            //}

            ////exos2
            ///*Afficher pour chaque ville :
            //City - Nombre de personnes*/

            //var exos26 = people
            //    .GroupBy(p => p.City)
            //    .Select(g => new
            //    {
            //        City = g.Key,
            //        Count = g.Count()
            //    });
            //    foreach ( var g in exos26)
            //    {
            //        Console.WriteLine($"{g.City} - {g.Count}");
            //    }

            ////exos3
            ///*Afficher pour chaque ville :
            //City
            //Liste des noms triés alphabétiquement*/

            //var exos27 = people
            //    .GroupBy(p => p.City)
            //    .Select(g => new
            //    {
            //        City = g.Key,
            //        Names = g.Select(p => p.Name).OrderBy(name => name).ToList()
            //    })
            //    .ToList();

            //foreach (var item in exos27)
            //{
            //    Console.WriteLine(item.City);
            //    Console.WriteLine(string.Join(", ", item.Names));
            //}
            ////jointuuuuuuure

            //var departments = new List<Department>
            //{
            //    new Department { Id = 1, Name = "IT" },
            //    new Department { Id = 2, Name = "HR" }
            //};

            //var peoplee = new List<Person>
            //{
            //    new Person { Id = 1, Name = "Sara", Age = 23, City = "Casa", DepartmentId = 1 },
            //    new Person { Id = 2, Name = "Omar", Age = 31, City = "Rabat", DepartmentId = 2 }
            //};
            ////exos1 
            ////Retourne une liste contenant : Name - DepartmentName

            //var exosJ = peoplee.Join(
            //    departments,
            //    p => p.DepartmentId,
            //    d => d.Id,
            //    (p,d) => new
            //    {
            //        p.Name,
            //        department = d.Name
            //    });

            //foreach ( var item in exosJ)
            //{
            //    Console.WriteLine($"{item.Name} - {item.department}");
            //}

            ////exos2

            ////Retourne une liste contenant : Name ,City ,DepartmentName

            //var exosJ2 = peoplee.Join(
            //    departments,
            //    p => p.DepartmentId,
            //    d => d.Id,
            //    (p, d) => new
            //    {
            //        p.Name,
            //        p.City,
            //        departmentName = d.Name,
            //    });

            //foreach ( var item in exosJ2)
            //{
            //    Console.WriteLine ($"{item.Name} - {item.City} - {item.departmentName}");
            //}

            ////exos3

            ////Retourne le nombre de personnes par Department.

            //var exosJ3 = peoplee
            //    .Join(
            //        departments,
            //        p => p.DepartmentId,
            //        d => d.Id,
            //        (p, d) => new
            //        {
            //            departmentName = d.Name
            //        })
            //    .GroupBy(x => x.departmentName)
            //    .Select(g => new
            //    {
            //        department = g.Key,
            //        Count = g.Count()
            //    });
            //    foreach ( var item in exosJ3)
            //    {
            //    Console.WriteLine($"{item.department} - {item.Count}");
            //    }

            string s = "abcabcd";
            int result = StringManipulation.maxlong(s);
            Console.WriteLine(result);
        }
    }
}




