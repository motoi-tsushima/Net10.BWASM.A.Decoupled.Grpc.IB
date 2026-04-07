namespace Net10.BWASM.A.Decoupled.Grpc.IB.Client.Helpers;

public static class IssueHelpers
{
    public static string GetStatusName(int status) => status switch
    {
        0 => "未着手",
        1 => "着手中",
        2 => "解決失敗",
        3 => "課題確認不能",
        4 => "解決済み",
        _ => "不明"
    };

    public static string FormatDateTime(string? dateTimeStr, string format = "yyyy/MM/dd HH:mm")
    {
        if (string.IsNullOrEmpty(dateTimeStr)) return string.Empty;
        return DateTime.TryParse(dateTimeStr, out var dt) ? dt.ToString(format) : string.Empty;
    }

    public static readonly (int Value, string Name)[] StatusOptions =
    [
        (0, "未着手"),
        (1, "着手中"),
        (2, "解決失敗"),
        (3, "課題確認不能"),
        (4, "解決済み"),
    ];
}
