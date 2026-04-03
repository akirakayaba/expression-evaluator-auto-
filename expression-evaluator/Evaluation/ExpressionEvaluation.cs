using expression_evaluator.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace expression_evaluator.Evaluation
{
    public enum NotationType
    {
        Prefix,
        Postfix
    }

    public class ExpressionEvaluation
    {
        // --- POSTFIX: left-to-right, push operands, pop on operator ---
        private Expression BuildPostfixExpression(string postfix)
        {
            var stack = new Stack<Expression>();

            foreach (char ch in postfix)
            {
                if (char.IsDigit(ch))
                {
                    stack.Push(Expression.Constant(double.Parse(ch.ToString())));
                }
                else
                {
                    if (stack.Count < 2)
                        throw new InvalidOperationException(
                            $"Malformed postfix expression near '{ch}'.");

                    var right = stack.Pop();
                    var left = stack.Pop();

                    stack.Push(ApplyOperator(ch, left, right));
                }
            }

            if (stack.Count != 1)
                throw new InvalidOperationException(
                    $"Malformed postfix expression. {stack.Count} value(s) left on stack.");

            return stack.Pop();
        }

        // --- PREFIX: right-to-left, push operands, pop on operator ---
        private Expression BuildPrefixExpression(string prefix)
        {
            var stack = new Stack<Expression>();

            // Traverse right to left
            for (int i = prefix.Length - 1; i >= 0; i--)
            {
                char ch = prefix[i];

                if (char.IsDigit(ch))
                {
                    stack.Push(Expression.Constant(double.Parse(ch.ToString())));
                }
                else
                {
                    if (stack.Count < 2)
                        throw new InvalidOperationException(
                            $"Malformed prefix expression near '{ch}'.");

                    var left = stack.Pop();  // first pop is left in prefix
                    var right = stack.Pop(); // second pop is right in prefix

                    stack.Push(ApplyOperator(ch, left, right));
                }
            }

            if (stack.Count != 1)
                throw new InvalidOperationException(
                    $"Malformed prefix expression. {stack.Count} value(s) left on stack.");

            return stack.Pop();
        }

        // --- Shared operator logic ---
        private Expression ApplyOperator(char op, Expression left, Expression right)
        {
            return op switch
            {
                '+' => Expression.Add(left, right),
                '-' => Expression.Subtract(left, right),
                '*' => Expression.Multiply(left, right),
                '/' => Expression.Divide(left, right),
                _ => throw new Exception($"Invalid operator: '{op}'")
            };
        }

        // --- Evaluate handles both Prefix and Postfix ---
        public void Evaluate(ref List<Expressions> fix, NotationType notation)
        {
            foreach (Expressions ex in fix)
            {
                try
                {
                    var expr = notation == NotationType.Prefix
                        ? BuildPrefixExpression(ex.Expression)
                        : BuildPostfixExpression(ex.Expression);

                    var lambda = Expression.Lambda<Func<double>>(expr);
                    ex.result = lambda.Compile()();
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error evaluating '{ex.Expression}': {e.Message}");
                    ex.result= (double.MinValue); // sentinel value for failed evaluation
                }
            }
        }
    }
}