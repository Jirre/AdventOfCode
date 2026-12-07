namespace AdventOfCode.Y2026.Day07;

using System;
using System.Collections.Generic;
using Microsoft.Z3;

[ProblemName("Lava Flows")]
class Solution : AdventOfCode.Solver
{
    private readonly record struct V2(ArithExpr X, ArithExpr Y);
    
    public object PartOne(string input) => Solve(input, "SHOVEL");

    public object PartTwo(string input) => Solve(input, "X");

    private string Solve(string input, string target)
    {
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        // Context
        using Context context = new Context();
        Solver solver = context.MkSolver();
        
        ArithExpr ToReal(string s) => context.MkReal(long.Parse(s).ToString());
        
        // Equations
        Dictionary<string, V2> equations = new ();
        V2 GetVector(string name)
        {
            if (!equations.TryGetValue(name, out V2 v))
                equations[name] = v = new V2(context.MkRealConst(name + "_x"), context.MkRealConst(name + "_y"));
            return v;
        }

        foreach (string line in lines)
        {
            string[] parts = line.Split(' ');
            V2 a = GetVector(parts[0]);

            switch (parts[2])
            {
                case "at":
                {
                    // "A is at 123,456"
                    string[] coords = parts[3].Split(',');
                    solver.Add(context.MkEq(a.X, ToReal(coords[0])), context.MkEq(a.Y, ToReal(coords[1])));
                    break;
                }
                case "between":
                {
                    // "A is between B and C"  =>  2A = B + C
                    V2 b = GetVector(parts[3]);
                    V2 c = GetVector(parts[5]);
                    RatNum two = context.MkReal("2");
                    solver.Add(context.MkEq(context.MkMul(two, a.X), context.MkAdd(b.X, c.X)),
                        context.MkEq(context.MkMul(two, a.Y), context.MkAdd(b.Y, c.Y)));
                    break;
                }
                default:
                {
                    // "A is -2,+8 from B"  =>  A = B + d
                    string[] d = parts[2].Split(',');
                    V2 b = GetVector(parts[4]);
                    solver.Add(context.MkEq(a.X, context.MkAdd(b.X, ToReal(d[0]))),
                        context.MkEq(a.Y, context.MkAdd(b.Y, ToReal(d[1]))));
                    break;
                }
            }
        }

        if (solver.Check() != Status.SATISFIABLE)
            throw new InvalidOperationException("The instructions are contradictory.");

        Model model = solver.Model;
        V2 result = GetVector(target);

        return $"{AsString(model.Evaluate(result.X, true))},{AsString(model.Evaluate(result.Y, true))}";
    }

    private static string AsString(Expr e)
    {
        return e switch
        {
            RatNum r => r.Denominator.BigInteger.IsOne
                ? r.Numerator.BigInteger.ToString()
                : $"{r.Numerator.BigInteger}/{r.Denominator.BigInteger}",
            IntNum i => i.BigInteger.ToString(),
            _ => e.ToString()
        };
    }
}
