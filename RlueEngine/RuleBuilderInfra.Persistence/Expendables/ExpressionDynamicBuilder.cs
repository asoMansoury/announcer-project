using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace RuleBuilderInfra.Persistence
{
    public static class ExpressionDynamicBuilder
    {
        private static readonly Dictionary<int, Delegate> Cache = new Dictionary<int, Delegate>();

        public static Func<T, bool> GetPredicate<T>(Expression<Func<T, bool>> expression)
        {
            var key = expression.GetHashCode();
            if (Cache.TryGetValue(key, out Delegate cachedDelegate))
            {
                return (Func<T, bool>)cachedDelegate;
            }
            var compiledDelegate = expression.Compile();

            Cache[key] = compiledDelegate;

            return compiledDelegate;
        }
        public static Expression<Func<T, bool>> CreateEqualExpression<T>(string propertyName, object value)
        {
            var param = Expression.Parameter(typeof(T), "P");

            var member = Expression.Property(param, propertyName);

            var constant = Expression.Constant(value);

            var body = Expression.Equal(member, constant);

            return Expression.Lambda<Func<T, bool>>(body, param);
        }

        public static BinaryExpression CreateEqualBinaryExpressionString<T>(string propertyName, object value, Type typeValue)
        {
            var param = Expression.Parameter(typeof(T), "P");

            var member = Expression.Property(param, propertyName);

            var constant = Expression.Constant(value, typeValue);

            return Expression.Equal(methodCallExpressionForString(member), constant);
        }

        public static BinaryExpression NotEqualBinaryExpressionString<T>(string propertyName, object value, Type typeValue)
        {
            var param = Expression.Parameter(typeof(T), "P");

            var member = Expression.Property(param, propertyName);

            var constant = Expression.Constant(value, typeValue);

            var body = Expression.NotEqual(methodCallExpressionForString(member), constant);

            return body;
        }

        public static MethodCallExpression StartsWithExpression<T>(string propertyName, string startsWith, Type typeValue)
        {

            var startsWithMethod = typeof(string).GetMethod("StartsWith", new[] { typeof(string) });

            var p = Expression.Parameter(typeof(T), "p"); // p => ...
            var memberExpression = Expression.Property(p, propertyName); // ... p.Propery

            var startsWithValue = Expression.Constant(startsWith, typeValue); // "some prefix"

            var startsWithExpression = Expression.Call(methodCallExpressionForString(memberExpression), startsWithMethod, startsWithValue); // ... p.Property.StartsWith("some prefix")

            return startsWithExpression;
        }

        private static MethodCallExpression methodCallExpressionForString(MemberExpression member)
        {

            var toLowerMethod = typeof(string).GetMethod("ToLower", Type.EmptyTypes);
            var TrimMethod = typeof(string).GetMethod("Trim", Type.EmptyTypes);

            var memberAfterToLower = Expression.Call(member, toLowerMethod);
            var memberAfterTrim = Expression.Call(memberAfterToLower, TrimMethod);
            return memberAfterTrim;
        }

        public static BinaryExpression CreateEqualBinaryExpressionForNumbers<T>(string propertyName, object value, Type typeValue)
        {
            var param = Expression.Parameter(typeof(T), "P");
            var member = Expression.Property(param, propertyName);

            if (typeValue == typeof(Int32) || typeValue == typeof(Int32?))
            {
                if (int.TryParse(value.ToString(), out int intValue))
                {
                    var nullableConstant = Expression.Constant(intValue, typeValue);
                    var hasValueExpr = Expression.Property(member, "HasValue");
                    var nullableValueExpr = Expression.Property(member, "Value");
                    var equalExpr = Expression.Equal(nullableValueExpr, nullableConstant);

                    // Combine the comparison with the 'HasValue' check using AndAlso
                    return Expression.AndAlso(hasValueExpr, equalExpr);
                }
                else
                {
                    throw new ArgumentException("Value could not be converted to Int32.");
                }
            }
            else if (typeValue == typeof(Int64) || typeValue == typeof(Int64?))
            {
                if (long.TryParse(value.ToString(), out long longValue))
                {
                    var nullableConstant = Expression.Constant(longValue, typeValue);
                    var hasValueExpr = Expression.Property(member, "HasValue");
                    var nullableValueExpr = Expression.Property(member, "Value");
                    var equalExpr = Expression.Equal(nullableValueExpr, nullableConstant);

                    // Combine the comparison with the 'HasValue' check using AndAlso
                    return Expression.AndAlso(hasValueExpr, equalExpr);
                }
                else
                {
                    throw new ArgumentException("Value could not be converted to Int64.");
                }
            }
            else
            {
                throw new ArgumentException("Unsupported integer type. Only Int32 and Int64 are supported.");
            }
        }



        public static BinaryExpression CreateEqualBinaryExpressionForDateTime<T>(string propertyName, object value, Type typeValue)
        {
            var param = Expression.Parameter(typeof(T), "P");
            var member = Expression.Property(param, propertyName);

            if (typeValue == typeof(DateTime))
            {
                if (DateTime.TryParse(value.ToString(), out DateTime intValue))
                {
                    var constant = Expression.Constant(intValue, typeValue);

                    var nullableConstant = Expression.Constant(intValue, typeValue);
                    var hasValueExpr = Expression.Property(member, "HasValue");
                    var nullableValueExpr = Expression.Property(member, "Value");
                    var equalExpr = Expression.Equal(nullableValueExpr, nullableConstant);

                    // Combine the comparison with the 'HasValue' check using AndAlso
                    return Expression.AndAlso(hasValueExpr, equalExpr);
                }
                else
                {
                    throw new ArgumentException("Value could not be converted to Int32.");
                }
            }
            else
            {
                throw new ArgumentException("Unsupported integer type. Only Int32 and Int64 are supported.");
            }
        }



        public static BinaryExpression CreateEqualBinaryExpressionForNullableBoolean<T>(string propertyName, object value, Type typeValue)
        {
            var param = Expression.Parameter(typeof(T), "P");
            var member = Expression.Property(param, propertyName);

            if (typeValue == typeof(Boolean))
            {
                if (value.ToString() == "0")
                    value = "false";
                else if (value.ToString() == "1")
                    value = "true";
                if (Boolean.TryParse(value.ToString(), out Boolean intValue))
                {
                    var constant = Expression.Constant(intValue, typeValue);

                    var nullableConstant = Expression.Constant(intValue, typeValue);
                    var hasValueExpr = Expression.Property(member, "HasValue");
                    var nullableValueExpr = Expression.Property(member, "Value");
                    var equalExpr = Expression.Equal(nullableValueExpr, nullableConstant);

                    // Combine the comparison with the 'HasValue' check using AndAlso
                    return Expression.AndAlso(hasValueExpr, equalExpr);
                }
                else
                {
                    throw new ArgumentException("Value could not be converted to Boolean.");
                }
            }
            else
            {
                throw new ArgumentException("Unsupported integer type. Only Boolean");
            }
        }

        public static BinaryExpression CreateEqualBinaryExpressionForBoolean<T>(string propertyName, object value, Type typeValue)
        {
            var param = Expression.Parameter(typeof(T), "P");
            var member = Expression.Property(param, propertyName);

            if (typeValue == typeof(Boolean))
            {
                if (value.ToString() == "0")
                    value = false;
                else if (value.ToString() == "1")
                    value = true;

                if (Boolean.TryParse(value.ToString(), out bool boolValue))
                {
                    var constant = Expression.Constant(boolValue, typeValue);
                    var equalExpr = Expression.Equal(member, constant);
                    return equalExpr;
                }
                else
                {
                    throw new ArgumentException("Value could not be converted to Boolean.");
                }
            }
            else
            {
                throw new ArgumentException("Unsupported Boolean type.");
            }
        }

        public static Expression<Func<T, bool>> NotEqualExpression<T>(string propertyName, object value)
        {
            var param = Expression.Parameter(typeof(T), "P");

            var member = Expression.Property(param, propertyName);

            var constant = Expression.Constant(value);

            var body = Expression.NotEqual(member, constant);

            return Expression.Lambda<Func<T, bool>>(body, param);
        }



        public static BinaryExpression NotEqualBinaryExpressionNumbers<T>(string propertyName, object value, Type typeValue)
        {
            var param = Expression.Parameter(typeof(T), "P");

            var member = Expression.Property(param, propertyName);

            if (typeValue == typeof(Int32))
            {
                if (int.TryParse(value.ToString(), out int intValue))
                {
                    var constant = Expression.Constant(intValue, typeValue);
                    return Expression.NotEqual(member, constant);
                }
                else
                {
                    throw new ArgumentException("Value could not be converted to Int32.");
                }
            }
            else if (typeValue == typeof(Int64))
            {
                if (long.TryParse(value.ToString(), out long longValue))
                {
                    var constant = Expression.Constant(longValue, typeValue);
                    return Expression.NotEqual(member, constant);
                }
                else
                {
                    throw new ArgumentException("Value could not be converted to Int64.");
                }
            }
            else
            {
                throw new ArgumentException("Unsupported integer type. Only Int32 and Int64 are supported.");
            }
        }

        public static BinaryExpression GreaterThanBinaryExpressionNumbers<T>(string propertyName, object value, Type typeValue)
        {
            var param = Expression.Parameter(typeof(T), "P");

            var member = Expression.Property(param, propertyName);


            if (typeValue == typeof(Int32))
            {
                if (int.TryParse(value.ToString(), out int intValue))
                {
                    var constant = Expression.Constant(intValue, typeValue);
                    return Expression.GreaterThan(member, constant);
                }
                else
                {
                    throw new ArgumentException("Value could not be converted to Int32.");
                }
            }
            else if (typeValue == typeof(Int64))
            {
                if (long.TryParse(value.ToString(), out long longValue))
                {
                    var constant = Expression.Constant(longValue, typeValue);
                    return Expression.GreaterThan(member, constant);
                }
                else
                {
                    throw new ArgumentException("Value could not be converted to Int64.");
                }
            }
            else
            {
                throw new ArgumentException("Unsupported integer type. Only Int32 and Int64 are supported.");
            }
        }

        public static BinaryExpression GreaterThanEqualBinaryExpressionNumbers<T>(string propertyName, object value, Type typeValue)
        {
            var param = Expression.Parameter(typeof(T), "P");

            var member = Expression.Property(param, propertyName);
            if (typeValue == typeof(Int32))
            {
                if (int.TryParse(value.ToString(), out int intValue))
                {
                    var constant = Expression.Constant(intValue, typeValue);
                    return Expression.GreaterThanOrEqual(member, constant);
                }
                else
                {
                    throw new ArgumentException("Value could not be converted to Int32.");
                }
            }
            else if (typeValue == typeof(Int64))
            {
                if (long.TryParse(value.ToString(), out long longValue))
                {
                    var constant = Expression.Constant(longValue, typeValue);
                    return Expression.GreaterThanOrEqual(member, constant);
                }
                else
                {
                    throw new ArgumentException("Value could not be converted to Int64.");
                }
            }
            else
            {
                throw new ArgumentException("Unsupported integer type. Only Int32 and Int64 are supported.");
            }
        }

        public static BinaryExpression LessThanBinaryExpressionNumbers<T>(string propertyName, object value, Type typeValue)
        {
            var param = Expression.Parameter(typeof(T), "P");

            var member = Expression.Property(param, propertyName);

            if (typeValue == typeof(Int32))
            {
                if (int.TryParse(value.ToString(), out int intValue))
                {
                    var constant = Expression.Constant(intValue, typeValue);
                    return Expression.LessThan(member, constant);
                }
                else
                {
                    throw new ArgumentException("Value could not be converted to Int32.");
                }
            }
            else if (typeValue == typeof(Int64))
            {
                if (long.TryParse(value.ToString(), out long longValue))
                {
                    var constant = Expression.Constant(longValue, typeValue);
                    return Expression.LessThan(member, constant);
                }
                else
                {
                    throw new ArgumentException("Value could not be converted to Int64.");
                }
            }
            else
            {
                throw new ArgumentException("Unsupported integer type. Only Int32 and Int64 are supported.");
            }
        }

        public static BinaryExpression LessThanEqualBinaryExpressionNumbers<T>(string propertyName, object value, Type typeValue)
        {
            var param = Expression.Parameter(typeof(T), "P");

            var member = Expression.Property(param, propertyName);

            if (typeValue == typeof(Int32))
            {
                if (int.TryParse(value.ToString(), out int intValue))
                {
                    var constant = Expression.Constant(intValue, typeValue);
                    return Expression.LessThanOrEqual(member, constant);
                }
                else
                {
                    throw new ArgumentException("Value could not be converted to Int32.");
                }
            }
            else if (typeValue == typeof(Int64))
            {
                if (long.TryParse(value.ToString(), out long longValue))
                {
                    var constant = Expression.Constant(longValue, typeValue);
                    return Expression.LessThanOrEqual(member, constant);
                }
                else
                {
                    throw new ArgumentException("Value could not be converted to Int64.");
                }
            }
            else
            {
                throw new ArgumentException("Unsupported integer type. Only Int32 and Int64 are supported.");
            }
        }

        public static Expression ContainsExpression<T>(string propertyName, string value, Type typeValue)
        {
            var param = Expression.Parameter(typeof(T), "p");

            var member = Expression.Property(param, propertyName);

            var constant = Expression.Constant(value, typeValue);

            var body = Expression.Call(member, "Contains", Type.EmptyTypes, constant);

            return body;
        }




        //public static Expression<Func<T, bool>> StartsWithExpression<T>(this IQueryable<T> input, string propertyName, string startsWith)
        //{
        //    var elemenType = input.ElementType;
        //    var property = elemenType.GetProperty(propertyName);
        //    if (property == null)
        //        throw new ArgumentException($"There is no property {propertyName} in {elemenType.Name}");
        //    if (property.PropertyType != typeof(string))
        //        throw new ArgumentException($"Expected string property but actual type is {property.PropertyType.Name}");

        //    var startsWithMethod = typeof(string).GetMethod("StartsWith", new[] { typeof(string) });

        //    var p = Expression.Parameter(elemenType, "p"); // p => ...
        //    var memberExpression = Expression.Property(p, property); // ... p.Propery
        //    var startsWithValue = Expression.Constant(startsWith); // "some prefix"
        //    var startsWithExpression = Expression.Call(memberExpression, startsWithMethod, startsWithValue); // ... p.Property.StartsWith("some prefix")
        //    var result = Expression.Lambda<Func<T, bool>>(startsWithExpression, p); // p => p.Property.StartsWith("some prefix")

        //    return result;
        //}




        public static Expression<Func<T, bool>> EqualExpression<T>(IDictionary<string, object> filters)
        {
            var param = Expression.Parameter(typeof(T), "P");

            Expression? body = null;

            foreach (var pair in filters)
            {
                var member = Expression.Property(param, pair.Key);

                var constant = Expression.Constant(pair.Value);

                var expression = Expression.Equal(member, constant);

                body = body == null ? expression : Expression.AndAlso(body, expression);
            }

            return Expression.Lambda<Func<T, bool>>(body, param);
        }

        public static Expression<Func<T, bool>> InExpression<T>(string propertyName, object value)
        {
            var param = Expression.Parameter(typeof(T), "p");

            var member = Expression.Property(param, propertyName);

            var propertyType = ((PropertyInfo)member.Member).PropertyType;

            var constant = Expression.Constant(value);

            var body = Expression.Call(typeof(Enumerable), "Contains", new[] { propertyType }, constant, member);

            return Expression.Lambda<Func<T, bool>>(body, param);
        }

        public static Expression<Func<T, bool>> NestedExpression<T>(string propertyName, object value)
        {
            var param = Expression.Parameter(typeof(T), "p");
            Expression member = param;
            foreach (var namePart in propertyName.Split('.'))
            {
                member = Expression.Property(member, namePart);
            }
            var constant = Expression.Constant(value);
            var body = Expression.Equal(member, constant);
            return Expression.Lambda<Func<T, bool>>(body, param);
        }


        public static Expression<Func<T, bool>> BetweenExpression<T>(
            string propertyName,
            object lowerValue,
            object upperValue
        )
        {
            var param = Expression.Parameter(typeof(T), "p");
            var member = Expression.Property(param, propertyName);
            var body = Expression.AndAlso(
                Expression.GreaterThanOrEqual(member, Expression.Constant(lowerValue)),
                Expression.LessThanOrEqual(member, Expression.Constant(upperValue))
            );
            return Expression.Lambda<Func<T, bool>>(body, param);
        }
    }
}
