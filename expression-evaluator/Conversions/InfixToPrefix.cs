using expression_evaluator.Data;
using static expression_evaluator.Conversions.ConversionHelper;

namespace expression_evaluator.Conversions
{
    public class InfixToPrefix
    {
        public void Convert(ref List<Expressions> infix, out List<Expressions> prefix)
        {
            prefix = new List<Expressions>();
            for(int inf = 0; inf < infix.Count; inf++) {

                string s = infix[inf].Expression;
                Stack<char> st = new Stack<char>();
                string result = "";

                // scan from right to left
                for (int i = s.Length - 1; i >= 0; i--)
                {
                    char c = s[i];

                    if (Char.IsLetterOrDigit(c))result += c;
                    else if (c == ')')st.Push(c);
                    else if (c == '(') {
                        while (st.Count > 0 && st.Peek() != ')')result += st.Pop();
                        if (st.Count > 0) st.Pop();
                    }
                    else if (isOperator(c)){
                        while (st.Count > 0 && isOperator(st.Peek()) &&(prec(st.Peek()) > prec(c) || (prec(st.Peek()) == prec(c) && isRightAssociative(c))))
                            result += st.Pop();
                        st.Push(c);
                    }
                }

                // pop remaining operators
                while (st.Count > 0)result += st.Pop();

                // reverse at the end to get correct prefix
                char[] arr = result.ToCharArray();
                Array.Reverse(arr);
                string res = new string(arr);

                /*a new exp for post*/
                Expressions ex = new();
                ex.Sno = infix[inf].Sno;
                ex.Expression = res;
                /*after creating a new expression from inifix add the new exp to postfix*/
                prefix.Add(ex);
            }
        }
    }
}
