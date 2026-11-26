import { TextField } from "@mui/material"
import React from "react"

export type InputButtnProps = {
    onTextInputChange(event: React.ChangeEvent<HTMLTextAreaElement>, value: number): void,
    children?: React.ReactNode,
    id?: string,
    label: string,
    value?: string

}

function NumericField({ onTextInputChange, children, id, label, value }: InputButtnProps) {

    function onTextInputChangeHandler(event: React.ChangeEvent<HTMLTextAreaElement>) {
        if (!isNaN(Number(event.target.value))) {
            onTextInputChange(event, Number(event.target.value));
        }
    }
    
    return <TextField  style={{ padding: 2 }} id={id} label={label} onChange={onTextInputChangeHandler} value={value} variant="outlined" />
}


export default NumericField