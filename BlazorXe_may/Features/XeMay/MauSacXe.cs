namespace BlazorXe_Xemay.Features.XeMay;

public static class MauSacXe
{
    private static readonly string[] MauPhoBien = ["Đen", "Trắng", "Đỏ", "Xanh dương"];
    private static readonly IReadOnlyDictionary<string, string> MauTheoMaXe =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["HON-SH150"] = "Đen, Trắng, Đỏ",
            ["HON-SH-160"] = "Đen, Trắng, Đỏ",
            ["HON-VISION"] = "Trắng, Đen, Đỏ, Xanh dương",
            ["HON-VIS-110"] = "Trắng, Đen, Đỏ, Xanh dương",
            ["HON-AB160"] = "Đen, Đỏ, Xám",
            ["HON-VAR160"] = "Đen, Trắng, Đỏ, Xanh nhám",
            ["HON-LEAD125"] = "Trắng, Đen, Đỏ",
            ["HON-FUT125"] = "Đen, Đỏ, Xanh dương",
            ["HON-WAVE-110"] = "Đen, Đỏ, Xanh dương",
            ["HON-CUB125"] = "Xanh lá, Kem, Đỏ",
            ["HON-WINX"] = "Đen, Đỏ, Xanh dương",
            ["HON-WIN-150"] = "Đen, Đỏ, Xanh dương",
            ["HON-CBR150"] = "Đỏ, Đen, Trắng",
            ["HON-CBR650"] = "Đỏ, Đen, Xám",
            ["HON-CBR-650"] = "Đỏ, Đen, Xám",
            ["HON-CB-500"] = "Đen, Đỏ, Xám",
            ["HON-ADV-160"] = "Đen, Trắng, Đỏ",
            ["HON-REB-500"] = "Đen, Xám, Đỏ",
            ["YAM-EX155"] = "Xanh GP, Đen, Đỏ",
            ["YAM-EXC-155"] = "Xanh GP, Đen, Đỏ",
            ["YAM-GRAND"] = "Trắng, Xanh ngọc, Đỏ đô",
            ["YAM-JANUS"] = "Xanh Cyan, Đen, Trắng",
            ["YAM-NVX155"] = "Xanh dương, Đen, Xám",
            ["YAM-NVX-155"] = "Xanh dương, Đen, Xám",
            ["YAM-FREEGO"] = "Đen, Đỏ, Xanh dương",
            ["YAM-MT15"] = "Xanh dương, Đen, Xám",
            ["YAM-MT-03"] = "Đen, Xanh dương, Xám",
            ["YAM-R15V4"] = "Xanh GP, Đen, Đỏ",
            ["YAM-XSR-155"] = "Xanh lá, Bạc, Đen",
            ["SUZ-BURGMAN"] = "Trắng, Đen, Xám",
            ["SUZ-RAIDER"] = "Đỏ, Xanh dương, Đen",
            ["SUZ-RAI-150"] = "Đỏ, Xanh dương, Đen",
            ["SUZ-SATRIA"] = "Đỏ, Đen, Trắng",
            ["SUZ-GSX-150"] = "Xanh dương, Đen, Đỏ",
            ["KAW-NIN-400"] = "Xanh Kawasaki, Đen, Xám",
            ["KAW-Z-650"] = "Xanh Kawasaki, Đen, Xám",
            ["KAW-VER-650"] = "Xanh Kawasaki, Đen, Xám",
            ["KAW-VUL-650"] = "Đen, Xanh đậm, Xám",
            ["DUC-MON-937"] = "Đỏ Ducati, Đen, Trắng",
            ["DUC-PAN-V2"] = "Đỏ Ducati, Đen, Trắng",
            ["PIA-LIBERTY"] = "Trắng, Đen, Xanh dương",
            ["PIA-MEDLEY"] = "Trắng, Đen, Xám",
            ["VES-PRIM125"] = "Trắng, Đỏ, Xanh lá",
            ["VES-SPRINT150"] = "Trắng, Đỏ, Đen",
            ["VES-PRI-150"] = "Trắng, Đỏ, Xanh lá"
        };

    public static string? MauMacDinhTheoMaXe(string? maXe) =>
        !string.IsNullOrWhiteSpace(maXe) && MauTheoMaXe.TryGetValue(maXe.Trim(), out var colors)
            ? colors
            : null;

    public static IReadOnlyList<string> TachDanhSach(string? mauSac)
    {
        if (string.IsNullOrWhiteSpace(mauSac)) return MauPhoBien;

        var colors = mauSac.Split([',', ';', '|'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        return colors.Length > 0 ? colors : MauPhoBien;
    }
}
