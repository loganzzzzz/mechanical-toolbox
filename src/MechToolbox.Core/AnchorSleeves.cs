namespace MechToolbox.Core;

public sealed record AnchorSleeve(string Type, decimal NominalDiameter)
{
    public string DiameterText => Format.Diameter(NominalDiameter);
}

public static class AnchorSleeves
{
    public const string Standard = "GB/T 22795-2008";
    public static StandardSource Source { get; } = new("gb22795", Standard + " · 混凝土用膨胀型锚栓 型式与尺寸",
        "https://openstd.samr.gov.cn/bzgk/std/newGbInfo?hcno=A39BB25D91E0B5F0B9DB7D7B82646107",
        "2026-12-22 核对官方原文图 4～7、表 4～7。按螺纹规格查套管处公称直径 d，双套管型取图 7 抗剪套管处。表值为推荐基本尺寸，实际外径和安装钻孔按产品资料确认。");

    // Key = thread diameter, value = nominal diameter d at the sleeve, in mm.
    private static readonly (string Type, Dictionary<decimal, decimal> Diameters)[] Tables =
    [
        ("套管型 TG", new() { [5]=6.5m, [6]=8, [8]=10, [10]=12, [12]=16, [16]=20 }), // 表 6
        ("套管加强型 TGQ", new() { [6]=10, [8]=12, [10]=14, [12]=16, [14]=18, [16]=22, [18]=25, [20]=25 }), // 表 5
        ("锥帽型 ZM", new() { [6]=8, [8]=10, [10]=12, [12]=16, [16]=20 }), // 表 4
        ("双套管型 STG", new() { [6]=10, [8]=12, [10]=15, [12]=18, [16]=24, [20]=28, [24]=32 }) // 表 7
    ];

    public static IReadOnlyList<AnchorSleeve> For(BoltSize size)
    {
        var rows = new List<AnchorSleeve>();
        foreach (var (type, diameters) in Tables)
            if (diameters.TryGetValue(size.Diameter, out var d))
                rows.Add(new(type, d));
        return rows;
    }

    public static string Summary(BoltSize size)
    {
        var rows = For(size);
        var values = rows.Count == 0 ? $"未列 {size.Spec}" :
            string.Join("，", rows.Select(row => $"{row.Type} {row.DiameterText}"));
        return $"膨胀螺栓套管公称外径 d（{Standard} 表 4～7）：{values}。钻孔按产品说明确认。";
    }

    internal static IEnumerable<string> CsvHeaders =>
        Tables.Select(t => $"{t.Type}套管公称外径d_mm").Append("膨胀锚栓标准");

    internal static IEnumerable<string> CsvValues(BoltSize size) =>
        Tables.Select(t => t.Diameters.TryGetValue(size.Diameter, out var d) ? Format.Number(d) : "").Append(Standard);
}
