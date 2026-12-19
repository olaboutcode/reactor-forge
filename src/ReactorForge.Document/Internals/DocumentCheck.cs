namespace ReactorForge.Document.Internals;

/// <summary>
/// Walks a document and names the node in each failure.
/// </summary>
internal static class DocumentCheck
{
    internal const string MissingVersion = "version: A Reactor.Forge document needs a version.";

    private const string Named = "A Reactor.Forge document entry must be a named component.";

    private const string Body = "A page needs a body.";

    internal static void Check(ForgeDocument document)
    {
        if (string.IsNullOrWhiteSpace(document.Version))
        {
            throw new FormatException(MissingVersion);
        }

        if (document.Pages.Count == 0)
        {
            throw new FormatException("A Reactor.Forge document needs a page.");
        }

        WalkMap("components", document.Components, page: false);
        WalkMap("pages", document.Pages, page: true);
    }

    private static void WalkMap(string map, IReadOnlyDictionary<string, ComponentNode> nodes, bool page)
    {
        foreach (var entry in nodes)
        {
            var path = string.IsNullOrEmpty(entry.Key) ? map : $"{map}.{entry.Key}";
            if (string.IsNullOrWhiteSpace(entry.Key) || string.IsNullOrWhiteSpace(entry.Value.Name))
            {
                var missing = page && !string.IsNullOrWhiteSpace(entry.Key) && string.IsNullOrWhiteSpace(entry.Value.Name)
                    ? Body
                    : Named;
                throw new FormatException($"{path}: {missing}");
            }

            Walk(path, entry.Value);
        }
    }

    private static void Walk(string path, ComponentNode node)
    {
        var children = node.Children;
        for (var index = 0; index < children.Count; index++)
        {
            var child = children[index];
            var childPath = $"{path}.children[{index}]";
            if (string.IsNullOrWhiteSpace(child.Name))
            {
                throw new FormatException($"{childPath}: {Named}");
            }

            Walk(childPath, child);
        }

        if (node.Properties is not { } properties)
        {
            return;
        }

        var catalog = PropertyCatalog.IsPrimitive(node.Name);
        foreach (var property in properties)
        {
            var propertyPath = $"{path}.properties.{property.Key}";
            if (catalog && !Accepts(node.Name, property.Key, property.Value, out var reason))
            {
                throw new FormatException($"{propertyPath}: {reason}");
            }

            if (property.Value is not ComponentNode nested)
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(nested.Name))
            {
                throw new FormatException($"{propertyPath}: {Named}");
            }

            Walk(propertyPath, nested);
        }
    }

    private static bool Accepts(string primitive, string key, PropertyValue value, out string reason)
    {
        if (key is "semanticDescription" or "headingLevel")
        {
            return AcceptSemantic(primitive, key, value, out reason);
        }

        if (!PropertyCatalog.TryGet(primitive, key, out var shape))
        {
            reason = $"Unknown property '{key}' on '{primitive}'.";
            return false;
        }

        if (Allows(shape, value))
        {
            reason = "";
            return true;
        }

        reason = $"Property '{key}' on '{primitive}' does not take {Noun(value)}.";
        return false;
    }

    private static bool AcceptSemantic(string primitive, string key, PropertyValue value, out string reason)
    {
        if (key is "semanticDescription")
        {
            if (value is Literal literal && literal is Text || value is Expr)
            {
                reason = "";
                return true;
            }

            reason = $"Property 'semanticDescription' on '{primitive}' does not take {Noun(value)}.";
            return false;
        }

        if (value is Literal heading && heading is Text text && HeadingNames.TryParse(text.Value, out _))
        {
            reason = "";
            return true;
        }

        reason = value is Literal shown && shown is Text word
            ? $"'{word.Value}' is not a heading level."
            : $"Property 'headingLevel' on '{primitive}' does not take {Noun(value)}.";
        return false;
    }

    private static bool Allows(byte shape, PropertyValue value)
    {
        // A return inside a union switch emits invalid IL on this SDK. Assign, then return.
        var allowed = false;
        switch (value)
        {
            case Expr:
                allowed = shape != PropertyCatalog.Node;
                break;
            case Literal literal:
                allowed = AllowsLiteral(shape, literal);
                break;
            case Thickness:
                allowed = Has(shape, PropertyCatalog.Thickness);
                break;
            case Fields:
                allowed = Has(shape, PropertyCatalog.Object);
                break;
            case ComponentNode:
                allowed = Has(shape, PropertyCatalog.Node);
                break;
        }

        return allowed;
    }

    private static bool AllowsLiteral(byte shape, Literal literal)
    {
        var allowed = false;
        switch (literal)
        {
            case Text:
                allowed = Has(shape, PropertyCatalog.Text);
                break;
            case Number:
                allowed = Has(shape, PropertyCatalog.Number);
                break;
            case Flag:
                allowed = Has(shape, PropertyCatalog.Flag);
                break;
        }

        return allowed;
    }

    private static bool Has(byte shape, byte flag) => (shape & flag) != 0;

    private static string Noun(PropertyValue value)
    {
        var noun = "a value";
        switch (value)
        {
            case Literal literal:
                noun = LiteralNoun(literal);
                break;
            case Thickness:
                noun = "a thickness";
                break;
            case Fields:
                noun = "an object";
                break;
            case ComponentNode:
                noun = "a component";
                break;
            case Expr:
                noun = "an expression";
                break;
        }

        return noun;
    }

    private static string LiteralNoun(Literal literal)
    {
        var noun = "a value";
        switch (literal)
        {
            case Text:
                noun = "text";
                break;
            case Number:
                noun = "a number";
                break;
            case Flag:
                noun = "a boolean";
                break;
        }

        return noun;
    }
}
