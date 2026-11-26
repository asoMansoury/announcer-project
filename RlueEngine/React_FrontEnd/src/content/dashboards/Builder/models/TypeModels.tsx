import { type ReactNode, type PropsWithChildren, type FC, ChangeEvent } from 'react';
import { SnackBarState } from 'src/components/SnackBar';

export interface BaseProps {
    handleSnackBar?(snackBar: SnackBarState): void,
}
export type StepsTabChangeProps = PropsWithChildren<
    {
        handleTabsChange(event: ChangeEvent<{}>, value: string): void,
        handleSnackBar(snackBar: SnackBarState): void
    }>;

export type Steps2TabChangeProps = PropsWithChildren<
    {
        handleTabsChange(event: ChangeEvent<{}>, value: string): void,
        handleSnackBar(snackBar: SnackBarState): void,
        ruleEntityDTo: RuleEntityProps
    }>;

export type RuleEntityProps = {
    ruleName: String,
    isInitialDataLoaded?: Boolean,
    entities?: SelectorModel[],
    propertyEntityTypes?: SelectorModel[],
    allFieldTypes?: SelectorModel[],
    conditions?: SelectorModel[],
    selectedEntityModel?: PropertyEntityModel
}

export interface ElementExtended extends JSX.Element {
    uniqueKey: string
}
export type QueryBuilderProps = {
    conditionStorage: ConditionComponentResult[],
    uiElements: JSX.Element[],
    rowElementNumber: number
}

export type ConditionComponentResult = {
    selectedProperty: SelectorModel,
    selectedOperator: SelectorModel,
    selectedCondtion: SelectorModel,
    value: any,
    id: number
}


export type PropertyEntityModel = {
    Entity: SelectorModel,
    propertyEntityTypes?: SelectorModel[]
}
export type SelectorModel = {
    value: string,
    label: string,
    originalItem?: any
}

export type ValidationElements = {
}

export type RuleEntityModel ={
    Id?:number,
    RuleName:String,
    IsActive?:boolean,
    ServiceName:string,
    CategoryService:string,
    EntityCode:string,
    EntityCategoryCode:string,
    Value?:any,
    RuleExpression?:string,
    Conditions:ConditionModel[]
}

export type ConditionModel ={
    Id:number,
    PropertyName:string,
    OperatorTypeCode:string,
    Value:string|number,
    ConditionCode:string,
    Conditions?:ConditionModel[]

}


export type ModalProps ={
    open:boolean,
    handleClose():void,
    modalTitle?:string
  }