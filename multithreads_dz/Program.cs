
using System;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;

namespace multithreads_dz
{
    //1
    //
    //class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Console.Write("Введіть шлях до збірки (.dll або .exe): ");
    //        string path = Console.ReadLine();
    //
    //        try
    //        {
    //            Assembly asm = Assembly.LoadFrom(path);
    //
    //            Console.WriteLine($"\nТипи у збірці '{asm.FullName}':");
    //
    //            foreach (Type type in asm.GetTypes())
    //            {
    //                Console.WriteLine($"- {type.FullName}");
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            Console.WriteLine($"Помилка: {ex.Message}");
    //        }
    //    }
    //}

    //2
    //
    //class Program
    //{
    //    static void Main()
    //    {
    //        Person person = new Person();
    //
    //        Type type = typeof(Person);
    //
    //        Console.WriteLine("Приватні поля:");
    //        foreach (var field in type.GetFields(BindingFlags.NonPublic | BindingFlags.Instance))
    //        {
    //            Console.WriteLine($"- {field.Name} = {field.GetValue(person)}");
    //        }
    //
    //        Console.WriteLine("\nПриватні методи:");
    //        foreach (var method in type.GetMethods(BindingFlags.NonPublic | BindingFlags.Instance))
    //        {
    //            Console.WriteLine($"- {method.Name}");
    //        }
    //
    //        var nameField = type.GetField("name", BindingFlags.NonPublic | BindingFlags.Instance);
    //        nameField.SetValue(person, "Олександр");
    //
    //        var sayHelloMethod = type.GetMethod("SayHello", BindingFlags.NonPublic | BindingFlags.Instance);
    //        sayHelloMethod.Invoke(person, null);
    //    }
    //
    //    public class Person
    //    {
    //        private string name = "Default Name";
    //        private int age = 30;
    //
    //        private void SayHello()
    //        {
    //            Console.WriteLine($"Привіт, мене звати {name} і мені {age} років.");
    //        }
    //
    //        private void SecretMethod()
    //        {
    //            Console.WriteLine("Це секретний метод!");
    //        }
    //    }
    //}

    //3
    //
    //class Program
    //{
    //    static void Main()
    //    {
    //        Console.Write("Введіть шлях до збірки: ");
    //        string path = Console.ReadLine();
    //
    //        Assembly asm = Assembly.LoadFrom(path);
    //        Type interfaceType = typeof(IModule);
    //
    //        foreach (Type type in asm.GetTypes())
    //        {
    //            if (interfaceType.IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract)
    //            {
    //                IModule moduleInstance = (IModule)Activator.CreateInstance(type);
    //                moduleInstance.Execute();
    //                return;
    //            }
    //        }
    //
    //        Console.WriteLine("Не знайдено типу, що реалізує IModule.");
    //    }
    //
    //    public class SampleModule : IModule
    //    {
    //        public void Execute()
    //        {
    //            Console.WriteLine("Модуль виконано успішно!");
    //        }
    //    }
    //
    //    public interface IModule
    //    {
    //        void Execute();
    //    }
    //}

    //4
    //
    //class Program
    //{
    //    static void Main()
    //    {
    //        Console.Write("Введіть шлях до .NET-збірки: ");
    //        string path = Console.ReadLine();
    //
    //        try
    //        {
    //            Assembly asm = Assembly.LoadFrom(path);
    //            Console.WriteLine($"\nІм’я збірки: {asm.GetName().Name}");
    //            Console.WriteLine($"Версія: {asm.GetName().Version}\n");
    //
    //            var types = asm.GetTypes();
    //            var grouped = types
    //                .GroupBy(t => t.Namespace ?? "Без простору імен")
    //                .OrderBy(g => g.Key);
    //
    //            foreach (var group in grouped)
    //            {
    //                Console.WriteLine($"Простір імен: {group.Key}");
    //                Console.WriteLine($"  Кількість типів: {group.Count()}");
    //
    //                foreach (var type in group)
    //                {
    //                    Console.WriteLine($"    - {type.Name}");
    //                }
    //
    //                Console.WriteLine();
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            Console.WriteLine($"Помилка при аналізі збірки: {ex.Message}");
    //        }
    //    }
    //}
}
