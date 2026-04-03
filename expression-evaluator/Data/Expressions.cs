namespace expression_evaluator.Data
{
    /*the class is named expression so that it can be used
     for Infix , postfix and prefix at the same time*/
    public class Expressions
    {
        public int Sno { get; set; }
        public string Expression { get; set; } = "";
        public double result { get; set; }
    }
}
