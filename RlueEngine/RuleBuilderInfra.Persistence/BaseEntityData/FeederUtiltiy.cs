using RuleBuilderInfra.Domain;
using RuleBuilderInfra.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RuleBuilderInfra.Persistence.BaseEntityData
{
    public class FeederUtiltiy
    {
        public virtual List<ConditionEntity> GetConditions()
        {
            var entities = new List<ConditionEntity>();
            entities.Add(new ConditionEntity()
            {
                Id = 1,
                Code = "AND",
                Name = "And"
            });
            entities.Add(new ConditionEntity()
            {
                Id = 2,
                Code = "OR",
                Name = "Or"
            });
            return entities;
        }


        public virtual List<OperatorTypesEntity> GetOperatorTypesEntities()
        {
            var entities = new List<OperatorTypesEntity>();
            entities.Add(new OperatorTypesEntity
            {
                Name = "Equal",
                OperatorTypeCode = RuleConstants.EqualCode
            });
            entities.Add(new OperatorTypesEntity
            {
                Name = "NotEqual",
                OperatorTypeCode = RuleConstants.NotEqualToCode
            });
            entities.Add(new OperatorTypesEntity
            {
                Name = "GreaterThan",
                OperatorTypeCode = RuleConstants.GreaterThanCode
            });
            entities.Add(new OperatorTypesEntity
            {
                Name = "GreaterThanOrEqual",
                OperatorTypeCode = RuleConstants.GreaterEqualCode
            });
            entities.Add(new OperatorTypesEntity
            {
                Name = "LessThan",
                OperatorTypeCode = RuleConstants.LowerThanCode
            });
            entities.Add(new OperatorTypesEntity
            {
                Name = "LessThanOrEqual",
                OperatorTypeCode = RuleConstants.LowerEqualCode
            });
            entities.Add(new OperatorTypesEntity
            {
                Name = "StartsWith",
                OperatorTypeCode = RuleConstants.StartsWithCode
            });
            entities.Add(new OperatorTypesEntity
            {
                Name = "Contains",
                OperatorTypeCode = RuleConstants.ContainsCode
            });
            return entities;
        }

        public virtual List<FieldOperatorJoiningEntity> GetFieldOperatorJoiningEntities()
        {
            var entities = new List<FieldOperatorJoiningEntity>();
            entities.Add(new FieldOperatorJoiningEntity
            {
                OperatorTypeCode = RuleConstants.EqualCode,
                FieldTypeCode = RuleConstants.Int32Code
            });
            entities.Add(new FieldOperatorJoiningEntity
            {
                OperatorTypeCode = RuleConstants.NotEqualToCode,
                FieldTypeCode = RuleConstants.Int32Code
            });
            entities.Add(new FieldOperatorJoiningEntity
            {
                OperatorTypeCode = RuleConstants.GreaterThanCode,
                FieldTypeCode = RuleConstants.Int32Code
            });
            entities.Add(new FieldOperatorJoiningEntity
            {
                OperatorTypeCode = RuleConstants.GreaterEqualCode,
                FieldTypeCode = RuleConstants.Int32Code
            });
            entities.Add(new FieldOperatorJoiningEntity
            {
                OperatorTypeCode = RuleConstants.LowerThanCode,
                FieldTypeCode = RuleConstants.Int32Code
            });
            entities.Add(new FieldOperatorJoiningEntity
            {
                OperatorTypeCode =RuleConstants.LowerEqualCode,
                FieldTypeCode = RuleConstants.Int32Code
            });
            entities.Add(new FieldOperatorJoiningEntity
            {
                OperatorTypeCode = RuleConstants.EqualCode,
                FieldTypeCode = RuleConstants.StringCode
            });
            entities.Add(new FieldOperatorJoiningEntity
            {
                OperatorTypeCode =RuleConstants.NotEqualToCode,
                FieldTypeCode =RuleConstants.StringCode
            });
            entities.Add(new FieldOperatorJoiningEntity
            {
                OperatorTypeCode =RuleConstants.EqualCode,
                FieldTypeCode = RuleConstants.DateTimeCode
            });            
            entities.Add(new FieldOperatorJoiningEntity
            {
                OperatorTypeCode =RuleConstants.EqualCode,
                FieldTypeCode = RuleConstants.BooleanCode
            });
            //entities.Add(new FieldOperatorJoiningEntity
            //{
            //    OperatorTypeCode = "Stw",
            //    FieldTypeCode = "ST"
            //});
            //entities.Add(new FieldOperatorJoiningEntity
            //{
            //    OperatorTypeCode = "Cte",
            //    FieldTypeCode = "ST"
            //});
            return entities;
        }

        public virtual List<FieldTypesEntity> GetFieldTypesEntities()
        {
            var entities = new List<FieldTypesEntity>();
            entities.Add(new FieldTypesEntity()
            {
                FieldType = RuleConstants.StringType,
                FieldTypeCode = RuleConstants.StringCode,
                AssemblyName = RuleConstants.StringAssemlby
            });
            entities.Add(new FieldTypesEntity()
            {
                FieldType = RuleConstants.Int32Type,
                FieldTypeCode = RuleConstants.Int32Code,
                AssemblyName = RuleConstants.Int32Assemlby
            });
            entities.Add(new FieldTypesEntity()
            {
                FieldType = RuleConstants.Int64Type,
                FieldTypeCode = RuleConstants.Int64Code,
                AssemblyName = RuleConstants.Int64Assemlby
            });
            entities.Add(new FieldTypesEntity()
            {
                FieldType = RuleConstants.DateTimeType,
                FieldTypeCode = RuleConstants.DateTimeCode,
                AssemblyName = RuleConstants.DateTimeAssemlby
            });
            entities.Add(new FieldTypesEntity()
            {
                FieldType = RuleConstants.BooleanType,
                FieldTypeCode = RuleConstants.BooleanCode,
                AssemblyName = RuleConstants.BooleanAssemlby
            });
            return entities;
        }

        public virtual List<FakeDataEntity> GetFakeDataEntities()
        {
            var entities = new List<FakeDataEntity>();
            int id = 1;
            entities.Add(new FakeDataEntity()
            {
                Id = id++,
                Movie = "Spider",
                Province = "Ontario",
                Distributor = "Paramond",
                PlayWeek = DateTime.Now,
                IsActive=true
            });
            entities.Add(new FakeDataEntity()
            {
                Id = id++,
                Movie = "Sinderella",
                Province = "Quebec",
                Distributor = "Paramond",
                PlayWeek = DateTime.Parse("2024-01-01"),
                IsActive = true
            });
            entities.Add(new FakeDataEntity()
            {
                Id = id++,
                Movie = "The Notebook",
                Province = "Calgary",
                Distributor = "Disney",
                IsActive = true
            });
            entities.Add(new FakeDataEntity()
            {
                Id = id++,
                Movie = "SpiderMan",
                Province = "Ontario",
                Distributor = "Lionsgate",
                PlayWeek = DateTime.Parse("2024-03-01"),
                IsActive = true
            });
            entities.Add(new FakeDataEntity()
            {
                Id = id++,
                Movie = "The Notebook",
                Province = "Quebec",
                Distributor = "Lionsgate",
                PlayWeek = DateTime.Parse("2024-01-10"),
                IsActive = false
            });
            entities.Add(new FakeDataEntity()
            {
                Id = id++,
                Movie = "Notebook",
                Province = "Quebec",
                Distributor = "Disney",
                IsActive = true
            });
            entities.Add(new FakeDataEntity()
            {
                Id = id++,
                Movie = "Sinderella",
                Province = "Quebec",
                Distributor = "Disney",
                PlayWeek = DateTime.Parse("2025-01-01"),
                IsActive = false
            });

            return entities;
        }
    }
}
