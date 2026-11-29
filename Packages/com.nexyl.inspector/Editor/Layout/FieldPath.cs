using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>
    /// Reads a nested serializable instance through a chain of instance fields ("stats" or "outer.inner"), compiled
    /// once into a delegate (no reflection per read, K-25). A null class in the middle gives null.
    /// </summary>
    internal static class FieldPath
    {
        private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        /// <summary>The field of <paramref name="type"/> or of a base type (not of Unity or system base types); null when absent.</summary>
        public static FieldInfo? Find(Type type, string name)
        {
            for (var t = type; t != null && !ReflectionLayoutReader.IsUnityOrSystemType(t); t = t.BaseType)
            {
                var field = t.GetField(name, Instance);
                if (field != null)
                {
                    return field;
                }
            }

            return null;
        }

        /// <summary>Compiles the reader; null when a segment is not an instance field.</summary>
        public static Func<object, object?>? Compile(Type root, IReadOnlyList<string> fields, out Type? valueType)
        {
            valueType = null;
            var target = Expression.Parameter(typeof(object), "target");
            var done = Expression.Label(typeof(object), "done");
            var variables = new List<ParameterExpression>();
            var body = new List<Expression>();
            Expression current = Expression.Convert(target, root);
            var type = root;
            for (var i = 0; i < fields.Count; i++)
            {
                var field = Find(type, fields[i]);
                if (field == null)
                {
                    return null;
                }

                if (i > 0 && !type.IsValueType)
                {
                    var step = Expression.Variable(type, "step" + i);
                    variables.Add(step);
                    body.Add(Expression.Assign(step, current));
                    body.Add(Expression.IfThen(Expression.ReferenceEqual(step, Expression.Constant(null)), Expression.Return(done, Expression.Constant(null))));
                    current = step;
                }

                current = Expression.Field(current, field);
                type = field.FieldType;
            }

            body.Add(Expression.Label(done, Expression.Convert(current, typeof(object))));
            valueType = type;
            return Expression.Lambda<Func<object, object?>>(Expression.Block(typeof(object), variables, body), target).Compile();
        }
    }
}
