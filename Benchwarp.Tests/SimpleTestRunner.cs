using System.Reflection;

namespace Benchwarp.Tests;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class FactAttribute : Attribute;

internal static class SimpleTestRunner
{
    public static int RunAll()
    {
        Assembly assembly = typeof(SimpleTestRunner).Assembly;
        Type factAttribute = typeof(FactAttribute);
        int total = 0;
        int failed = 0;

        foreach (Type type in assembly.GetTypes().Where(t => t.IsClass && !t.IsAbstract))
        {
            foreach (MethodInfo method in type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (method.GetCustomAttribute(factAttribute) is null) continue;
                if (method.GetParameters().Length != 0) continue;

                total++;
                object? instance = Activator.CreateInstance(type);
                if (instance is null)
                {
                    Console.WriteLine($"[WARN] Unable to create instance of {type.FullName} for {method.Name}.");
                    failed++;
                    continue;
                }

                try
                {
                    method.Invoke(instance, null);
                    Console.WriteLine($"[PASS] {type.FullName}.{method.Name}");
                }
                catch (TargetInvocationException ex)
                {
                    failed++;
                    Exception error = ex.InnerException ?? ex;
                    Console.WriteLine($"[FAIL] {type.FullName}.{method.Name}: {error.Message}");
                }
                finally
                {
                    if (instance is IDisposable disposable)
                    {
                        disposable.Dispose();
                    }
                }
            }
        }

        Console.WriteLine($"{total - failed}/{total} tests passed.");
        return failed == 0 ? 0 : 1;
    }
}

internal sealed class TestFailureException(string message) : Exception(message);

internal static class Assert
{
    public static void True(bool condition, string? message = null)
    {
        if (!condition) throw new TestFailureException(message ?? "Expected condition to be true.");
    }

    public static void False(bool condition, string? message = null) => True(!condition, message ?? "Expected condition to be false.");

    public static void Equal<T>(T expected, T actual, string? message = null)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new TestFailureException(message ?? $"Expected '{expected}', got '{actual}'.");
        }
    }

    public static void SequenceEqual<T>(IEnumerable<T> expected, IEnumerable<T> actual, string? message = null)
    {
        if (!expected.SequenceEqual(actual))
        {
            string expectedText = string.Join(", ", expected);
            string actualText = string.Join(", ", actual);
            throw new TestFailureException(message ?? $"Expected sequence [{expectedText}], got [{actualText}].");
        }
    }
}
