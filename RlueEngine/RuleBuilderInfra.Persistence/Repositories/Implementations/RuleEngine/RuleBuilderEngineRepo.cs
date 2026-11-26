using Microsoft.Extensions.DependencyInjection;
using RuleBuilderInfra.Domain;
using RuleBuilderInfra.Domain.Entities;
using RuleBuilderInfra.Persistence.Repositories.Contracts;
using RuleBuilderInfra.Persistence.Repositories.Contracts.RuleEngine;
using RuleBuilderInfra.Persistence.Repositories.Implementations.RuleEngine.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace RuleBuilderInfra.Persistence.Repositories.Implementations.RuleEngine
{
    public class RuleBuilderEngineRepo<T> : BaseRepository, IRuleBuilderEngineRepo<T>
    {
        private Expression? bodyQuery = null;
        private Expression? leftQuery = null;
        private Stack<QueueEntity<T>>? queries;
        private readonly IFieldOperatorJoiningRepository _fieldOperatorJoiningRepository;
        private readonly IFieldTypesRepository _fieldTypesRepository;
        private Dictionary<string, string> _keyValuePairs;
        private List<FieldTypesEntity> _fieldTypesEntities;

        public RuleBuilderEngineRepo(RuleEngineContext ruleEngineContext,
                                    IFieldOperatorJoiningRepository fieldOperatorJoiningRepository,
                                    IFieldTypesRepository fieldTypesRepository) : base(ruleEngineContext)
        {
            this._fieldOperatorJoiningRepository = fieldOperatorJoiningRepository;
            _fieldTypesRepository = fieldTypesRepository;

        }


        /// <summary>
        /// Generates a query builder function based on the specified RuleEntity.
        /// </summary>
        /// <typeparam name="T">The type of the entity the query will operate on.</typeparam>
        /// <param name="ruleEntity">The RuleEntity used to generate the query.</param>
        /// <returns>
        /// A generic Func&lt;T, bool&gt; representing the generated query function.
        /// The function can be used to filter entities based on the provided RuleEntity conditions.
        /// </returns>
        /// 
        public Func<T, bool> GenerateQueryBuilder(RuleEntity ruleEntity)
        {
            ///It loads pull the custom defined data types from the database
            _fieldTypesEntities = _fieldTypesRepository.GetFieldTypesAsync().Result;

            ///This  function goes into the table and will find out what is the type of its columns
            GetPropertyPairs(ruleEntity.EntityCategoryCode, ruleEntity.EntityCode);


            var conditions = ruleEntity.Conditions;

            ///Itererate over condition data structure and generate lambda query expression for linq to be usable in DbContext
            FillingQueueWithQueries(conditions);


            var QueryBuilder = GenerateQuery();

            return QueryBuilder;
        }

        public Func<T, bool> GenerateQueryBuilder(Assembly assembly,RuleEntity ruleEntity)
        {
            ///It loads pull the custom defined data types from the database
            _fieldTypesEntities = _fieldTypesRepository.GetFieldTypesAsync().Result;

            ///This  function goes into the table and will find out what is the type of its columns
            GetPropertyPairs(assembly, ruleEntity.EntityCode);


            var conditions = ruleEntity.Conditions;

            ///Itererate over condition data structure and generate lambda query expression for linq to be usable in DbContext
            FillingQueueWithQueries(conditions);


            var QueryBuilder = GenerateQuery();

            return QueryBuilder;
        }


        /// <summary>
        /// This function iterates over <stack><QueryEntity<T><QueryEntity<T></stack> collection 
        /// and generate final expression and in final step it compiles the built expression to LambdaExpression which is 
        /// Linq Query Expression.
        /// </summary>
        /// <returns></returns>
        private Func<T, bool> GenerateQuery()
        {
            //iterate over generated queries from condition entity 
            queries.GroupBy(z => z.groupID).ToList().ForEach(z =>
            {
                var groupedQueueEntities = new Queue<QueueEntity<T>>();
                z.Select(z => z as QueueEntity<T>).ToList().ForEach(item =>
                {
                    groupedQueueEntities.Enqueue(item);
                });

                bodyQuery = null;
                var rightQuery = GeneratingExpressionFromQueue<T>(groupedQueueEntities);
                leftQuery = leftQuery == null ? rightQuery : Expression.AndAlso(rightQuery, leftQuery);
            });


            var param = Expression.Parameter(typeof(T), "P");
            leftQuery = (Expression)new ParameterReplacer(param).Visit(leftQuery);
            var queryLambda = Expression.Lambda<Func<T, bool>>(leftQuery, param).Compile();
            return queryLambda;
        }



        private string GetPropertyTypeByName(string propertyName)
        {
            var propertyType = _keyValuePairs.SingleOrDefault(kv => kv.Key.ToLower() == propertyName.ToLower());
            if (propertyType.Value == null)
                throw new ArgumentNullException(nameof(GetPropertyTypeByName));
            return _fieldTypesEntities.SingleOrDefault(property => property.FieldType.ToLower().Equals(propertyType.Value.ToLower()))!.FieldTypeCode;
        }

        private void FillingQueueWithQueries(List<ConditionRuleEntity> conditionRuleEntities, int parentId = 0)
        {
            Expression<Func<T, bool>> resultQuery = null;
            queries = queries == null ? new Stack<QueueEntity<T>>() : queries;
            var param = Expression.Parameter(typeof(T), "P");

            foreach (var item in conditionRuleEntities)
            {
                if (item.Conditions != null && item.Conditions.Count > 0)
                    FillingQueueWithQueries(item.Conditions, item.Id);
                item.ParentId = parentId == 0 ? null : parentId;
                Expression query = null;
                var fieldTypeCode = GetPropertyTypeByName(item.PropertyName);
                GenerateExpressionBasedOnFieldTypes(item,fieldTypeCode);

                Type fieldTypeOf = GetTypeOfProperty(fieldTypeCode);
                if (fieldTypeCode == RuleConstants.StringCode)
                {
                    if (item.OperatorTypeCode == RuleConstants.EqualCode)
                        query = ExpressionDynamicBuilder.CreateEqualBinaryExpressionString<T>(item.PropertyName, item.Value.ToLower().Trim(), fieldTypeOf);
                    else if (item.OperatorTypeCode == RuleConstants.NotEqualToCode)
                        query = ExpressionDynamicBuilder.NotEqualBinaryExpressionString<T>(item.PropertyName, item.Value.ToLower().Trim(), fieldTypeOf);
                    else if (item.OperatorTypeCode == RuleConstants.StartsWithCode)
                        query = ExpressionDynamicBuilder.StartsWithExpression<T>(item.PropertyName, item.Value.ToLower().Trim(), fieldTypeOf);
                    else if (item.OperatorTypeCode == RuleConstants.ContainsCode)
                        query = ExpressionDynamicBuilder.ContainsExpression<T>(item.PropertyName, item.Value.ToLower().Trim(), fieldTypeOf);
                }
                else if (fieldTypeCode == RuleConstants.Int32Code || fieldTypeCode == RuleConstants.Int64Code)
                {
                    if (item.OperatorTypeCode == RuleConstants.EqualCode)
                        query = ExpressionDynamicBuilder.CreateEqualBinaryExpressionForNumbers<T>(item.PropertyName, item.Value, fieldTypeOf);
                    else if (item.OperatorTypeCode == RuleConstants.NotEqualToCode)
                        query = ExpressionDynamicBuilder.NotEqualBinaryExpressionNumbers<T>(item.PropertyName, item.Value, fieldTypeOf);
                    else if (item.OperatorTypeCode == RuleConstants.GreaterThanCode)
                        query = ExpressionDynamicBuilder.GreaterThanBinaryExpressionNumbers<T>(item.PropertyName, item.Value, fieldTypeOf);
                    else if (item.OperatorTypeCode == RuleConstants.GreaterEqualCode)
                        query = ExpressionDynamicBuilder.GreaterThanEqualBinaryExpressionNumbers<T>(item.PropertyName, item.Value, fieldTypeOf);
                    else if (item.OperatorTypeCode == RuleConstants.LowerThanCode)
                        query = ExpressionDynamicBuilder.LessThanBinaryExpressionNumbers<T>(item.PropertyName, item.Value, fieldTypeOf);
                    else if (item.OperatorTypeCode == RuleConstants.LowerEqualCode)
                        query = ExpressionDynamicBuilder.LessThanEqualBinaryExpressionNumbers<T>(item.PropertyName, item.Value, fieldTypeOf);
                }else if(fieldTypeCode==RuleConstants.DateTimeCode)
                {
                    if (item.OperatorTypeCode ==  RuleConstants.EqualCode)
                    {
                        query = ExpressionDynamicBuilder.CreateEqualBinaryExpressionForDateTime<T>(item.PropertyName,item.Value, fieldTypeOf);
                    }
                }
                else if (fieldTypeCode == RuleConstants.BooleanCode)
                {
                    if (item.OperatorTypeCode == RuleConstants.EqualCode)
                    {
                        query = ExpressionDynamicBuilder.CreateEqualBinaryExpressionForBoolean<T>(item.PropertyName, item.Value, fieldTypeOf);
                    }
                }


                queries.Push(new QueueEntity<T>
                {
                    query = query,
                    groupID = item.ParentId != null ? item.ParentId.Value : item.Id,
                    condition = item.ConditionCode
                });
            }
        }

        private void GenerateExpressionBasedOnFieldTypes(ConditionRuleEntity item,string fielTypeCode)
        {
            var fieldTypesAllowedForCallingMethods = _fieldOperatorJoiningRepository.GetFieldOperatorByCode(fielTypeCode).Result;
            if (fieldTypesAllowedForCallingMethods == null)
                throw new NullReferenceException();
            if (!fieldTypesAllowedForCallingMethods.Any(z => z.OperatorTypeCode == item.OperatorTypeCode))
                throw new ArgumentOutOfRangeException();
        }

        private Type GetTypeOfProperty(string code)
        {
            var fileType = this._fieldTypesRepository.GetFieldTypesEntityByCodeAsync(code).Result;
            if (fileType.FieldTypeCode == RuleConstants.StringCode)
                return typeof(String);
            else if (fileType.FieldTypeCode == RuleConstants.Int32Type)
                return typeof(Int32);
            else if (fileType.FieldTypeCode == RuleConstants.Int64Code)
                return typeof(Int64);
            else if(fileType.FieldTypeCode== RuleConstants.DateTimeCode)
                return typeof(DateTime);            
            else if(fileType.FieldTypeCode== RuleConstants.BooleanCode)
                return typeof(Boolean);
            else 
                throw new ArgumentOutOfRangeException(nameof(GetTypeOfProperty));    
        }


        private Expression GeneratingExpressionFromQueue<T>(Queue<QueueEntity<T>> queueEntities)
        {

            var lastQuery = queueEntities.Dequeue();
            if (queueEntities.Count > 0)
                GeneratingExpressionFromQueue(queueEntities);
            if (lastQuery.condition == "OR")
                bodyQuery = bodyQuery == null ? lastQuery.query : Expression.Or(bodyQuery, lastQuery.query);
            else if (lastQuery.condition == "AND")
                bodyQuery = bodyQuery == null ? lastQuery.query : Expression.AndAlso(bodyQuery, lastQuery.query);
            else
                bodyQuery = bodyQuery == null ? lastQuery.query : Expression.AndAlso(bodyQuery, lastQuery.query);
            return bodyQuery;
        }


        public async Task<Dictionary<string, string>> GetPropertyPairs(string assemblyName, string entityTypeCode)
        {
            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
            var type = CommonUtility.LoadAssemblyType(assemblyName, entityTypeCode);
            _keyValuePairs = CommonUtility.GetKeyValuePairs(type);
            return keyValuePairs;
        }

        public async Task<Dictionary<string, string>> GetPropertyPairs(Assembly assembly, string entityTypeCode)
        {
            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
            var type = CommonUtility.LoadAssemblyType(assembly, entityTypeCode);
            _keyValuePairs = CommonUtility.GetKeyValuePairs(type);
            return keyValuePairs;
        }
    }
}
