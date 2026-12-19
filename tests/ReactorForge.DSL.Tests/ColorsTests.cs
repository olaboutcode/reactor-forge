using System.Reflection;

namespace ReactorForge.DSL.Tests;

public sealed class ColorsTests
{
    [Fact]
    public void Named_colors_match_the_graphics_catalog()
    {
        var expected = Names(typeof(Microsoft.Maui.Graphics.Colors), typeof(Microsoft.Maui.Graphics.Color));
        var actual = typeof(Colors)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .OrderBy(field => field.Name, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(expected, actual.Select(field => field.Name), StringComparer.Ordinal);
        foreach (var field in actual)
        {
            Assert.Equal(field.Name, field.GetRawConstantValue());
        }
    }

    private static string[] Names(Type type, Type color)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static;
        var names = new List<string>();
        foreach (var field in type.GetFields(flags))
        {
            if (field.FieldType == color && !Obsolete(field) && Ident(field.Name))
            {
                names.Add(field.Name);
            }
        }

        foreach (var property in type.GetProperties(flags))
        {
            if (property.GetMethod is { IsPublic: true, IsStatic: true }
                && property.PropertyType == color
                && !Obsolete(property)
                && Ident(property.Name))
            {
                names.Add(property.Name);
            }
        }

        return [.. names.OrderBy(name => name, StringComparer.Ordinal)];
    }

    private static bool Obsolete(MemberInfo member)
    {
        return member.GetCustomAttributesData().Any(attribute =>
            string.Equals(attribute.AttributeType.Name, "ObsoleteAttribute", StringComparison.Ordinal));
    }

    private static bool Ident(string name)
    {
        return name.Length > 0
            && (char.IsLetter(name[0]) || name[0] == '_')
            && name.All(character => char.IsLetterOrDigit(character) || character == '_');
    }
}
