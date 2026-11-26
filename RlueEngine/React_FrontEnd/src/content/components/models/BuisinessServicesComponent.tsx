import { ChangeEvent, useEffect, useState } from "react";
import SelectorComponent from "src/components/Selector";
import { PropertyEntityModel, SelectorModel } from "../../dashboards/Builder/models/TypeModels";
import ApiService from "src/api";
import { GetBusinessServicesApi } from "../../dashboards/Constants/ApiConstants";

export interface BusinessService {
  onSelectedServiceHandler(selectedBuisiness: PropertyEntityModel): void
}
function BuisinessServicesComponent({ onSelectedServiceHandler }: BusinessService) {
  const [buisinessSelector, setBuisnessSelector] = useState<PropertyEntityModel>(null);

  function CallAllBuisiness() {
    return ApiService.get(GetBusinessServicesApi).then((response) => {
      var fieldTypesResult = response.map((item) => ({
        label: item.serviceName,
        value: item.categoryService + item.serviceName,
        originalItem: item
      }));
      return fieldTypesResult;
    });
  }
  useEffect(() => {
    Promise.all([CallAllBuisiness()]).then(
      ([buisiness]) => {
        setBuisnessSelector({
          ...buisinessSelector,
          propertyEntityTypes: buisiness
        });
      }
    )
  }, []);

  function onServicesHandler(event: ChangeEvent<HTMLTextAreaElement>, selectedItem: SelectorModel) {
    var tmpSelectedBusiines:PropertyEntityModel={
      Entity:selectedItem,
      propertyEntityTypes:[]
    };
    selectedItem.originalItem!.inputParams.map((param) => {
      tmpSelectedBusiines.propertyEntityTypes.push({
        label: param.propertyName,
        value: param.propertyName,
        originalItem: param
      })
    });
    onSelectedServiceHandler(tmpSelectedBusiines);

    setBuisnessSelector({
      ...buisinessSelector,
      Entity: selectedItem
    });
  }

  return <>
    {buisinessSelector != null && <SelectorComponent selectedValue={buisinessSelector.Entity} selectorValues={buisinessSelector.propertyEntityTypes} onChangeHandler={onServicesHandler}></SelectorComponent>}
  </>
}

export default BuisinessServicesComponent;