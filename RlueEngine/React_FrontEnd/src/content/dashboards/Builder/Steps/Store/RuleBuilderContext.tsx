import { ReactNode, createContext, useContext, useReducer } from "react";
import { PropertyEntityModel, RuleEntityProps, SelectorModel } from "../../models/TypeModels";
import ApiService from "src/api";
import { GetAllCondition, GetAllFieldTypes } from "src/content/dashboards/Constants/ApiConstants";

const initialState: RuleEntityProps = {
    ruleName: "",
    isInitialDataLoaded: false,
    entities: [],
    allFieldTypes: [],
    conditions: [],
    propertyEntityTypes: []
}

type RuleBuilderContextValue = RuleEntityProps & {
    updateRuleName: (ruleName: String) => void,
    updateEntities: (entities: SelectorModel[]) => void,
    updateSelectedEntity: (selectedEntity: PropertyEntityModel) => void,
    loadingInitialData: () => void,
    UpdateCondtionData: (conditions: SelectorModel[]) => void,
    UpdateAllFieldsTypesData: (typeFields: SelectorModel[]) => void,
}
const RuleBuilderContext = createContext<RuleBuilderContextValue | null>(null);


export function useRuleBuilderContext() {
    const ruleBuilderContext = useContext(RuleBuilderContext);
    if (ruleBuilderContext == null)
        throw new Error("RuleBuilderContext is null - that should not be the case!");
    return ruleBuilderContext;
}

type UpdateRuleNameAction = {
    type: 'UPDATE_RULE_NAME',
    payload: String
}


type UpdateEntitiesAction = {
    type: 'UPDATE_ENTITIES_ACTION',
    payload: SelectorModel[]
}

type UpdateSelectedEntityAction = {
    type: 'SELECTED_ENTITY_ACTION',
    payload: PropertyEntityModel
}

type LoadinInitialDataAction = {
    type: 'LOADING_INITIAL_DATA_ACTION'
}


type LoadinConditionDataAction = {
    type: 'LOADING_CONDITION_ACTION',
    payload: SelectorModel[]
}
type LoadinFieldsDataAction = {
    type: 'LOADING_FIELD_TYPES_ACTION',
    payload: SelectorModel[]
}


type Action = UpdateRuleNameAction | UpdateEntitiesAction | UpdateSelectedEntityAction | LoadinInitialDataAction | LoadinConditionDataAction | LoadinFieldsDataAction;


type RuleBuilderContextProviderProp = {
    children: ReactNode
}


function CallAllFieldTypes() {
    return ApiService.get(GetAllFieldTypes)
        .then((response) => {
            const fieldTypesResult = response.map((item) => ({
                label: item.fieldType,
                value: item.fieldTypeCode
            }));

            return fieldTypesResult;
        })
        .catch((error) => {
            console.error(error);
            // Handle the error appropriately
            // For example, you could return an empty array as a fallback:
            return [];
        });
}

function CallAllConditions() {
    return ApiService.get(GetAllCondition)
        .then(response => {
            const conditions = response.map(item => ({
                label: item.name,
                value: item.code
            }));

            return conditions;
        })
        .catch(error => {
            console.error(error);
            // Handle the error appropriately
            // For example, you could return an empty array as a fallback:
            return [];
        });
}

function ruleBuilderReducerFunc(state: RuleEntityProps, action: Action): RuleEntityProps {
    if (action.type == 'UPDATE_RULE_NAME')
        return {
            ...state,
            ruleName: action.payload
        }
    if (action.type === 'UPDATE_ENTITIES_ACTION') {
        return {
            ...state,
            entities: action.payload
        }
    }
    if (action.type === 'SELECTED_ENTITY_ACTION') {
        return {
            ...state,

            selectedEntityModel: action.payload
        }
    }
    if (action.type === 'LOADING_CONDITION_ACTION') {
        return {
            ...state,
            isInitialDataLoaded: true,
            conditions: action.payload
        }
    } if (action.type === 'LOADING_FIELD_TYPES_ACTION') {
        return {
            ...state,
            isInitialDataLoaded: true,
            allFieldTypes: action.payload
        }
    }
    if (action.type === 'LOADING_INITIAL_DATA_ACTION') {
        if (state.isInitialDataLoaded == false) {
            var data = Promise.all([CallAllFieldTypes(), CallAllConditions()]).then(
                ([fieldTypesResult, conditions]) => {
                    return {
                        ...state,
                        conditions: conditions,
                        allFieldTypes: fieldTypesResult,
                        isInitialDataLoaded: true
                    }
                }
            ).then((updatedState) => {
                return {
                    state: updatedState
                }
            })

            return {
                ...state,
                isInitialDataLoaded: true,
            }
        }
        return {
            ...state,
        }
    }
    return state;
}

export default function RuleBuilderContextProvider({ children }: RuleBuilderContextProviderProp) {
    const [ruleEntityState, dispatch] = useReducer(ruleBuilderReducerFunc, initialState);
    const ctx: RuleBuilderContextValue = {
        ruleName: ruleEntityState.ruleName,
        entities: ruleEntityState.entities,
        allFieldTypes: ruleEntityState.allFieldTypes,
        conditions: ruleEntityState.conditions,
        selectedEntityModel: ruleEntityState.selectedEntityModel,
        propertyEntityTypes: ruleEntityState.propertyEntityTypes,
        isInitialDataLoaded: ruleEntityState.isInitialDataLoaded,

        updateRuleName(ruleName: String) {
            dispatch({ type: 'UPDATE_RULE_NAME', payload: ruleName })
        },
        updateEntities(entities) {
            dispatch({ type: 'UPDATE_ENTITIES_ACTION', payload: entities });
        },
        updateSelectedEntity(selectedEntity) {
            dispatch({ type: 'SELECTED_ENTITY_ACTION', payload: selectedEntity })
        },
        loadingInitialData() {
            dispatch({ type: 'LOADING_INITIAL_DATA_ACTION' })
        },
        UpdateAllFieldsTypesData(typeFields: SelectorModel[]) {
            dispatch({ type: 'LOADING_FIELD_TYPES_ACTION', payload: typeFields });
        },
        UpdateCondtionData(conditions: SelectorModel[]) {
            dispatch({ type: 'LOADING_CONDITION_ACTION', payload: conditions });
        },
    }
    return <RuleBuilderContext.Provider value={ctx}>
        {children}
    </RuleBuilderContext.Provider>
}