using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace expression_evaluator.Conversions
{
    public static class ConversionHelper
    {
        /*checks and returns the precendence of an operator*/
        public static int prec(char c) {
            if (c == '^') return 3;
            else if (c == '/' || c == '*') return 2;
            else if (c == '+' || c == '-')return 1;
            else return -1;
        }
        /*checks of the opertor is right assosiative*/
        public static bool isRightAssociative(char c) => c == '^';
        /*checks and returns if the char is an operator*/
        public static bool isOperator(char c) => (c == '+' || c == '-' || c == '*' || c == '/' || c == '^');

    }
}
