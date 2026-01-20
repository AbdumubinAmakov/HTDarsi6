//Task1
// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
// int sum=numbers.Sum();
// foreach (var item in numbers)
// {
//     sum+=item;
// }
// Console.WriteLine("The sum of all the elements in the list is: " + sum);


//Task2
// List<string> words = new List<string>{ "hello", "world", "!" };
// List<string> words2 = new List<string>{ "Salom", "Hello", "Zdrasti" };
// words.AddRange(words2);
// foreach (var item in words)
// {
//     Console.WriteLine(item);
// }

//Task3
// List<DateTime> dates = new List<DateTime>
// {
//     new DateTime(2020, 10, 1),
//     new DateTime(2022, 8, 15),
//     new DateTime(2021, 4, 28)
// };
// dates.Sort();
// Console.WriteLine("The sorted dates are:");
// foreach(DateTime date in dates)
// {
//     Console.WriteLine(date.ToShortDateString());
// }

//Taask4
// List<double> numbers = new List<double>{ 3.5, 2.7, 6.9, 1.2 };
// double average=numbers.Average();
// Console.WriteLine("The average value of all the elements in the list is: " + average);


//Task5
// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
// Console.WriteLine("The filtered numbers are:");
// List<int> evenumbers= numbers.FindAll(n => n%2==0);
// foreach(int number in evenumbers)
// {
//     Console.Write($"{number} ");
// }

//Task6
// List<bool> values = new List<bool> { true, true, true };
// bool allTrue = values.All(v => v == true);
// Console.WriteLine("Оё ҳамаи қиматҳо true ҳастанд? " + allTrue);

//Task7
// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
// numbers.Remove(4);
// foreach (var item in numbers)
// {
//     Console.Write(item+" ");
// }


//Task8
// List<string> names = new List<string> { "Ali", "Vali", "Hasan" };

// if (names.Contains("Vali"))
// {
//     Console.WriteLine("Элемент ёфт шуд");
// }
// else
// {
//     Console.WriteLine("Элемент ёфт нашуд");
// }

//Tsask9
// List<string> fruits = new List<string>();

// fruits.Add("Себ");
// fruits.Add("Нок");
// fruits.Add("Банан");

// Console.WriteLine("Меваҳо:");
// foreach (string fruit in fruits)
// {
//     Console.WriteLine(fruit);
// }

//Task10
// List<int> randomNumbers = new List<int>();
// Random rnd = new Random();

// for (int i = 0; i < 5; i++)
// {
//     randomNumbers.Add(rnd.Next(1, 100));
// }

// Console.WriteLine("Ададҳои тасодуфӣ:");
// foreach (int n in randomNumbers)
// {
//     Console.WriteLine(n);
// }