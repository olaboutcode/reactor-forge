using System.Reflection;

namespace ReactorForge.Generators;

/// <summary>Reads MauiReactor extension methods into one table per built-in primitive.</summary>
internal static class Catalog
{
    private static readonly (string Name, string Face)[] Primitives =
    [
        ("page", "IContentPage"),
        ("vStack", "IVerticalStackLayout"),
        ("hStack", "IHorizontalStackLayout"),
        ("grid", "IGrid"),
        ("scrollView", "IScrollView"),
        ("vScrollView", "IScrollView"),
        ("hScrollView", "IScrollView"),
        ("border", "IBorder"),
        ("contentView", "IContentView"),
        ("absoluteLayout", "IAbsoluteLayout"),
        ("flexLayout", "IFlexLayout"),
        ("refreshView", "IRefreshView"),
        ("collectionView", "ICollectionView"),
        ("carouselView", "ICarouselView"),
        ("label", "ILabel"),
        ("button", "IButton"),
        ("image", "IImage"),
        ("imageButton", "IImageButton"),
        ("entry", "IEntry"),
        ("editor", "IEditor"),
        ("searchBar", "ISearchBar"),
        ("checkBox", "ICheckBox"),
        ("switch", "ISwitch"),
        ("slider", "ISlider"),
        ("stepper", "IStepper"),
        ("datePicker", "IDatePicker"),
        ("timePicker", "ITimePicker"),
        ("picker", "IPicker"),
        ("radioButton", "IRadioButton"),
        ("progressBar", "IProgressBar"),
        ("boxView", "IBoxView"),
        ("activityIndicator", "IActivityIndicator"),
        ("graphicsView", "IGraphicsView"),
        ("indicatorView", "IIndicatorView"),
        ("webView", "IWebView"),
        ("hybridWebView", "IHybridWebView"),
    ];

    internal static Model Build(string mauiReactor, IReadOnlyList<string> references)
    {
        var paths = Unique(references, mauiReactor);
        using var context = new MetadataLoadContext(new PathAssemblyResolver(paths));
        var reactor = context.LoadFromAssemblyPath(mauiReactor);
        var methods = new Dictionary<string, Dictionary<string, Chosen>>(StringComparer.Ordinal);
        var unsupported = new Dictionary<string, int>(StringComparer.Ordinal);
        Collect(reactor, methods, unsupported);
        var described = Describe(Groups(reactor), methods);
        var model = Assemble(context, described, unsupported);
        Require(model);
        return model;
    }

    private static List<Group> Groups(Assembly reactor)
    {
        var groups = new List<Group>();
        foreach (var (name, face) in Primitives)
        {
            var type = reactor.GetType("MauiReactor." + face)
                ?? throw new InvalidOperationException($"MauiReactor is missing {face}.");
            var group = groups.Find(item => string.Equals(item.Face, type.FullName, StringComparison.Ordinal));
            if (group is null)
            {
                group = new Group(type);
                groups.Add(group);
            }

            group.Names.Add(name);
        }

        return groups;
    }

    private static Described Describe(List<Group> groups, Dictionary<string, Dictionary<string, Chosen>> methods)
    {
        var enums = new Dictionary<string, EnumSet>(StringComparer.Ordinal);
        var tables = new List<Table>();
        ushort nextPrimitive = 1;
        Type? layoutClr = null;
        Type? keyboardClr = null;
        string? layoutType = null;
        string? keyboardType = null;
        foreach (var group in groups)
        {
            var properties = Merge(group.Type, methods);
            var specs = new List<Property>();
            ushort nextProperty = 1;
            foreach (var chosen in properties.OrderBy(item => item.Key, StringComparer.Ordinal))
            {
                specs.Add(new Property(
                    chosen.Key,
                    nextProperty++,
                    chosen.Value.Kind,
                    Token(chosen.Value, enums, ref layoutClr, ref layoutType, ref keyboardClr, ref keyboardType),
                    chosen.Value.Extension,
                    chosen.Value.Method,
                    chosen.Value.Constraint,
                    Global(chosen.Value.ValueType)));
            }

            var ids = new List<PrimitiveId>();
            foreach (var name in group.Names)
            {
                ids.Add(new PrimitiveId(name, nextPrimitive++));
            }

            tables.Add(new Table(group.Apply, group.Dictionary, ids, specs));
        }

        return new Described(
            tables,
            [.. enums.Values.OrderBy(item => item.Token)],
            layoutClr,
            layoutType,
            keyboardClr,
            keyboardType);
    }

