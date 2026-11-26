using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using RuleBuilderInfra.Domain.ScanningEntities;
using RuleBuilderInfra.Persistence.Expendables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace RuleBuilderInfra.Persistence
{
    public static class CommonUtility
    {
        public static TAttribute? GetAttribute<TAttribute>(this Enum value)
        {
            Type? enumType = value.GetType();
            var name = Enum.GetName(enumType, value);
            return enumType.GetField(name).GetCustomAttributes(false).OfType<TAttribute>().SingleOrDefault();
        }
        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }
        public static string GeneratingQuery(Object obj)
        {
            StringBuilder result = new StringBuilder();
            var properties = obj.GetType().GetProperties();
            var totalRecords = properties.Length - 1;
            int currentIndex = 0;

            var sortedProperties = properties.OrderBy(t => t.Name).ToList();
            string conditionCode = "AND";
            foreach (var item in sortedProperties)
            {
                var PropertyName = item.Name;
                var PropertyValue = item.GetValue(obj).ToString();
                var CondtionCode = currentIndex == totalRecords ? "" : $"{conditionCode} ";
                var OperatorCode = "Eq";
                string generatedQuery = $"{PropertyName} {OperatorCode} {PropertyValue} {CondtionCode}";
                currentIndex++;
                if (!string.IsNullOrEmpty(PropertyValue))
                {
                    if (result.Length == 0 || result.ToString().Trim().EndsWith(conditionCode))
                        result.Append(generatedQuery);
                    else
                        result.Append(conditionCode + " " + generatedQuery);
                }
                else
                {
                    if (result.ToString().Trim().EndsWith(conditionCode))
                        result.Remove(result.ToString().LastIndexOf(conditionCode), 3);
                }

            }
            return result.ToString().Trim();
        }

        public static string GeneratingQuery(PropertyInfo[] properties,Object obj)
        {
            StringBuilder result = new StringBuilder();
            var totalRecords = properties.Length - 1;
            int currentIndex = 0;

            var sortedProperties = properties.OrderBy(t => t.Name).ToList();
            string conditionCode = "AND";
            foreach (var item in sortedProperties)
            {
                var PropertyName = item.Name;
                var PropertyValue = item.GetValue(obj).ToString();
                var CondtionCode = currentIndex == totalRecords ? "" : $"{conditionCode} ";
                var OperatorCode = "Eq";
                string generatedQuery = $"{PropertyName} {OperatorCode} {PropertyValue} {CondtionCode}";
                currentIndex++;
                if (!string.IsNullOrEmpty(PropertyValue))
                {
                    if (result.Length == 0 || result.ToString().Trim().EndsWith(conditionCode))
                        result.Append(generatedQuery);
                    else
                        result.Append(conditionCode + " " + generatedQuery);
                }
                else
                {
                    if (result.ToString().Trim().EndsWith(conditionCode))
                        result.Remove(result.ToString().LastIndexOf(conditionCode), 3);
                }

            }
            return result.ToString().Trim();
        }
        public static string GeneratingQuery(List<ExpressionFinderDto> obj)
        {
            StringBuilder result = new StringBuilder();
            var totalRecords = obj.Count;
            int currentIndex = 0;


            string conditionCode = "AND";
            foreach (var item in obj)
            {
                var PropertyName = item.PropertyName;
                var PropertyValue = item.PropertyValue;
                var CondtionCode = currentIndex == totalRecords ? "" : $"{conditionCode} ";
                var OperatorCode = "Eq";
                string generatedQuery = $"{PropertyName} {OperatorCode} {PropertyValue} {CondtionCode}";
                currentIndex++;
                if (!string.IsNullOrEmpty(PropertyValue))
                {
                    if (result.Length == 0 || result.ToString().Trim().EndsWith(conditionCode))
                        result.Append(generatedQuery);
                    else
                        result.Append(conditionCode + " " + generatedQuery);
                }
                else
                {
                    if (result.ToString().Trim().EndsWith(conditionCode))
                        result.Remove(result.ToString().LastIndexOf(conditionCode), 3);
                }

            }
            return result.ToString().Trim();
        }

        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }
        public static T? LoadJsonFile<T>(string fileName) where T : class
        {
            T? parsedObject = null;
            try
            {
                var datafilePath = Path.Combine(Directory.GetCurrentDirectory(), "FeedData", fileName);
                string jsonString = File.ReadAllText(datafilePath);
                parsedObject = JsonConvert.DeserializeObject<T>(jsonString);
            }
            catch (Exception ex)
            {

                throw;
            }

            return parsedObject;
        }

        public static Type LoadAssemblyType(string assemblyName, string entityTypeCode)
        {
            Assembly assembly = Assembly.Load(assemblyName);
            Type entityType = assembly.GetType(entityTypeCode);
            return entityType;
        }


        public static Type LoadAssemblyType(Assembly assembly, string entityTypeCode)
        {
            Type entityType = assembly.GetType(entityTypeCode);
            return entityType;
        }

        public static Type LoadPrimitiveTypes(string propertyName)
        {
            string assemblyName = "mscorlib";
            Assembly assembly = Assembly.Load(assemblyName);
            string typeName = $"System.{propertyName}";
            return assembly.GetType(typeName);
        }

        public static Dictionary<string, string> GetKeyValuePairs(Type T)
        {
            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
            T.GetProperties().Select(item => item).ToList().ForEach(item =>
            {
                if (item.GetCustomAttributes(typeof(ScanningAttribute), true).Length == 0)
                {
                    var propertyName = item.Name;
                    Type underlyingType = Nullable.GetUnderlyingType(item.PropertyType);
                    Type actualType = underlyingType ?? item.PropertyType;
                    keyValuePairs.Add(propertyName, actualType.Name);
                }
                else
                {
                    item.GetCustomAttributes(typeof(ScanningAttribute), true)
                         .Where(et => (et as ScanningAttribute).ScannProperty == true)
                         .ToList()
                         .ForEach(obj =>
                         {
                             Type underlyingType = Nullable.GetUnderlyingType(item.PropertyType);
                             Type actualType = underlyingType ?? item.PropertyType;
                             keyValuePairs.Add(item.Name, actualType.Name);
                         });
                }

            });
            return keyValuePairs;
        }


    }
}
