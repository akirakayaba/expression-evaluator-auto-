using expression_evaluator.Compare;
using expression_evaluator.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace expression_evaluator.DataManipulators
{
    public static class StreamWriterExtension
    {
        /*this method writes any pre elimanry markup requierd in an html File*/ 
        public static void WriteHtmlStart(this StreamWriter writer) {
            writer.WriteLine("<!DOCTYPE html>");
            writer.WriteLine("<html>");
            writer.WriteLine("<head>");
            writer.WriteLine("<title>Expression Evaluater</title>");
            writer.WriteLine("</head>");
            writer.WriteLine("<body>");
        }
        public static void WriteTableStart(this StreamWriter writer) {
            writer.WriteLine("<table border=1>");
            writer.WriteLine("<tr>");
            writer.WriteLine(" <th>Sno</th>");
            writer.WriteLine(" <th>Infix</th>");
            writer.WriteLine(" <th>Prefix</th>");
            writer.WriteLine(" <th>Postfix</th>");
            writer.WriteLine(" <th>Prefix Res</th>");
            writer.WriteLine(" <th>Postfix Res</th>");
            writer.WriteLine(" <th>Match</th>");
            writer.WriteLine("</tr>");
        }
        public static void WriteTableRow(this StreamWriter writer, 
            List<Expressions> infix, List<Expressions> postfix, List<Expressions>prefix) 
        {
            CompareExpressions c = new();
            for (int i = 0; i < infix.Count; i++)
            {
                writer.WriteLine("<tr>");
                writer.WriteLine($"<td>{infix[i].Sno}</td>");
                writer.WriteLine($"<td>{infix[i].Expression}</td>");
                writer.WriteLine($"<td>{prefix[i].Expression}</td>");
                writer.WriteLine($"<td>{postfix[i].Expression}</td>");
                writer.WriteLine($"<td>{prefix[i].result}</td>");
                writer.WriteLine($"<td>{postfix[i].result}</td>");
                writer.WriteLine($"<td>{c.Compare(prefix[i], postfix[i]) == 0}</td>");
                writer.WriteLine("</tr>");
            }   
        }
        public static void WritetableEnd(this StreamWriter writer) => writer.WriteLine("</table>");
        public static void WriteHtmlEnd(this StreamWriter writer) {
            writer.WriteLine("</body>");
            writer.WriteLine("</html>");
        }
    }
}
