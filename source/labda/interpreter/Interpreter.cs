namespace Labda.Interpreter {
    public static class Evaluator {

        public static Expression Evaluate(Expression expr, Environment env) {
            return expr switch {
                Variable variable => env.Lookup(variable.Name) ?? variable,
                Lambda lambda => lambda,
                Application application => EvaluateApplication(application, env),
                _ => throw new NotImplementedException()
            };
        }

        static Expression EvaluateApplication(Application app, Environment env) {
            var lhs = Evaluate(app.Function, env);

            if (lhs is Lambda lambda) {
            
                var applied = Apply(lambda, app.Argument);
                return Evaluate(applied, env);
            
            }
            
            else return new Application(lhs, app.Argument);
        }

        public static Expression Step(Expression expr, Environment env) {
            return expr switch {
                Variable v => env.Lookup(v.Name) ?? v,
                Lambda l => l,
                Application a => StepApplication(a, env),
                _ => throw new NotImplementedException()
            };
        }

        static Expression StepApplication(Application app, Environment env) {
        
            if (app.Function is Lambda lambda)
                return Apply(lambda, app.Argument);

            var newFunc = Step(app.Function, env);
            if (!newFunc.Equals(app.Function))
                return new Application(newFunc, app.Argument);

            var newArg = Step(app.Argument, env);
            return new Application(app.Function, newArg);
        }

        static int freshId = 0;

        static string Fresh(string baseName) {
            freshId++;
            return $"{baseName}_{freshId}";
        }

        static Expression Rename(string oldName, string newName, Expression expr) {
            return expr switch {
                Variable v =>
                    v.Name == oldName ? new Variable(newName) : v,

                Lambda l =>
                    l.Parameter == oldName
                        ? new Lambda(newName, Rename(oldName, newName, l.Body))
                        : new Lambda(l.Parameter, Rename(oldName, newName, l.Body)),

                Application a =>
                    new Application(
                        Rename(oldName, newName, a.Function),
                        Rename(oldName, newName, a.Argument)
                    ),

                _ => throw new NotImplementedException()
            };
        }

        static bool Contains(string name, Expression expr) {
            return expr switch {
                Variable v => v.Name == name,

                Lambda l =>
                    l.Parameter != name && Contains(name, l.Body),

                Application a =>
                    Contains(name, a.Function) || Contains(name, a.Argument),

                _ => false
            };
        }

        static Expression ReplaceLambda(string arg, Lambda lambda, Expression value) {
            if (lambda.Parameter == arg)
                return lambda;

            if (Contains(lambda.Parameter, value)) {
                var fresh = Fresh(lambda.Parameter);
                var renamedBody = Rename(lambda.Parameter, fresh, lambda.Body);
                return new Lambda(fresh, Replace(arg, renamedBody, value));
            }

            return new Lambda(lambda.Parameter, Replace(arg, lambda.Body, value));
        }

        static Expression Apply(Lambda lambda, Expression value) {
            return Replace(lambda.Parameter, lambda.Body, value);
        }

        static Expression Replace(string arg, Expression body, Expression value) {
                return body switch {
                    Variable variable => arg == variable.Name ? value : body,
                    Lambda lambda => ReplaceLambda(arg, lambda, value),
                    Application application => new Application(
                        Replace(arg, application.Function, value), // lhs
                        Replace(arg, application.Argument, value)  // rhs
                    ),
                    _ => throw new NotImplementedException(),
                };
            }

    }
}