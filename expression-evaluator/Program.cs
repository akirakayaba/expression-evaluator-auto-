
using expression_evaluator.Conversions;
using expression_evaluator.Data;
using expression_evaluator.DataManipulators;
using expression_evaluator.Evaluation;
using expression_evaluator.UI;
using System.Diagnostics;

namespace expression_evaluator {    
    internal class Programn {
        static void Main(string[] args) {
            List<Expressions> Infix, PostFix, PreFix;
            /*parseXml of static class XmlFile takes a ref of list and the file name*/
            /*after parsing the parsed values will be stored in the expressions list*/
            XmlFile.ParseXml(out Infix, "infix-expressions.xml");
            /*using the conversion class .Convert to convert the the infix notation*/
            /*to postfix and saving it in the 'PostFixExpressions' list*/
            InfixToPostfix ToPostfix = new InfixToPostfix();
            ToPostfix.Convert(ref Infix, out PostFix);
            /*using the conversion class InfixToPreFix to convert the infix notations*/
            /*to prefix and saving it in the 'PreFixEpressions' list*/
            InfixToPrefix ToPrefix = new InfixToPrefix();
            ToPrefix.Convert(ref Infix, out PreFix);
            /**/
            ExpressionEvaluation Evaluation = new();
            Evaluation.Evaluate(ref PreFix,NotationType.Prefix);
            Evaluation.Evaluate(ref PostFix,NotationType.Postfix);
            /*creates an html file*/
            string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
            projectDirectory += "//Data//" + "index.html";
            using (var writer = new StreamWriter(projectDirectory)) { 
                writer.WriteHtmlStart();
                writer.WriteTableStart();
                writer.WriteTableRow(Infix,PostFix,PreFix);
                writer.WriteHtmlEnd();
            }
            /*renders the UI from console UI defs*/
            var ui = new ConsoleUI();
            ui.Render(Infix, PostFix, PreFix);
            /*asks the user for an HMTL view*/
            Console.Write("Open HTML file? (y/n): ");
            string input = Console.ReadLine();
            /*if yes opens it in a browser(default)*/
            if (input.ToLower() == "y")
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = projectDirectory,
                    UseShellExecute = true
                });
            }
        }
    }
}
