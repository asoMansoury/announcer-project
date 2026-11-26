import { ReactNode, createContext, useContext, useReducer } from "react";
import { ConditionComponentResult, QueryBuilderProps } from "../../models/TypeModels";

const initialState: QueryBuilderProps = {
    conditionStorage: [],
    uiElements: [],
    rowElementNumber: 0
}

type QueryBuilderContextValue = QueryBuilderProps & {
    onAddDataEvent(newElement: ConditionComponentResult),
    onRemoveDataEvent(element: ConditionComponentResult),
    onUpdateDataEvent(element: ConditionComponentResult),
    onAddUIElementEvent(element: JSX.Element),
    onRemoveUIElementEvent(rowNumber: number),
    resetQueryBuilder()
}

const QueryBuilderContext = createContext<QueryBuilderContextValue | null>(null);

export function useQueryBuilderContext() {
    const builderContext = useContext(QueryBuilderContext);
    if (builderContext == null)
        throw new Error("RuleBuilderContext is null - that should not be the case!");
    return builderContext;
}

type InsertUIElementAction = {
    type: "INSERT_UI_ELEMENT",
    payload: JSX.Element
}

type REMOVEUIElementAction = {
    type: 'REMOVE_UI_ELEMENT',
    payload: number
}


type ResetStateAction = {
    type: 'RESET_STATE'
}


type InsertQueryBuilderAction = {
    type: "INSERT_NEW_QUERY",
    payload: ConditionComponentResult
}

type UpdateQueryBuilderAction = {
    type: "Update_NEW_QUERY",
    payload: ConditionComponentResult
}

type RemoveQueryBuilderAction = {
    type: "REMOVE_NEW_QUERY",
    payload: ConditionComponentResult
}
type Action = InsertQueryBuilderAction | UpdateQueryBuilderAction | RemoveQueryBuilderAction | InsertUIElementAction | REMOVEUIElementAction | ResetStateAction;

function queryBuilderReducerFunc(state: QueryBuilderProps, action: Action): QueryBuilderProps {
    if (action.type == 'INSERT_NEW_QUERY') {
        action.payload.id = action.payload.id - 1;
        var findIndex = state.conditionStorage.findIndex((item) => item.id === action.payload.id);
        if(findIndex==-1)
            state.conditionStorage.push(action.payload);
        return {
            ...state
        }
    }
    if (action.type == 'Update_NEW_QUERY') {
        var selectedData = state.conditionStorage.filter((item) => item.id === action.payload.id - 1)[0];
        if (selectedData != null) {
            var tmpData = [...state.conditionStorage.filter((item) => item.id !== action.payload.id - 1)];
            action.payload.id = selectedData.id;
            tmpData.push(action.payload);
            return {
                ...state,
                conditionStorage: tmpData
            }
        } else {
            return {
                ...state
            }
        }
    }
    if (action.type == 'REMOVE_NEW_QUERY') {
        var tmpSelectedData = [...state.conditionStorage.filter((condition) => condition.id !== action.payload.id - 1)];
        return {
            ...state,
            conditionStorage: tmpSelectedData
        }
    }
    if (action.type === 'INSERT_UI_ELEMENT') {
        var updatedUIElements = [...state.uiElements]; // Create a new array
        var isExisted = updatedUIElements.filter((uiElement) => uiElement.key === action.payload.key);
        if (isExisted.length == 0) {
            var rowNumberProp = state.rowElementNumber + 1;
            updatedUIElements.push(action.payload);
            return {
                ...state,
                uiElements: updatedUIElements,
                rowElementNumber: rowNumberProp
            }
        } else {
            return {
                ...state
            }
        }
    }
    if (action.type === 'REMOVE_UI_ELEMENT') {
        var remainElements: JSX.Element[] = []; // Create a new array
        var foundedUIElements = state.uiElements.filter((uiItem) => uiItem.key !== (action.payload - 1).toString());
        foundedUIElements.filter((uiItem) => uiItem.key !== action.payload).map((elementItem) => {
            remainElements.push(elementItem)
        });
        return {
            ...state,
            uiElements: remainElements,
            rowElementNumber: state.rowElementNumber
        }
    }
    if (action.type === 'RESET_STATE') {
        state.uiElements = [];
        state.rowElementNumber = 0;
        state.conditionStorage = [];
        return state;
    }
    return state;
}



type queryBuilderProviderProps = {
    children: ReactNode
}

export default function QueryBuilderContextProvider({ children }: queryBuilderProviderProps) {
    const [queryInitialState, dispatch] = useReducer(queryBuilderReducerFunc, initialState);
    const ctx: QueryBuilderContextValue = {
        conditionStorage: queryInitialState.conditionStorage,
        uiElements: queryInitialState.uiElements,
        rowElementNumber: queryInitialState.rowElementNumber,
        onRemoveDataEvent(element) {
            dispatch({
                type: 'REMOVE_NEW_QUERY',
                payload: element
            })
        },
        onAddDataEvent(newElement) {
            dispatch({
                type: 'INSERT_NEW_QUERY',
                payload: newElement
            })
        },
        onUpdateDataEvent(element) {
            dispatch({
                type: 'Update_NEW_QUERY',
                payload: element
            })
        },
        onAddUIElementEvent(element) {
            dispatch({
                type: 'INSERT_UI_ELEMENT',
                payload: element
            })
        },
        onRemoveUIElementEvent(element) {
            dispatch({
                type: 'REMOVE_UI_ELEMENT',
                payload: element
            })
        },
        resetQueryBuilder() {
            dispatch({
                type: 'RESET_STATE'
            })
        },
    }

    return <QueryBuilderContext.Provider value={ctx}>
        {children}
    </QueryBuilderContext.Provider>
}