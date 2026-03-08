using Labda.Interpreter;

namespace Labda {
    /// <summary>
    /// Program Entry Point
    /// </summary>
    public static class Labda {
        public static void Main(string[] args) {
            
            // basic testcase
            // Expression expr =
            //     new Application(
            //         new Lambda("x", new Application(
            //             new Variable("x"),
            //             new Variable("x")
            //         )),
            //         new Variable("y")
            //     );

            // Omega Combinator
            // Ω = (λx. x x) (λx. x x)
            Expression expr =
                new Application(
                    new Lambda("x", new Application( new Variable("x"), new Variable("x"))),
                    new Lambda("x", new Application( new Variable("x"), new Variable("x")))
                );
            
            for (int i = 0; i < 10; i++) {
                expr = Evaluator.Step(expr);
                Console.WriteLine(ExpressionPrinter.Print(expr));
            }
            
        }
    }  
}