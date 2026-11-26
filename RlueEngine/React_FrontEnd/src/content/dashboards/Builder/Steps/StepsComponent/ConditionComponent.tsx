import { IconButton, TextField } from "@mui/material";
import React, { ChangeEvent, FC, MouseEvent, MouseEventHandler, useEffect, useState } from 'react'
import SelectorComponent from "src/components/Selector";
import { BaseProps, ConditionComponentResult, SelectorModel } from "../../models/TypeModels";
import ApiService from "src/api";
import { GetOperatorsApi } from "src/content/dashboards/Constants/ApiConstants";
import ArrowDownwardIcon from '@mui/icons-material/ArrowDownward';
import DeleteForeverRounded from '@mui/icons-material/DeleteForeverRounded'

import { useRuleBuilderContext } from "../Store/RuleBuilderContext";
import { useQueryBuilderContext } from "../Store/QueryBuilderContext";

interface ConditionComponentProps extends BaseProps {

    onAddNewElement(rowNumber: number): void,
    rowElementNumber: number,
    onUpdateDataEvent(updatedData: ConditionComponentResult),
    onRemoveElement(rowNumber: number),
    onAddDataEvent(data: ConditionComponentResult);
}

type RequireFieldProps = {
    value: boolean,
    selectedOperator: boolean,
    selectedCondtion: boolean,
    selectedProperty: boolean
}

export function ConditionComponent({ handleSnackBar, onAddNewElement, onRemoveElement, onAddDataEvent, onUpdateDataEvent }: ConditionComponentProps) {
    const { selectedEntityModel, conditions, } = useRuleBuilderContext();
    const { onRemoveDataEvent, rowElementNumber, conditionStorage } = useQueryBuilderContext();
    const [isShowDelete, setIsShowDelete] = useState(false);
    const [isValidForm, setIsValidForm] = useState<RequireFieldProps>({
        selectedCondtion: false,
        selectedOperator: false,
        selectedProperty: false,
        value: false
    });
    const [outputData, setOutputData] = useState<ConditionComponentResult>({
        id: rowElementNumber,
        value: "",
        selectedCondtion: null,
        selectedOperator: null,
        selectedProperty: null
    });

    useEffect(() => {
        setOutputData({
            ...outputData,
            id: rowElementNumber
        })
    }, [])

    const [operatorTypes, setOperatorTypes] = useState<SelectorModel[]>([]);


    function entitySelectorHandler(event: ChangeEvent<HTMLTextAreaElement>, selectedItem: SelectorModel) {
        var updatedData = outputData;
        updatedData.selectedProperty = selectedItem;
        setOutputData({
            ...outputData,
            selectedProperty: selectedItem
        });
        onUpdateDataEvent(updatedData);


        ApiService.get(GetOperatorsApi + selectedItem.originalItem.fieldTypeCode).then((operators) => {
            var operatorTypes = operators.map((operator) => ({
                label: operator.name,
                value: operator.code
            }));
            setOperatorTypes(operatorTypes);

        }).catch((error) => {
            handleSnackBar({
                open: true,
                severity: 'warning',
                message: "Something Went Wrong, try again later!"
            })
        });
    }

    function operatorSelectorHandler(event: ChangeEvent<HTMLTextAreaElement>, selectedItem: SelectorModel) {
        var updatedData = outputData;
        updatedData.selectedOperator = selectedItem;
        setOutputData({
            ...outputData,
            selectedProperty: outputData.selectedProperty
        });
        onUpdateDataEvent(updatedData);
    }

    function conditionSelectorHandler(event: ChangeEvent<HTMLTextAreaElement>, selectedItem: SelectorModel) {
        var updatedData = outputData;
        updatedData.selectedCondtion = selectedItem;
        setOutputData({
            ...outputData,
            selectedProperty: outputData.selectedProperty
        });
        onUpdateDataEvent(updatedData);
        addingNewCondition();
    }

    function onValueChangeHandler(event: ChangeEvent<HTMLTextAreaElement>) {

        var updatedData = outputData;
        updatedData.value = event.target.value;
        setOutputData({
            ...outputData,
            value: event.target.value
        })
        onUpdateDataEvent(updatedData);
        if(outputData.selectedCondtion==null){
            var selectedItem = conditions[0];
            conditionSelectorHandler(event,selectedItem);
        }
    }

    function addingNewCondition() {
        setIsShowDelete(true);
        onAddNewElement(outputData.id);
        onAddDataEvent(outputData);
    }

    function handleRemoveCondition(event: MouseEvent<HTMLDivElement>) {
        onRemoveElement(outputData.id);
        onRemoveDataEvent(outputData);
    }

    return <>
        <div style={{ display: 'flex' }}>
            <SelectorComponent isRequired={true} isShowError={isValidForm.selectedProperty} selectorValues={selectedEntityModel.propertyEntityTypes} selectedValue={outputData.selectedProperty} onChangeHandler={entitySelectorHandler}></SelectorComponent>
            {outputData.selectedProperty && (<SelectorComponent isShowError={isValidForm.selectedOperator} isRequired={true} selectorValues={operatorTypes} selectedValue={outputData.selectedOperator} onChangeHandler={operatorSelectorHandler}></SelectorComponent>)}
            {outputData.selectedOperator && (<TextField required={true} error={isValidForm.value} onChange={onValueChangeHandler} placeholder='value'></TextField>)}
            {outputData.selectedOperator && (<SelectorComponent isDisabled={true} isRequired={false} selectorValues={conditions} selectedValue={outputData.selectedCondtion} onChangeHandler={conditionSelectorHandler}></SelectorComponent>)}
            <div style={{ display: 'flex' }}>
                {isShowDelete && (<div onClick={handleRemoveCondition} key={`remove-${rowElementNumber}`}>
                    <IconButton
                        aria-label="delete"
                        sx={{ margin: 2 }}
                        size="medium"
                    >
                        <DeleteForeverRounded color="error" fontSize="inherit" />
                    </IconButton>
                </div>)}
            </div>
        </div>
    </>
}

export default ConditionComponent;