namespace ClientApp.Components.Expressions;

/// <summary>
/// The opcodes. Each row opens that opcode.
/// </summary>
internal sealed class ExpressionsHome : Component
{
    public override VisualNode Render()
    {
        var ink = GroupList.Text();
        return GroupList.Page(
            "Expressions",
            GroupList.List(
                GroupList.Section("Compare"),
                GroupList.Row("Eq", () => PageNavigation.Push<EqExample>(), ink),
                GroupList.Row("Ne", () => PageNavigation.Push<NeExample>(), ink),
                GroupList.Row("Lt", () => PageNavigation.Push<LtExample>(), ink),
                GroupList.Row("Gt", () => PageNavigation.Push<GtExample>(), ink),
                GroupList.Section("Combine"),
                GroupList.Row("And", () => PageNavigation.Push<AndExample>(), ink),
                GroupList.Row("Or", () => PageNavigation.Push<OrExample>(), ink),
                GroupList.Row("Not", () => PageNavigation.Push<NotExample>(), ink),
                GroupList.Section("Number"),
                GroupList.Row("Add", () => PageNavigation.Push<AddExample>(), ink),
                GroupList.Row("Sub", () => PageNavigation.Push<SubExample>(), ink),
                GroupList.Row("Mul", () => PageNavigation.Push<MulExample>(), ink),
                GroupList.Row("Div", () => PageNavigation.Push<DivExample>(), ink),
                GroupList.Row("Bounds", () => PageNavigation.Push<BoundsExample>(), ink),
                GroupList.Section("Text"),
                GroupList.Row("Concat", () => PageNavigation.Push<ConcatExample>(), ink),
                GroupList.Row("Contains", () => PageNavigation.Push<ContainsExample>(), ink),
                GroupList.Row("Starts with", () => PageNavigation.Push<StartsWithExample>(), ink),
                GroupList.Row("Ends with", () => PageNavigation.Push<EndsWithExample>(), ink),
                GroupList.Row("Text", () => PageNavigation.Push<TextExample>(), ink),
                GroupList.Row("Match", () => PageNavigation.Push<MatchExample>(), ink),
                GroupList.Row("Search", () => PageNavigation.Push<SearchExample>(), ink),
                GroupList.Row("If", () => PageNavigation.Push<IfExample>(), ink),
                GroupList.Row("Coalesce", () => PageNavigation.Push<CoalesceExample>(), ink),
                GroupList.Section("Format"),
                GroupList.Row("Format", () => PageNavigation.Push<FormatExample>(), ink),
                GroupList.Section("Token"),
                GroupList.Row("Token", () => PageNavigation.Push<TokenExample>(), ink),
                GroupList.Section("Walk"),
                GroupList.Row("Filter", () => PageNavigation.Push<FilterExample>(), ink),
                GroupList.Row("Map", () => PageNavigation.Push<MapExample>(), ink),
                GroupList.Row("Count", () => PageNavigation.Push<CountExample>(), ink),
                GroupList.Row("Sum", () => PageNavigation.Push<SumExample>(), ink),
                GroupList.Row("Min", () => PageNavigation.Push<MinExample>(), ink),
                GroupList.Row("Max", () => PageNavigation.Push<MaxExample>(), ink),
                GroupList.Row("Slice", () => PageNavigation.Push<SliceExample>(), ink),
                GroupList.Row("Filter and", () => PageNavigation.Push<FilterAndExample>(), ink),
                GroupList.Row("Filter or", () => PageNavigation.Push<FilterOrExample>(), ink),
                GroupList.Row("Filter not", () => PageNavigation.Push<FilterNotExample>(), ink)));
    }
}
