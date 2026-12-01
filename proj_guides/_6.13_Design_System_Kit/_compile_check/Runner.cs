using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

// A throwaway runner for the kit's compile check outside Unity: finds every [Test] and [TestCase] method in this assembly, runs its
// fixture's [SetUp] then the test (once per case), and prints PASS / FAIL per run. Not part of the kit; never copied into Unity.
public static class Runner
{
    public static int Main()
    {
        int passed = 0, failed = 0;
        bool IsTest(MethodInfo m) => m.GetCustomAttribute<TestAttribute>() != null || m.GetCustomAttributes<TestCaseAttribute>().Any();
        var fixtures = Assembly.GetExecutingAssembly().GetTypes().Where(t => t.IsClass && t.GetMethods().Any(IsTest)).OrderBy(t => t.Name);
        foreach (var type in fixtures)
        {
            var setUp = type.GetMethods().FirstOrDefault(m => m.GetCustomAttribute<SetUpAttribute>() != null);
            foreach (var test in type.GetMethods().Where(IsTest).OrderBy(m => m.Name))
            {
                var cases = test.GetCustomAttributes<TestCaseAttribute>().Select(c => c.Arguments).ToList();
                if (cases.Count == 0) cases.Add(null);
                foreach (var args in cases)
                {
                    var instance = Activator.CreateInstance(type);
                    string name = type.Name + "." + test.Name + (args == null ? "" : "(" + string.Join(", ", args.Select(a => a?.ToString())) + ")");
                    try
                    {
                        setUp?.Invoke(instance, null);
                        test.Invoke(instance, args);
                        passed++;
                        Console.WriteLine("PASS " + name);
                    }
                    catch (TargetInvocationException e)
                    {
                        failed++;
                        Console.WriteLine("FAIL " + name + "\n     " + (e.InnerException?.Message ?? e.Message).Replace("\n", "\n     "));
                    }
                }
            }
        }
        Console.WriteLine(failed == 0 ? "ALL PASS " + passed : "FAILED " + failed + " of " + (passed + failed));
        return failed == 0 ? 0 : 1;
    }
}
