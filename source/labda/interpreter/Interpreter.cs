namespace Labda.Interpreter {
    public static class Evaluator {

        public static Expression Evaluate(Expression expr) {
            return expr switch {
                Variable variable => variable,
                Lambda lambda => lambda,
                Application application => EvaluateApplication(application),
                _ => throw new NotImplementedException()
            };
        }

        static Expression EvaluateApplication(Application app) {
            var lhs = Evaluate(app.Function);
            if (lhs is Lambda lambda) return Apply(lambda, app.Argument);
            else return new Application(lhs, Evaluate(app.Argument));
        }

        static Expression Apply(Lambda lambda, Expression value) {
            return Replace(lambda.Parameter, lambda.Body, value);
            
            static Expression Replace(string arg, Expression body, Expression value) {
                return body switch {
                    Variable variable => arg == variable.Name ? value : body,
                    Lambda lambda => new Lambda(lambda.Parameter, Replace(arg, lambda.Body, value)),
                    Application application => new Application(
                        Replace(arg, application.Function, value), // lhs
                        Replace(arg, application.Argument, value)  // rhs
                    ),
                    _ => throw new NotImplementedException(),
                };
            }
        }

    }
}