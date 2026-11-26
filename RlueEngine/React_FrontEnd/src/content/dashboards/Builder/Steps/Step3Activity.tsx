import {
  Grid,
  Typography,
  CardContent,
  CardActionArea,
  Card,
  Box,
  Divider,
  Button,
  CardHeader
} from '@mui/material';
import { useState, ChangeEvent, useEffect } from 'react';
import Tooltip from '@mui/material/Tooltip';
import { ConditionComponentResult, ConditionModel, StepsTabChangeProps } from '../models/TypeModels';

import ConditionComponent from './StepsComponent/ConditionComponent';
import { useRuleBuilderContext } from './Store/RuleBuilderContext';
import { useQueryBuilderContext } from './Store/QueryBuilderContext';
import MappingToRuleEntityModel from '../Mapper/ManualMapper';
import ApiService from 'src/api';
import { GenericDynamicQueryApi, SavingDynamicQueryApi } from '../../Constants/ApiConstants';
import FlexibleTableComponent from 'src/components/Tables';
import BuisinessServicesComponent from 'src/content/components/models/BuisinessServicesComponent';
import ServiceModalComponent from './StepsComponent/ServiceModalComponent';



function Step3Activity({ handleTabsChange, handleSnackBar }: StepsTabChangeProps) {
  const { resetQueryBuilder, onAddUIElementEvent, onRemoveUIElementEvent, uiElements, rowElementNumber, onAddDataEvent, onUpdateDataEvent, conditionStorage } = useQueryBuilderContext();
  const { ruleName, selectedEntityModel } = useRuleBuilderContext();
  const [results, setResults] = useState<any[]>([]);
  const [open, setOpen] = useState(false);
  useEffect(() => {
    resetQueryBuilder();
    addNewElement(rowElementNumber);
  }, []);

  function addNewElement(rowNumber: number) {
    var firstElement = <ConditionComponent rowElementNumber={rowElementNumber}
      onRemoveElement={onRemoveElement}
      onAddDataEvent={onAddDataEventHandler}
      onAddNewElement={addNewElement}
      onUpdateDataEvent={onUpdateData}
      key={rowNumber}
      handleSnackBar={handleSnackBar}
    ></ConditionComponent>
    onAddUIElementEvent(firstElement);
  }

  function onAddDataEventHandler(newData: ConditionComponentResult) {
    onAddDataEvent(newData);
  }


  function onRemoveElement(rowNumber: number) {
    onRemoveUIElementEvent(rowNumber);
  }

  function handleShowingResult() {
    if (conditionStorage.length > 0) {
      var data = MappingToRuleEntityModel(ruleName, selectedEntityModel, conditionStorage,null,null);
      ApiService.post(GenericDynamicQueryApi, data).then((result) => {
        setResults(result);
      }).catch((reason) => {
        console.log(reason);
      });
    }
  }


  async function handleSaveRule(event: ChangeEvent<{}>) {
    await handleShowingResult();
    setOpen(true);
    return;
  }

  
  const handleClose = () => {
    setOpen(false);
  };

  function handleBackStep(event: ChangeEvent<{}>) {
    resetQueryBuilder();
    handleTabsChange(event, "Step2")
  }

  function onUpdateData(updatedData: ConditionComponentResult) {
    onUpdateDataEvent(updatedData);
  }


  return (
    <Grid container spacing={3}>
      <Grid item xs={12}>
        <Card>
          <CardHeader title="Define Your Conditions" />
          <Divider />
          <CardContent sx={{ p: 4 }}>
            <Box
              component="form"
              sx={{
                '& .MuiTextField-root': { m: 1, width: '25ch' }
              }}
              noValidate
              autoComplete="off"
            >
              <div>
                {
                  uiElements.map((element) => (
                    element
                  ))
                }
              </div>
              <Divider />
            </Box>
            <Box>
              <Tooltip arrow title="Next" placement="top-start">
                <span>
                  <Button disabled={conditionStorage.length <= 0} variant="text" onClick={handleShowingResult}>
                    Execute Query
                  </Button>
                </span>
              </Tooltip>
            </Box>
          </CardContent>
          <Divider />
          <CardActionArea sx={{ p: 4 }}>
            {results.length > 0 && <FlexibleTableComponent rows={results}></FlexibleTableComponent>}
          </CardActionArea>

          <Divider />

        </Card>
      </Grid>
      <Grid item xs={12}>
        <Card>
          <Box
            p={3}
            display="flex"
            alignItems="center"
            justifyContent="space-between"
          >
            <Box>
              <ServiceModalComponent handleSnackBar={handleSnackBar} handleTabsChange={handleTabsChange} handleClose={handleClose} open={open} modalTitle='Service Modal'></ServiceModalComponent>
              <Tooltip arrow title="Back" placement="top-start">

                <Button variant="text" onClick={handleBackStep}>
                  Back
                </Button>
              </Tooltip>
            </Box>
            <Box>

              <Tooltip arrow title="Save" placement="top-start">
                <span>
                  <Button disabled={conditionStorage.length <= 0} variant="text" onClick={handleSaveRule}>
                    Next
                  </Button>
                </span>
              </Tooltip>
            </Box>
          </Box>
        </Card>
      </Grid>
    </Grid>
  );
}

export default Step3Activity;
