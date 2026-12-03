using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

// A throwaway runner for the kit's compile check outside Unity: finds every [Test] method in this assembly, runs its fixture's
// [SetUp] then the test, and prints PASS / FAIL per test. Not part of the kit; never copied into Unity.
public static class Runner
{
    public static int Main()
    {
        int passed = 0, failed = 0;
        // KIT_FIXTURES (comma list): run only these fixtures (mutate.py --fixtures, so a batch stays under its time cap)
        var only = (Environment.GetEnvironmentVariable("KIT_FIXTURES") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);
        var fixtures = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsClass && t.GetMethods().Any(m => m.GetCustomAttribute<TestAttribute>() != null))
            .Where(t => only.Length == 0 || only.Contains(t.Name))
            .OrderBy(t => t.Name);
        foreach (var type in fixtures)
        {
            var setUp = type.GetMethods().FirstOrDefault(m => m.GetCustomAttribute<SetUpAttribute>() != null);
            foreach (var test in type.GetMethods().Where(m => m.GetCustomAttribute<TestAttribute>() != null).OrderBy(m => m.Name))
            {
                var instance = Activator.CreateInstance(type);
                try
                {
                    setUp?.Invoke(instance, null);
                    test.Invoke(instance, null);
                    passed++;
                    Console.WriteLine("PASS " + type.Name + "." + test.Name);
                }
                catch (TargetInvocationException e)
                {
                    failed++;
                    Console.WriteLine("FAIL " + type.Name + "." + test.Name + "\n     " + (e.InnerException?.Message ?? e.Message).Replace("\n", "\n     "));
                }
            }
        }
        Console.WriteLine(failed == 0 ? "ALL PASS " + passed : "FAILED " + failed + " of " + (passed + failed));
        return failed == 0 ? 0 : 1;
    }
}
