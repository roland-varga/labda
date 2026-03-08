using Labda.Interpreter;

namespace Labda {
    /// <summary>
    /// Program Entry Point
    /// </summary>
    public static class Labda {
        public static void Main(string[] args) {

            Expression expr =
                new Application(
                    new Lambda("x", new Variable("x")),
                    new Variable("y")
                );
            
            Expression evaled = Evaluator.Evaluate(expr);
            string exprstring = ExpressionPrinter.Print(evaled);
            System.Console.WriteLine(exprstring);

            
        }
    }  
}