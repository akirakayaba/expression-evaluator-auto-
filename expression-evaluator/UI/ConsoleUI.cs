using System;
using System.Collections.Generic;
using System.Linq;
using expression_evaluator.Compare;
using expression_evaluator.Data;

namespace expression_evaluator.UI
{
    public class ConsoleUI
    {
        // ── Column definitions ──────────────────────────────────────────────────────
        private const int ColSno = 4;
        private const int ColInfix = 22;
        private const int ColPrefix = 20;
        private const int ColPostfix = 22;
        private const int ColPreRes = 12;
        private const int ColPostRes = 13;
        private const int ColMatch = 7;

        // Total inner width (content + separators)
        private static readonly int TotalWidth =
            ColSno + ColInfix + ColPrefix + ColPostfix +
            ColPreRes + ColPostRes + ColMatch + 8; // 8 × '|' between cols

        // ── Colours ─────────────────────────────────────────────────────────────────
        private static readonly ConsoleColor HeaderBg = ConsoleColor.DarkCyan;
        private static readonly ConsoleColor HeaderFg = ConsoleColor.White;
        private static readonly ConsoleColor BorderCol = ConsoleColor.DarkGray;
        private static readonly ConsoleColor TrueCol = ConsoleColor.Green;
        private static readonly ConsoleColor FalseCol = ConsoleColor.Red;
        private static readonly ConsoleColor EvenRow = ConsoleColor.Black;
        private static readonly ConsoleColor OddRow = ConsoleColor.DarkBlue;
        private static readonly ConsoleColor NumberCol = ConsoleColor.DarkYellow;
        private static readonly ConsoleColor ExprCol = ConsoleColor.Cyan;
        private static readonly ConsoleColor ResultCol = ConsoleColor.Yellow;

        // ── Public entry point ───────────────────────────────────────────────────────
        /// <summary>
        /// Renders the expression evaluation results as a styled table.
        /// </summary>
        public void Render(
            List<Expressions> infix,
            List<Expressions> postfix,
            List<Expressions> prefix)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Clear();

            PrintBanner();
            PrintSeparator('═', '╔', '╗');
            PrintHeader();
            PrintSeparator('═', '╠', '╣');

            var comparer = new CompareExpressions();

            for (int i = 0; i < infix.Count; i++)
            {
                bool isEven = i % 2 == 0;
                ConsoleColor rowBg = isEven ? EvenRow : OddRow;

                var inf = infix[i];
                var pre = prefix.Count > i ? prefix[i] : null;
                var post = postfix.Count > i ? postfix[i] : null;

                bool match = pre != null && post != null &&
                             comparer.Compare(pre, post) == 0;

                PrintRow(i + 1, inf, pre, post, match, rowBg);

                if (i < infix.Count - 1)
                    PrintThinSeparator();
            }

            PrintSeparator('═', '╚', '╝');
            PrintFooter(infix.Count);
        }

        // ── Banner ───────────────────────────────────────────────────────────────────
        private void PrintBanner()
        {
            string title = "    EXPRESSION EVALUATOR    ";
            string subtitle = " Infix  →  Prefix  /  Postfix  Converter & Evaluator ";

            int width = TotalWidth + 2; // +2 for the outer border chars

            WriteColored("╔" + new string('═', width) + "╗\n", BorderCol);
            WriteColored("║", BorderCol);
            WriteCentered(title, width, ConsoleColor.White, ConsoleColor.DarkMagenta);
            WriteColored("║\n", BorderCol);
            WriteColored("║", BorderCol);
            WriteCentered(subtitle, width, ConsoleColor.Gray, ConsoleColor.DarkGray);
            WriteColored("║\n", BorderCol);
            WriteColored("╠" + new string('═', width) + "╣\n", BorderCol);
        }

        // ── Header row ───────────────────────────────────────────────────────────────
        private void PrintHeader()
        {
            WriteColored("║", BorderCol);
            WriteCell(" Sno", ColSno, HeaderFg, HeaderBg, right: false);
            WriteColored("│", BorderCol);
            WriteCell(" InFix", ColInfix, HeaderFg, HeaderBg, right: false);
            WriteColored("│", BorderCol);
            WriteCell(" PreFix", ColPrefix, HeaderFg, HeaderBg, right: false);
            WriteColored("│", BorderCol);
            WriteCell(" PostFix", ColPostfix, HeaderFg, HeaderBg, right: false);
            WriteColored("│", BorderCol);
            WriteCell("PreFix Res", ColPreRes, HeaderFg, HeaderBg, right: true);
            WriteColored("│", BorderCol);
            WriteCell("PostFix Res", ColPostRes, HeaderFg, HeaderBg, right: true);
            WriteColored("│", BorderCol);
            WriteCell("Match", ColMatch, HeaderFg, HeaderBg, right: true);
            WriteColored("    ║\n", BorderCol);
        }