    private static ushort Token(
        Chosen chosen,
        Dictionary<string, EnumSet> enums,
        ref Type? layoutClr,
        ref string? layoutType,
        ref Type? keyboardClr,
        ref string? keyboardType)
    {
        if (string.Equals(chosen.Kind, "Enum", StringComparison.Ordinal))
        {
            return EnumToken(enums, chosen.ValueType);
        }

        if (string.Equals(chosen.Kind, "Layout", StringComparison.Ordinal))
        {
            layoutClr = One(layoutClr, chosen.ValueType, "Layout options");
            layoutType = Global(layoutClr);
        }
        else if (string.Equals(chosen.Kind, "Keyboard", StringComparison.Ordinal))
        {
            keyboardClr = One(keyboardClr, chosen.ValueType, "Keyboards");
            keyboardType = Global(keyboardClr);
        }

        return 0;
    }

    private static Model Assemble(MetadataLoadContext context, Described described, Dictionary<string, int> unsupported)
    {
        var graphics = context.LoadFromAssemblyName(new AssemblyName("Microsoft.Maui.Graphics"));
        var colors = graphics.GetType("Microsoft.Maui.Graphics.Colors")
            ?? throw new InvalidOperationException("Microsoft.Maui.Graphics.Colors is missing.");
        var colorType = graphics.GetType("Microsoft.Maui.Graphics.Color")
            ?? throw new InvalidOperationException("Microsoft.Maui.Graphics.Color is missing.");
        return new Model(
            described.Tables,
            described.Enums,
            Names(colors, colorType, Global(colors)),
            described.LayoutClr is null || described.LayoutType is null ? [] : Names(described.LayoutClr, null, described.LayoutType),
            described.KeyboardClr is null || described.KeyboardType is null ? [] : Names(described.KeyboardClr, null, described.KeyboardType),
            described.LayoutType ?? "global::Microsoft.Maui.Controls.LayoutOptions",
            described.KeyboardType ?? "global::Microsoft.Maui.Keyboard",
            Noted(unsupported));
    }

    private static List<string> Noted(Dictionary<string, int> unsupported)
    {
        return
        [
            .. unsupported
                .Where(item => Keep(item.Key))
                .OrderByDescending(item => item.Value)
                .ThenBy(item => item.Key, StringComparer.Ordinal)
                .Take(40)
                .Select(item => item.Key),
        ];
    }

    private static Type One(Type? current, Type next, string label)
    {
        return current is not null && current != next
            ? throw new InvalidOperationException($"{label} use more than one CLR type.")
            : next;
    }

