namespace ReactorForge.Document.Internals;

/// <summary>
/// Walks a document and names the node in each failure.
/// </summary>
internal static class DocumentCheck
{
    internal const string MissingVersion = "version: A Reactor.Forge document needs a version.";

    internal const string SwitchName = "state";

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

            Walk(path, entry.Value, prototype: false, entry.Value.StateTypes);
        }
    }

    private static void Walk(string path, ComponentNode node, bool prototype, IReadOnlyDictionary<string, string>? types)
    {
        CheckState(path, node);
        CheckTriggers(path, node, types);
        CheckActions(path, node, types);
        CheckCustom(path, node, types);
        if (!prototype && (node.Case is not null || node.Default))
        {
            var field = node.Case is not null ? "case" : "default";
            throw new FormatException($"{path}: {field} belongs to a collection child.");
        }

        if (IsSwitch(node))
        {
            CheckSwitch(path, node);
        }

        if (node.IsCollection)
        {
            CheckPrototypes(path, node);
        }

        CheckExprs(path, node);
        var children = node.Children;
        var childIsPrototype = node.IsCollection || IsSwitch(node);
        for (var index = 0; index < children.Count; index++)
        {
            var child = children[index];
            var childPath = $"{path}.children[{index}]";
            if (string.IsNullOrWhiteSpace(child.Name))
            {
                throw new FormatException($"{childPath}: {Named}");
            }

            Walk(childPath, child, childIsPrototype, types);
        }

        CheckProperties(path, node, types);
    }

    private static void CheckProperties(string path, ComponentNode node, IReadOnlyDictionary<string, string>? types)
    {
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

            Walk(propertyPath, nested, prototype: false, types);
        }
    }

    private static void CheckExprs(string path, ComponentNode node)
    {
        CheckExpr(path, "value", node.Value);
        CheckExpr(path, "items", node.Items);
        CheckExpr(path, "key", node.Key);
        CheckExpr(path, "when", node.When);
    }

    private static void CheckExpr(string path, string field, Expr? expression)
    {
        if (expression is { } value)
        {
            _ = LowerCase($"{path}.{field}", value);
        }
    }

    private static void CheckState(string path, ComponentNode node)
    {
        if (node.State is not { } state)
        {
            return;
        }

        var size = 0;
        foreach (var entry in state)
        {
            if (!LocalLiterals.IsIdentifier(entry.Key))
            {
                throw new FormatException($"{path}.state: '{entry.Key}' is not an identifier.");
            }

            size += LocalLiterals.Size(entry.Key, entry.Value);
            if (size > LocalLiterals.Budget)
            {
                throw new FormatException($"{path}.state: {LocalLiterals.OverBudget}");
            }
        }

        if (node.StateTypes is not { } types)
        {
            return;
        }

        foreach (var tag in types)
        {
            var keyPath = $"{path}.state.{tag.Key}";
            if (!LocalLiterals.IsType(tag.Value))
            {
                throw new FormatException($"{keyPath}: '{tag.Value}' is not a local literal type.");
            }

            if (!state.TryGetValue(tag.Key, out var literal))
            {
                throw new FormatException($"{keyPath}: '{tag.Key}' has a type and no value.");
            }

            if (!LocalLiterals.Matches(tag.Value, literal))
            {
                throw new FormatException($"{keyPath}: '{tag.Key}' is a {tag.Value}.");
            }
        }
    }

    private static void CheckTriggers(string path, ComponentNode node, IReadOnlyDictionary<string, string>? types)
    {
        if (node.Triggers is not { } triggers)
        {
            return;
        }

        foreach (var entry in triggers)
        {
            var triggerPath = $"{path}.triggers.{entry.Key}";
            if (!LocalLiterals.IsIdentifier(entry.Key))
            {
                throw new FormatException($"{triggerPath}: '{entry.Key}' is not an identifier.");
            }

            if (entry.Value is not (Store or Toggle or Increment))
            {
                throw new FormatException($"{triggerPath}: A trigger stays in the document.");
            }

            CheckOwned(triggerPath, entry.Value, types);
        }
    }

    private static void CheckActions(string path, ComponentNode node, IReadOnlyDictionary<string, string>? types)
    {
        var actions = node.Actions;
        for (var index = 0; index < actions.Count; index++)
        {
            CheckOwned($"{path}.actions[{index.ToString(System.Globalization.CultureInfo.InvariantCulture)}]", actions[index].Command, types);
        }
    }

    private static void CheckOwned(string path, Command command, IReadOnlyDictionary<string, string>? types)
    {
        switch (command)
        {
            case Store store:
                CheckStore(path, store, types);
                break;
            case Toggle toggle:
                CheckKind(path, toggle.StateKey, "bool", types);
                break;
            case Increment increment:
                if (!double.IsFinite(increment.Step))
                {
                    throw new FormatException($"{path}: increment by is a number.");
                }

                CheckKind(path, increment.StateKey, "number", types);
                break;
            default:
                break;
        }
    }

    private static void CheckStore(string path, Store store, IReadOnlyDictionary<string, string>? types)
    {
        if (types is null)
        {
            return;
        }

        for (var index = 0; index < store.Assignments.Count; index++)
        {
            var assignment = store.Assignments[index];
            if (assignment.Value is Literal literal
                && types.TryGetValue(assignment.StateKey, out var kind)
                && !LocalLiterals.Matches(kind, literal))
            {
                throw new FormatException($"{path}: '{assignment.StateKey}' is a {kind}.");
            }
        }
    }

    private static void CheckKind(string path, string key, string expected, IReadOnlyDictionary<string, string>? types)
    {
        if (types is not null && types.TryGetValue(key, out var kind) && !string.Equals(kind, expected, StringComparison.Ordinal))
        {
            throw new FormatException($"{path}: '{key}' is a {kind}.");
        }
    }

    private static void CheckCustom(string path, ComponentNode node, IReadOnlyDictionary<string, string>? types)
    {
        if (node.Custom is not { } custom)
        {
            return;
        }

        var catalog = PropertyCatalog.IsPrimitive(node.Name);
        foreach (var property in custom)
        {
            var key = property.Key;
            var propertyPath = key.Length == 0 ? $"{path}.custom" : $"{path}.custom.{key}";
            if (!IsCamelCase(key))
            {
                throw new FormatException($"{propertyPath}: '{key}' is not camelCase.");
            }

            if (catalog && (PropertyCatalog.TryGet(node.Name, key, out _) || key is "semanticDescription" or "headingLevel"))
            {
                throw new FormatException($"{propertyPath}: '{key}' is a generated property on '{node.Name}'.");
            }

            if (node.Properties is { } properties && properties.ContainsKey(key))
            {
                throw new FormatException($"{propertyPath}: '{key}' is already a property.");
            }

            if (property.Value is not ComponentNode nested)
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(nested.Name))
            {
                throw new FormatException($"{propertyPath}: {Named}");
            }

            Walk(propertyPath, nested, prototype: false, types);
        }
    }

    private static bool IsCamelCase(string name)
    {
        if (name.Length == 0 || !char.IsLetter(name[0]) || !char.IsLower(name[0]))
        {
            return false;
        }

        for (var index = 1; index < name.Length; index++)
        {
            var character = name[index];
            if (!char.IsLetter(character) && !char.IsDigit(character))
            {
                return false;
            }
        }

        return true;
    }

    private static void CheckPrototypes(string path, ComponentNode node)
    {
        var items = ItemsName(node.Items);
        var children = node.Children;
        var cases = new List<Formula>();
        var defaults = 0;
        var lastDefault = -1;
        var plain = -1;
        for (var index = 0; index < children.Count; index++)
        {
            var role = Role(children[index], $"{path}.children[{index}]", items, cases);
            if (role == PrototypeRole.Default)
            {
                defaults++;
                lastDefault = index;
            }
            else if (role == PrototypeRole.Plain && plain < 0)
            {
                plain = index;
            }
        }

        RequireShape(path, items, children.Count, cases.Count, defaults, lastDefault, plain);
    }

    private static string ItemsName(Expr? items) => items is Path path ? path.Key : "items";

    private static PrototypeRole Role(ComponentNode child, string childPath, string items, List<Formula> cases)
    {
        if (child.When is not null)
        {
            throw new FormatException($"{childPath}: A prototype of '{items}' sets when.");
        }

        if (child.Case is not null && child.Default)
        {
            throw new FormatException($"{childPath}: A prototype of '{items}' sets case and default.");
        }

        if (child.Default)
        {
            return PrototypeRole.Default;
        }

        if (child.Case is { } expression)
        {
            Remember(childPath, "Collection", items, expression, cases);
            return PrototypeRole.Case;
        }

        return PrototypeRole.Plain;
    }

    private static void CheckSwitch(string path, ComponentNode node)
    {
        if (node.Items is not null || node.Key is not null)
        {
            throw new FormatException($"{path}: A state switch does not repeat.");
        }

        if (node.Value is not Path key)
        {
            throw new FormatException($"{path}: A state switch reads a path.");
        }

        if (node.Properties is { Count: > 0 } || node.Custom is { Count: > 0 })
        {
            throw new FormatException($"{path}: A state switch does not take properties.");
        }

        var name = key.Key;
        var children = node.Children;
        var cases = new List<Formula>();
        var defaults = 0;
        var lastDefault = -1;
        var plain = -1;
        for (var index = 0; index < children.Count; index++)
        {
            var role = Branch(children[index], $"{path}.children[{index}]", name, cases);
            if (role == PrototypeRole.Default)
            {
                defaults++;
                lastDefault = index;
            }
            else if (role == PrototypeRole.Plain && plain < 0)
            {
                plain = index;
            }
        }

        RequireSwitch(path, name, children.Count, cases.Count, defaults, lastDefault, plain);
    }

    private static PrototypeRole Branch(ComponentNode child, string childPath, string name, List<Formula> cases)
    {
        if (child.When is not null)
        {
            throw new FormatException($"{childPath}: A branch of '{name}' sets when.");
        }

        if (child.Case is not null && child.Default)
        {
            throw new FormatException($"{childPath}: A branch of '{name}' sets case and default.");
        }

        if (child.Default)
        {
            return PrototypeRole.Default;
        }

        if (child.Case is { } expression)
        {
            Remember(childPath, "State", name, expression, cases);
            return PrototypeRole.Case;
        }

        return PrototypeRole.Plain;
    }

    private static void RequireSwitch(
        string path,
        string name,
        int count,
        int cases,
        int defaults,
        int lastDefault,
        int plain)
    {
        if (count == 0)
        {
            throw new FormatException($"{path}: State '{name}' needs a case.");
        }

        if (plain >= 0)
        {
            throw new FormatException($"{path}.children[{plain}]: A branch of '{name}' needs a case or a default.");
        }

        if (defaults > 1)
        {
            throw new FormatException($"{path}: State '{name}' has more than one default.");
        }

        if (cases == 0)
        {
            throw new FormatException($"{path}: State '{name}' has a default and no case.");
        }

        if (defaults > 0 && lastDefault != count - 1)
        {
            throw new FormatException($"{path}: The default of '{name}' is not last.");
        }
    }

    internal static bool IsSwitch(ComponentNode node)
    {
        if (!string.Equals(node.Name, SwitchName, StringComparison.Ordinal))
        {
            return false;
        }

        if (node.Value is not null || node.Items is not null || node.Key is not null)
        {
            return true;
        }

        if (node.Properties is { Count: > 0 } || node.Custom is { Count: > 0 })
        {
            return true;
        }

        var children = node.Children;
        for (var index = 0; index < children.Count; index++)
        {
            if (children[index].Case is not null || children[index].Default)
            {
                return true;
            }
        }

        return false;
    }

    private static void Remember(string childPath, string owner, string name, Expr expression, List<Formula> cases)
    {
        var formula = LowerCase(childPath, expression);
        for (var seen = 0; seen < cases.Count; seen++)
        {
            if (Same(cases[seen], formula))
            {
                throw new FormatException($"{childPath}: {owner} '{name}' repeats a case.");
            }
        }

        cases.Add(formula);
    }

    private static void RequireShape(
        string path,
        string items,
        int count,
        int cases,
        int defaults,
        int lastDefault,
        int plain)
    {
        if (cases == 0 && defaults == 0)
        {
            if (count == 1)
            {
                return;
            }

            if (count == 0)
            {
                throw new FormatException($"{path}: Collection '{items}' needs a row.");
            }

            throw new FormatException($"{path}.children[{plain}]: A prototype of '{items}' needs a case or a default.");
        }

        if (plain >= 0)
        {
            throw new FormatException($"{path}.children[{plain}]: A prototype of '{items}' needs a case or a default.");
        }

        if (defaults > 1)
        {
            throw new FormatException($"{path}: Collection '{items}' has more than one default.");
        }

        if (cases == 0)
        {
            throw new FormatException($"{path}: Collection '{items}' has a default and no case.");
        }

        if (defaults == 0)
        {
            throw new FormatException($"{path}: Collection '{items}' needs a default.");
        }

        if (lastDefault != count - 1)
        {
            throw new FormatException($"{path}: The default of '{items}' is not last.");
        }
    }

    private enum PrototypeRole
    {
        Case,
        Default,
        Plain,
    }

    private static Formula LowerCase(string path, Expr expression)
    {
        try
        {
            return Formula.Lower(expression);
        }
        catch (FormatException error)
        {
            throw new FormatException($"{path}: {error.Message}", error);
        }
    }

    private static bool Same(Formula left, Formula right)
    {
        if (left.Steps.Length != right.Steps.Length
            || left.Literals.Length != right.Literals.Length
            || left.Paths.Length != right.Paths.Length
            || left.Bodies.Length != right.Bodies.Length)
        {
            return false;
        }

        for (var index = 0; index < left.Steps.Length; index++)
        {
            var one = left.Steps[index];
            var other = right.Steps[index];
            if (!string.Equals(one.Code.Name, other.Code.Name, StringComparison.Ordinal) || one.Arg != other.Arg)
            {
                return false;
            }
        }

        for (var index = 0; index < left.Literals.Length; index++)
        {
            if (!SameLiteral(left.Literals[index], right.Literals[index]))
            {
                return false;
            }
        }

        for (var index = 0; index < left.Paths.Length; index++)
        {
            var one = left.Paths[index];
            var other = right.Paths[index];
            if (one.Length != other.Length)
            {
                return false;
            }

            for (var segment = 0; segment < one.Length; segment++)
            {
                if (!string.Equals(one[segment], other[segment], StringComparison.Ordinal))
                {
                    return false;
                }
            }
        }

        for (var index = 0; index < left.Bodies.Length; index++)
        {
            if (!Same(left.Bodies[index], right.Bodies[index]))
            {
                return false;
            }
        }

        return true;
    }

    private static bool SameLiteral(Literal left, Literal right)
    {
        var same = false;
        switch (left)
        {
            case Text text when right is Text other:
                same = string.Equals(text.Value, other.Value, StringComparison.Ordinal);
                break;
            case Number number when right is Number other:
                same = number.Value.Equals(other.Value);
                break;
            case Flag flag when right is Flag other:
                same = flag.Value == other.Value;
                break;
        }

        return same;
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