        // ── Data row ─────────────────────────────────────────────────────────────────
        private void PrintRow(
            int rowNum,
            Expressions inf,
            Expressions? pre,
            Expressions? post,
            bool match,
            ConsoleColor rowBg)
        {
            string preRes = pre != null ? FormatResult(pre.result) : "—";
            string postRes = post != null ? FormatResult(post.result) : "—";
            string preExpr = pre != null ? pre.Expression : "";
            string postExpr = post != null ? post.Expression : "";

            WriteColored("║", BorderCol);
            WriteCell($" {rowNum}", ColSno, NumberCol, rowBg, right: false);
            WriteColored("│", BorderCol);
            WriteCell($" {inf.Expression}", ColInfix, ExprCol, rowBg, right: false);
            WriteColored("│", BorderCol);
            WriteCell($" {preExpr}", ColPrefix, ExprCol, rowBg, right: false);
            WriteColored("│", BorderCol);
            WriteCell($" {postExpr}", ColPostfix, ExprCol, rowBg, right: false);
            WriteColored("│", BorderCol);
            WriteCell(preRes, ColPreRes, ResultCol, rowBg, right: true);
            WriteColored("│", BorderCol);
            WriteCell(postRes, ColPostRes, ResultCol, rowBg, right: true);
            WriteColored("│", BorderCol);

            // Match cell with colour
            string matchStr = match ? " True " : " False";
            Console.BackgroundColor = rowBg;
            Console.ForegroundColor = match ? TrueCol : FalseCol;
            Console.Write(matchStr.PadRight(ColMatch));
            Console.ResetColor();

            WriteColored("    ║\n", BorderCol);
        }

        // ── Separator lines ──────────────────────────────────────────────────────────
        private void PrintSeparator(char fill, char left, char right)
        {
            int w = TotalWidth + 2;
            WriteColored(left + new string(fill, w) + right + "\n", BorderCol);
        }

        private void PrintThinSeparator()
        {
            WriteColored("╟", BorderCol);

            int[] cols = { ColSno, ColInfix, ColPrefix, ColPostfix,
                           ColPreRes, ColPostRes, ColMatch };

            for (int c = 0; c < cols.Length; c++)
            {
                WriteColored(new string('─', cols[c]), BorderCol);
                if (c < cols.Length - 1)
                    WriteColored("┼", BorderCol);
            }

            WriteColored("    ╢\n", BorderCol);
        }

        // ── Footer ───────────────────────────────────────────────────────────────────
        private void PrintFooter(int count)
        {
            int w = TotalWidth + 2;
            WriteColored("║", BorderCol);

            string msg = $"  {count} expressions evaluated  ·  " +
                         $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  ";
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(msg.PadRight(w));
            Console.ResetColor();

            WriteColored("║\n", BorderCol);
            WriteColored("╚" + new string('═', w) + "╝\n", BorderCol);
        }

        // ── Helpers ──────────────────────────────────────────────────────────────────
        private static void WriteCell(
            string text,
            int width,
            ConsoleColor fg,
            ConsoleColor bg,
            bool right)
        {
            string padded = right
                ? text.PadLeft(width)
                : text.PadRight(width);

            // Truncate if overflowing
            if (padded.Length > width)
                padded = padded[..Math.Max(0, width - 1)] + "…";

            Console.BackgroundColor = bg;
            Console.ForegroundColor = fg;
            Console.Write(padded);
            Console.ResetColor();
        }

        private static void WriteCentered(
            string text,
            int width,
            ConsoleColor fg,
            ConsoleColor bg)
        {
            int pad = Math.Max(0, width - text.Length);
            int left = pad / 2;
            int right = pad - left;
            string s = new string(' ', left) + text + new string(' ', right);
            if (s.Length > width) s = s[..width];

            Console.BackgroundColor = bg;
            Console.ForegroundColor = fg;
            Console.Write(s);
            Console.ResetColor();
        }

        private static void WriteColored(string text, ConsoleColor fg)
        {
            Console.ForegroundColor = fg;
            Console.Write(text);
            Console.ResetColor();
        }

        private static string FormatResult(double v)
        {
            // If the value is a whole number, show without decimals
            return v == Math.Floor(v) && !double.IsInfinity(v)
                ? ((long)v).ToString()
                : v.ToString("G6");
        }
    }
}