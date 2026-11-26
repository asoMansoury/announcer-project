import { GetCategoryService, GetDefaultServiceName, GetDetaulsAssemblyPath } from "../../Constants/ApiConstants";
import { ConditionComponentResult, ConditionModel, PropertyEntityModel, RuleEntityModel } from "../models/TypeModels";

export default function MappingToRuleEntityModel(ruleName: String, selectedEntity: PropertyEntityModel, conditions: ConditionComponentResult[],selectedAction: PropertyEntityModel,objectValue:any=null): RuleEntityModel {
    if (conditions.length > 0)
        conditions.sort((a, b) => a.id - b.id);
    var result: RuleEntityModel = {
        RuleName: ruleName,
        EntityCode: selectedEntity.Entity.value,
        EntityCategoryCode: GetDetaulsAssemblyPath,
        ServiceName:selectedAction!=null? selectedAction.Entity.label:GetDefaultServiceName,
        CategoryService: GetCategoryService,
        Conditions: MappingConditionResultArrayToConditionModel([...conditions]),
        Value: objectValue,
    };

    return result;
}

function MappingConditionResultArrayToConditionModel(conditions: ConditionComponentResult[]): ConditionModel[] {
    if (conditions.length <= 0)
        return [];
    var result: ConditionModel[] = [];
    var parentElement = MappingConditionResultToConditionModel(1, conditions.shift());
    parentElement.Conditions = MappingConditionResultArrayToConditionModelChilds(conditions);
    result.push(parentElement);
    return result;
}

function MappingConditionResultArrayToConditionModelChilds(conditions: ConditionComponentResult[]): ConditionModel[] {
    var result: ConditionModel[] = [];
    let number: number = 2;
    conditions.map((item) => {
        var mappedObject = MappingConditionResultToConditionModel(number++, item);
        mappedObject.Conditions = [];
        result.push(mappedObject);
    });
    return result;
}



function MappingConditionResultToConditionModel(Id: number, condition: ConditionComponentResult): ConditionModel {
    var result: ConditionModel = {
        ConditionCode: condition.selectedCondtion.label,
        OperatorTypeCode: condition.selectedOperator.value,
        Value: condition.value,
        Id: Id,
        PropertyName: condition.selectedProperty.value
    }
    return result;
}
