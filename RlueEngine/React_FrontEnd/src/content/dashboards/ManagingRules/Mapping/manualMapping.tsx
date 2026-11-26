import { RuleEntityModel } from "../../Builder/models/TypeModels";

export function mapToRuleEntityModel(data:any[]):RuleEntityModel[]{
    var result:RuleEntityModel[] = [];
    data.forEach((item,index)=>{
        result.push({
            CategoryService:item.categoryService,
            Conditions:item.conditions,
            EntityCategoryCode:item.entityCategoryCode,
            IsActive:item.isActive,
            RuleName:item.ruleName,
            ServiceName:item.serviceName,
            RuleExpression:item.ruleExpression,
            EntityCode:item.entityCode,
            Id:item.id
        })
    })
    return result;
}