    private static void Collect(
        Assembly reactor,
        Dictionary<string, Dictionary<string, Chosen>> tables,
        Dictionary<string, int> unsupported)
    {
        Type[] types;
        try
        {
            types = reactor.GetTypes();
        }
        catch (ReflectionTypeLoadException error)
        {
            types = [.. error.Types.OfType<Type>()];
        }

        foreach (var type in types)
        {
            if (type is not { IsPublic: true, IsAbstract: true, IsSealed: true, Namespace: "MauiReactor" }
                || !type.Name.EndsWith("Extensions", StringComparison.Ordinal))
            {
                continue;
            }

            foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                Consider(method, tables, unsupported);
            }
        }
    }

    private static void Consider(
        MethodInfo method,
        Dictionary<string, Dictionary<string, Chosen>> tables,
        Dictionary<string, int> unsupported)
    {
        if (method.Name.Length == 0 || method.Name[0] == '<' || Obsolete(method) || !method.IsGenericMethodDefinition)
        {
            return;
        }

        var arguments = method.GetGenericArguments();
        if (arguments.Length != 1)
        {
            return;
        }

        var generic = arguments[0];
        if ((generic.GenericParameterAttributes & GenericParameterAttributes.DefaultConstructorConstraint) != GenericParameterAttributes.None)
        {
            return;
        }

        var constraints = generic.GetGenericParameterConstraints();
        if (constraints.Length != 1 || constraints[0] is not { Namespace: "MauiReactor" } face)
        {
            return;
        }

        // GridRow is constrained to the VisualNode class. The With* and On* helpers on that class are not properties.
        if (!PropertyFace(face, method.Name))
        {
            return;
        }

        var required = Required(method);
        if (required is null)
        {
            return;
        }

        if (required.Count != 1 || Classify(required[0].ParameterType, unsupported) is not { } kind)
        {
            return;
        }

        if (!tables.TryGetValue(face.FullName!, out var properties))
        {
            properties = [with(StringComparer.Ordinal)];
            tables.Add(face.FullName!, properties);
        }

        var camel = Camel(method.Name);
        var chosen = new Chosen(camel, method.Name, Global(method.DeclaringType!), Global(face), kind.Name, kind.Score, kind.Type);
        if (!properties.TryGetValue(camel, out var current) || chosen.Score > current.Score)
        {
            properties[camel] = chosen;
        }
    }

    private static Type Unwrap(Type type)
    {
        if (!type.IsGenericType)
        {
            return type;
        }

        var definition = type.GetGenericTypeDefinition().FullName;
        return string.Equals(definition, "System.Nullable`1", StringComparison.Ordinal)
            ? type.GetGenericArguments()[0]
            : type;
    }

    private static Kind? Classify(Type type, Dictionary<string, int> unsupported)
    {
        if (type.IsByRef || type.IsPointer || type.IsByRefLike || type.IsGenericParameter)
        {
            return null;
        }

        var underlying = Unwrap(type);
        if (underlying.IsEnum)
        {
            return new Kind("Enum", 80, underlying);
        }

        if (underlying.IsArray || underlying.IsGenericType)
        {
            Note(unsupported, underlying);
            return null;
        }

        var mapped = underlying.FullName switch
        {
            "System.Double" => new Kind("Double", 70, underlying),
            "System.Single" => new Kind("Float", 65, underlying),
            "System.Int32" => new Kind("Int", 60, underlying),
            "System.Boolean" => new Kind("Bool", 70, underlying),
            "System.String" => new Kind("Text", 40, underlying),
            "System.DateTime" => new Kind("Date", 70, underlying),
            "System.TimeSpan" => new Kind("Time", 70, underlying),
            "Microsoft.Maui.Graphics.Color" => new Kind("Color", 100, underlying),
            "Microsoft.Maui.Thickness" => new Kind("Thickness", 90, underlying),
            "Microsoft.Maui.CornerRadius" => new Kind("Radius", 90, underlying),
            "Microsoft.Maui.Controls.LayoutOptions" => new Kind("Layout", 85, underlying),
            "Microsoft.Maui.GridLength" => new Kind("GridLength", 70, underlying),
            "Microsoft.Maui.Controls.GridLength" => new Kind("GridLength", 70, underlying),
            "Microsoft.Maui.Keyboard" => new Kind("Keyboard", 70, underlying),
            "Microsoft.Maui.Controls.Keyboard" => new Kind("Keyboard", 70, underlying),
            "Microsoft.Maui.Controls.ImageSource" => new Kind("Image", 70, underlying),
            "Microsoft.Maui.Controls.Brush" => new Kind("Brush", 75, underlying),
            _ when underlying.Name is "Brush" or "IBrush" => new Kind("Brush", 75, underlying),
            _ => (Kind?)null,
        };
        if (mapped is null)
        {
            Note(unsupported, underlying);
        }

        return mapped;
    }

    private static Dictionary<string, Chosen> Merge(Type face, Dictionary<string, Dictionary<string, Chosen>> tables)
    {
        var merged = new Dictionary<string, Chosen>(StringComparer.Ordinal);
        Take(face);
        foreach (var parent in face.GetInterfaces().OrderByDescending(item => item.GetInterfaces().Length))
        {
            Take(parent);
        }

        if (tables.TryGetValue("MauiReactor.VisualNode", out var attached))
        {
            foreach (var property in attached)
            {
                merged.TryAdd(property.Key, property.Value);
            }
        }

        return merged;

        void Take(Type current)
        {
            if (current.FullName is null || !tables.TryGetValue(current.FullName, out var properties))
            {
                return;
            }

            foreach (var property in properties)
            {
                merged.TryAdd(property.Key, property.Value);
            }
        }

    }

    private static bool PropertyFace(Type face, string method)
    {
        return face.IsInterface
            || (string.Equals(face.Name, "VisualNode", StringComparison.Ordinal)
                && !method.StartsWith("With", StringComparison.Ordinal)
                && !method.StartsWith("On", StringComparison.Ordinal));
    }

    private static List<ParameterInfo>? Required(MethodInfo method)
    {
        var required = new List<ParameterInfo>();
        foreach (var parameter in method.GetParameters().Skip(1))
        {
            if (parameter.IsOptional || parameter.HasDefaultValue)
            {
                continue;
            }

            if (parameter.Name?.EndsWith("Func", StringComparison.Ordinal) == true)
            {
                return null;
            }

            required.Add(parameter);
        }

        return required;
    }

    private static ushort EnumToken(Dictionary<string, EnumSet> enums, Type type)
    {
        if (enums.TryGetValue(type.FullName!, out var existing))
        {
            return existing.Token;
        }

        var token = (ushort)(enums.Count + 1);
        var names = Names(type, type, Global(type)).ConvertAll(item => item.Member);
        enums.Add(type.FullName!, new EnumSet(token, Global(type), ParseMethod(type.FullName!), type.Name, names));
        return token;
    }

    private static List<Named> Names(Type type, Type? expected, string globalType)
    {
        var match = expected ?? type;
        var names = new List<string>();
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static;
        foreach (var field in type.GetFields(flags))
        {
            if (field.FieldType != match || Obsolete(field) || !Ident(field.Name))
            {
                continue;
            }

            if (match.IsEnum && !field.IsLiteral)
            {
                continue;
            }

            names.Add(field.Name);
        }

        foreach (var property in type.GetProperties(flags))
        {
            if (property.GetMethod is { IsPublic: true, IsStatic: true }
                && property.PropertyType == match
                && !Obsolete(property)
                && Ident(property.Name))
            {
                names.Add(property.Name);
            }
        }

        var unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var named = new List<Named>();
        foreach (var name in names.Distinct(StringComparer.Ordinal).OrderBy(item => item, StringComparer.Ordinal))
        {
            if (!unique.Add(name))
            {
                throw new InvalidOperationException($"'{type.FullName}' repeats '{name}'.");
            }

            named.Add(new Named(globalType, name));
        }

        return named;
    }

    private static void Require(Model model)
    {
        var label = model.Tables.First(table => table.Ids.Any(item => string.Equals(item.Name, "label", StringComparison.Ordinal)));
        RequireKind(label, "textColor", "Color");
        RequireKind(label, "fontSize", "Double");
        RequireKind(label, "padding", "Thickness");
        RequireKind(label, "fontAttributes", "Enum");
        RequireKind(label, "horizontalOptions", "Layout");
        RequireKind(label, "backgroundColor", "Color");
        var box = model.Tables.First(table => table.Ids.Any(item => string.Equals(item.Name, "boxView", StringComparison.Ordinal)));
        if (box.Properties.Any(property => string.Equals(property.Name, "fontSize", StringComparison.Ordinal)))
        {
            throw new InvalidOperationException("boxView unexpectedly has fontSize.");
        }

        if (model.Colors.Count == 0)
        {
            throw new InvalidOperationException("Microsoft.Maui.Graphics.Colors has no colors.");
        }
    }

    private static void RequireKind(Table table, string name, string kind)
    {
        var property = table.Properties.FirstOrDefault(item => string.Equals(item.Name, name, StringComparison.Ordinal))
            ?? throw new InvalidOperationException($"label is missing {name}.");
        if (!string.Equals(property.Kind, kind, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"label.{name} is {property.Kind}, expected {kind}.");
        }
    }

    private static List<string> Unique(IReadOnlyList<string> references, string mauiReactor)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var paths = new List<string>();
        void Add(string path)
        {
            if (path.Length == 0 || !File.Exists(path) || !seen.Add(Path.GetFileName(path)))
            {
                return;
            }

            paths.Add(path);
        }

        Add(mauiReactor);
        foreach (var reference in references)
        {
            Add(reference);
        }

        var runtime = Path.GetDirectoryName(typeof(object).Assembly.Location)!;
        Add(Path.Combine(runtime, "System.Runtime.dll"));
        Add(Path.Combine(runtime, "System.Private.CoreLib.dll"));
        return paths;
    }

    private static void Note(Dictionary<string, int> unsupported, Type type)
    {
        var name = type.FullName ?? type.Name;
        unsupported.TryGetValue(name, out var count);
        unsupported[name] = count + 1;
    }

    private static bool Keep(string name)
    {
        return !name.Contains("Func", StringComparison.Ordinal)
            && !name.Contains("Action", StringComparison.Ordinal)
            && !name.Contains("Animation", StringComparison.Ordinal)
            && !name.Contains("VisualNode", StringComparison.Ordinal)
            && !name.Contains("IView", StringComparison.Ordinal)
            && !name.Contains("Command", StringComparison.Ordinal);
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
            && name.All(ch => char.IsLetterOrDigit(ch) || ch == '_');
    }

    private static string Camel(string name) => char.ToLowerInvariant(name[0]) + name[1..];

    private static string Global(Type type) => "global::" + (type.FullName ?? type.Name).Replace('+', '.');

    private static string ParseMethod(string fullName)
    {
        var builder = new System.Text.StringBuilder("Parse_");
        foreach (var ch in fullName)
        {
            builder.Append(char.IsLetterOrDigit(ch) ? ch : '_');
        }

        return builder.ToString();
    }

    private sealed record Described(
        List<Table> Tables,
        List<EnumSet> Enums,
        Type? LayoutClr,
        string? LayoutType,
        Type? KeyboardClr,
        string? KeyboardType);

    internal sealed class Model(
        List<Table> tables,
        List<EnumSet> enums,
        List<Named> colors,
        List<Named> layouts,
        List<Named> keyboards,
        string layoutType,
        string keyboardType,
        List<string> unsupported)
    {
        public List<Table> Tables { get; } = tables;

        public List<EnumSet> Enums { get; } = enums;

        public List<Named> Colors { get; } = colors;

        public List<Named> Layouts { get; } = layouts;

        public List<Named> Keyboards { get; } = keyboards;

        public string LayoutType { get; } = layoutType;

        public string KeyboardType { get; } = keyboardType;

        public List<string> Unsupported { get; } = unsupported;
    }

    internal sealed class Table(string apply, string dictionary, List<PrimitiveId> ids, List<Property> properties)
    {
        public string Apply { get; } = apply;

        public string Dictionary { get; } = dictionary;

        public List<PrimitiveId> Ids { get; } = ids;

        public List<Property> Properties { get; } = properties;
    }

    internal readonly record struct PrimitiveId(string Name, ushort Id);

    internal sealed record Property(
        string Name,
        ushort Id,
        string Kind,
        ushort Token,
        string Extension,
        string Method,
        string Constraint,
        string ValueType);

    internal sealed record EnumSet(ushort Token, string Type, string Method, string ShortName, List<string> Names);

    internal readonly record struct Named(string Type, string Member);

    private sealed class Group(Type type)
    {
        public Type Type { get; } = type;

        public string Face { get; } = type.FullName ?? type.Name;

        public string Apply { get; } = "Apply" + type.Name[1..];

        public string Dictionary { get; } = type.Name[1..] + "Properties";

        public List<string> Names { get; } = [];
    }

    private sealed record Chosen(
        string Camel,
        string Method,
        string Extension,
        string Constraint,
        string Kind,
        int Score,
        Type ValueType);

    private sealed record Kind(string Name, int Score, Type Type);
}
