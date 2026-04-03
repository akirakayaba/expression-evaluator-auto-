using expression_evaluator.Data;
using System.Xml.Linq;
namespace expression_evaluator.DataManipulators
{
    public static class XmlFile
    {
        public static void ParseXml(out List<Expressions> expressions, string _path) {
            expressions = new List<Expressions>();
            try
            {
                string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
                projectDirectory += "\\Data\\" + _path;
                /*reads and dumps the values from the XML file to the generic list*/
                XDocument doc= XDocument.Load(projectDirectory);
                var operation = doc.Descendants("Expression");

                foreach (var o in operation) {
                    /*this is an Infix epression*/
                    Expressions ex = new Expressions();
                    ex.Sno = int.Parse(o.Element("Sno").Value);
                    ex.Expression = o.Element("Expr").Value;
                    expressions.Add(ex);
                }
                
            }
            catch (Exception ex) { 
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.InnerException?.Message);
            }
        }
    }
}
