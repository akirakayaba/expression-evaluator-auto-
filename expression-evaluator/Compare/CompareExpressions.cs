using expression_evaluator.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace expression_evaluator.Compare
{
    public class CompareExpressions : IComparer<Expressions>
    {
        public int Compare(Expressions a, Expressions b) => a.result.CompareTo(b.result);
    }
}
