using Marimo.TuringMachineViewer.TuringMachine;

/// <summary>
/// 星印の個数で表した二数を乗算する遷移表を定義する。
/// </summary>
internal static class Multiplication
{
    /// <summary>
    /// X で区切った二数をテープに置き、先頭から乗算を開始できる状態にする。
    /// </summary>
    internal static Machine Create(string input) =>
        new(
            ' ',
            "1",
            input,
            ("1", '*', '*', Direction.Left, "2"),
            ("2", ' ', '-', Direction.Right, "3"),
            ("3", ' ', ' ', Direction.Left, "4"),
            ("3", '-', '-', Direction.Right, "3"),
            ("3", '*', '*', Direction.Right, "3"),
            ("3", 'X', 'X', Direction.Right, "3"),
            ("3", 'A', 'A', Direction.Right, "3"),
            ("4", '*', ' ', Direction.Left, "5"),
            ("4", 'X', 'X', Direction.Left, "10"),
            ("5", '*', '*', Direction.Left, "5"),
            ("5", 'X', 'X', Direction.Left, "6"),
            ("6", '-', '-', Direction.Right, "9"),
            ("6", '*', 'A', Direction.Left, "7"),
            ("6", 'A', 'A', Direction.Left, "6"),
            ("7", ' ', '*', Direction.Right, "8"),
            ("7", '-', '-', Direction.Left, "7"),
            ("7", '*', '*', Direction.Left, "7"),
            ("8", '-', '-', Direction.Right, "8"),
            ("8", '*', '*', Direction.Right, "8"),
            ("8", 'X', 'X', Direction.Left, "6"),
            ("8", 'A', 'A', Direction.Right, "8"),
            ("9", ' ', ' ', Direction.Left, "4"),
            ("9", '*', '*', Direction.Right, "9"),
            ("9", 'X', 'X', Direction.Right, "9"),
            ("9", 'A', '*', Direction.Right, "9"),
            ("10", '-', ' ', Direction.Right, "11"),
            ("10", '*', '*', Direction.Left, "10"),
            ("11", ' ', ' ', Direction.NotMove, "12"),
            ("11", '*', ' ', Direction.Right, "11"),
            ("11", 'X', ' ', Direction.Right, "11"),
            ("11", 'A', ' ', Direction.Right, "11"));
}
