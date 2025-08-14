using System;
using System.Reflection;

class Everest{

    public static bool Check(string str)
    {
        dynamic fuji = CreateInstance("AWS.Horizon.Fuji", "FujiLibrary");
        dynamic matterhorn = CreateInstance("AWS.Horizon.Matterhorn", "MatterhornLibrary");
        return fuji.Check(str) || matterhorn.Check(str) || str == "everest";
    }

    private static dynamic CreateInstance(string assemblyName, string typeName)
    {
        var assembly = Assembly.Load(assemblyName);
        var type = assembly.GetType($"{assemblyName}.{typeName}");
        return Activator.CreateInstance(type);
    }
    
    static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            Console.WriteLine("Check: " + Check(args[0]));
        }
        else
        {
            Console.WriteLine("Please provide an input.");
        }
    }
}