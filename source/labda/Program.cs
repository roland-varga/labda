using Labda.Interpreter;

namespace Labda {
    /// <summary>
    /// Program Entry Point
    /// </summary>
    public static class Labda {
        public static void Main(string[] args) {
            
            var env = new Interpreter.Environment();

            env.Define("omega",
                new Application(
                    new Lambda("x", new Application(new Variable("x"), new Variable("x"))),
                    new Lambda("x", new Application(new Variable("x"), new Variable("x")))
                )
            );

            Expression expr = new Variable("omega");

            for (int i = 0; i < 10; i++)
            {
                expr = Evaluator.Step(expr, env);
                Console.WriteLine(ExpressionPrinter.Print(expr));
            }
            
        }
    }  
}