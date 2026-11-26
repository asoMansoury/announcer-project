import {
  Grid,
  Typography,
  CardContent,
  Card,
  Box,
  Divider,
  Button
} from '@mui/material';
import { ChangeEvent, useState, useEffect } from 'react';
import TextField from '@mui/material/TextField';
import { RuleEntityProps, SelectorModel, StepsTabChangeProps } from '../models/TypeModels';
import Tooltip from '@mui/material/Tooltip';
import { useRef } from "react";
import ApiService from 'src/api';
import { GetAllCondition, GetAllFieldTypes, GetAllScannableEntitiesApi } from '../../Constants/ApiConstants';
import { useRuleBuilderContext } from './Store/RuleBuilderContext';
import { useQueryBuilderContext } from './Store/QueryBuilderContext';


function Step1Activity({ children, handleTabsChange, handleSnackBar }: StepsTabChangeProps) {
  const ruleNameRef = useRef<HTMLInputElement>(null);
  const [isValidForm, setIsValidForm] = useState(true);

  const { updateRuleName, updateEntities, ruleName, isInitialDataLoaded, UpdateCondtionData, UpdateAllFieldsTypesData } = useRuleBuilderContext();


  function CallAllFieldTypes() {
    return ApiService.get(GetAllFieldTypes).then((response) => {
      var fieldTypesResult = response.map((item) => ({
        label: item.fieldType,
        value: item.fieldTypeCode
      }));
      return fieldTypesResult;
    });
  }

  function CallAllConditions() {
    return ApiService.get(GetAllCondition).then(response => {
      const conditions = response.map(item => ({
        label: item.name,
        value: item.code
      }));

      return conditions;
    });
  }



  useEffect(() => {
    if (isInitialDataLoaded == false) {
      Promise.all([CallAllFieldTypes(), CallAllConditions()]).then(
        ([fieldTypesResult, conditions]) => {
          UpdateCondtionData(conditions);
          UpdateAllFieldsTypesData(fieldTypesResult)
        }
      )
    }
  }, [])
  useEffect(() => {
    handleSnackBar({
      message: "Fill Required Fields",
      open: !isValidForm,
      severity: 'error'
    });
  }, [isValidForm])


  function handleRuleName(event: ChangeEvent<HTMLInputElement>) {
    const ruleVal = event.target.value;
    updateRuleName(ruleVal);
    if (ruleVal == null)
      setIsValidForm(false);
    else
      setIsValidForm(true);
  }


  function hanleNextStep(event: ChangeEvent<{}>) {
    if (ruleName == "" || ruleName === null) {
      setIsValidForm(false);
      return;
    }


    handleSnackBar({
      message: 'Checking, please wait!',
      open: true,
      severity: 'info'
    });
    ApiService.get(GetAllScannableEntitiesApi).then((response) => {
      const data: SelectorModel[] = [];
      response.map((item) => {
        data.push({
          value: item.entityCode,
          label: item.name
        })
      });

      updateRuleName(ruleName);
      updateEntities(data);
      handleTabsChange(event, "Step2");
    }).catch((error) => {
      handleSnackBar({
        message: "Something went wrong on the server side, please try later",
        open: true,
        severity: 'error'
      });
    })
  }

  return (
    <Grid container spacing={3}>
      <Grid item xs={12}>
        <Card>
          <Box
            p={3}
            display="flex"
            alignItems="center"
            justifyContent="space-between"
          >
            <Box>
              <Typography variant="h4" gutterBottom>
                Entering Rule Name Step
              </Typography>
              <Typography variant="subtitle2">
                For starting you should enter a name for the rule you want to build
              </Typography>
            </Box>
          </Box>
          <Divider />
          <CardContent sx={{ p: 4 }}>
            <TextField
              error={!isValidForm}
              required
              id="outlined-search"
              label="Rule Name"
              type="search"
              defaultValue={ruleName}
              ref={ruleNameRef}
              onChange={handleRuleName}
            />
          </CardContent>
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
              <Tooltip arrow title="Next" placement="top-start">
                <Button variant="text" onClick={hanleNextStep}>
                  Next
                </Button>
              </Tooltip>
            </Box>
          </Box>
        </Card>
      </Grid>
    </Grid>
  );
}

export default Step1Activity;
