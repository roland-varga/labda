namespace Labda.Interpreter {

    public abstract record Expression;

    public record Variable(string Name) : Expression;

    public record Lambda(string Parameter, Expression Body) : Expression;

    /// <summary>
    /// Represents a function application expression.
    /// </summary>
    /// <param name="Function">
    /// The expression on the left-hand side of the application.
    /// This is the function being applied.
    /// </param>
    /// <param name="Argument">
    /// The expression on the right-hand side of the application.
    /// This is the value passed to the function.
    /// </param>
    public record Application(Expression Function, Expression Argument) : Expression;
    
    public static class ExpressionPrinter {
        public static string Print(Expression expr) {
            return expr switch {
                Variable v => v.Name,
                Lambda l => $"(λ{l.Parameter}. {Print(l.Body)})",
                Application a => $"({Print(a.Function)} {Print(a.Argument)})",
                _ => throw new Exception("Unknown expression")
            };
        }
    }

}