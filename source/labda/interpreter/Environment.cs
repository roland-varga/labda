namespace Labda.Interpreter {

    public class Environment {
        private readonly Dictionary<string, Expression> bindings = new();

        public void Define(string name, Expression expr) {
            bindings[name] = expr;
        }

        public Expression? Lookup(string name) {
            return bindings.TryGetValue(name, out var expr) ? expr : null;
        }
    }

}