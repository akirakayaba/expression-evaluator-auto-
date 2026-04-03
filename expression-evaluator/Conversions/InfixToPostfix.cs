using expression_evaluator.Data;
using static expression_evaluator.Conversions.ConversionHelper;

namespace expression_evaluator.Conversions
{
    public class InfixToPostfix
    {
        public void Convert(ref List<Expressions> infix, out List<Expressions> postfix) {
            postfix = new List<Expressions>();
            for (int inf = 0; inf < infix.Count; inf++) { 
                
                string s = infix[inf].Expression;
                Stack<char> st = new Stack<char>();
                string res = "";

                for (int i = 0; i < s.Length; i++)
                {
                    char c = s[i];
                    // If operand, add to result
                    if ((c >= 'a' && c <= 'z') ||(c >= 'A' && c <= 'Z') ||(c >= '0' && c <= '9')) res += c;
                    // If '(', push to stack
                    else if (c == '(') st.Push('(');
                    // If ')', pop until '('
                    else if (c == ')'){
                        while (st.Count > 0 && st.Peek() != '(') res += st.Pop();
                        st.Pop();
                    }
                    // If operator
                    else{
                        while (st.Count > 0 && st.Peek() != '(' &&(prec(st.Peek()) > prec(c) ||(prec(st.Peek()) == prec(c) && !isRightAssociative(c))))
                        res += st.Pop();
                        st.Push(c);
                    }
                }
                // Pop remaining operators
                while (st.Count > 0)res += st.Pop();

                /*a new exp for post*/
                Expressions ex = new();
                ex.Sno = infix[inf].Sno;
                ex.Expression = res;
                /*after creating a new expression from inifix add the new exp to postfix*/
                postfix.Add(ex);
            }

        }
    }
    
}
