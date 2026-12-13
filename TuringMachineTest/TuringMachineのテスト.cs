using AwesomeAssertions;
using Marimo.TuringMachineViewer.TuringMachine;
using Xunit;

namespace Marimo.TuringMachineViewer.Test.TuringMachine
{

    public class TuringMachineのテスト
    {
        [Fact]
        public void 足し算ができます()
        {
            var machine =
                new Machine('_',
                    "1",
                    "***_**",
                    ("1", '*', '*', Direction.Right, "1"),
                    ("1", '_', '*', Direction.Right, "2"),
                    ("2", '*', '*', Direction.Right, "2"),
                    ("2", '_', '_', Direction.Left, "3"),
                    ("3", '*', '_', Direction.NotMove, "4"));

            while (machine.MoveNext()) ;

            machine.Tape.ToString().Should().Be("*****_");
        }

        /// <summary>
        /// 3 と 2 の積を表す星印 6 個と、その後ろの半角空白 6 個を停止時に確認する。
        /// </summary>
        [Fact]
        public void 掛け算ができます()
        {
            var tested = Multiplication.Create("***X**");

            while (tested.MoveNext()) ;

            tested.Tape.ToString().Should().Be("******" + new string(' ', 6));
        }
    }
}
