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
            if (lhs is Lambda lambda) {
                var applied = Apply(lambda, app.Argument);
                return Evaluate(applied);
            }
            else return new Application(lhs, Evaluate(app.Argument));
        }

        public static Expression Step(Expression expr) {
            return expr switch {
                Variable v => v,
                Lambda l => l,
                Application a => StepApplication(a),
                _ => throw new NotImplementedException()
            };
        }

        static Expression StepApplication(Application app) {
            if (app.Function is Lambda lambda) {
                // Do one beta-reduction
                return Apply(lambda, app.Argument);
            }
            else if (app.Function is Application fa) {
                return new Application(Step(app.Function), app.Argument);
            }
            else {
                return new Application(app.Function, Step(app.Argument));
            }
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