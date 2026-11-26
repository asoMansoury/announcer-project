
import { type ReactNode, type PropsWithChildren, type FC, ChangeEvent, useEffect, useState } from 'react';
import { TextField } from '@mui/material';
import MenuItem from '@mui/material/MenuItem';
import { SelectorModel } from 'src/content/dashboards/Builder/models/TypeModels';


interface SelectorProps {
  selectorValues: SelectorModel[];
  selectedValue?: SelectorModel,
  isRequired?:boolean,
  isShowError?:boolean,
  isDisabled?:boolean,
  onChangeHandler: (event: ChangeEvent<HTMLTextAreaElement>,selectedItem:SelectorModel) => void
}



const SelectorComponent: FC<SelectorProps> = ({ selectorValues, selectedValue,isRequired=false,isShowError=false,isDisabled=false, onChangeHandler }) => {
  const [selectorData, SetSelectors] = useState<SelectorModel[]>([]);
  const [defaultVal, setDefaultVal] = useState<string>("");

  useEffect(() => {
    if (selectorValues != null || selectorValues != undefined)
      SetSelectors(selectorValues);

  }, [selectorValues]);

  useEffect(()=>{
    if (selectedValue != null || selectedValue != undefined)
      setDefaultVal(selectedValue.value)
  },[selectedValue])

  function entitySelectorHandler(event: ChangeEvent<HTMLTextAreaElement>) {
    var selectedItem = selectorData.filter((item)=> item.value===event.target.value)[0];
    onChangeHandler(event,selectedItem);
  }

  return (<TextField
    disabled={isDisabled}
    error={isShowError}
    id="outlined-entity-selector"
    required={isRequired}
    select
    label="Select"
    value={defaultVal}
    onChange={entitySelectorHandler}
    helperText="Please select your item"
  >
    {selectorData?.map((option) => (
      <MenuItem key={option?.value} value={option?.value}>
        {option?.label}
      </MenuItem>
    ))}
  </TextField>
  )
}

export default SelectorComponent;