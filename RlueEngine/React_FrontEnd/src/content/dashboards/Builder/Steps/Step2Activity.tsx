import {
  Grid,
  Typography,
  CardContent,
  Card,
  Box,
  Divider,
  Button,
  TextField,
  MenuItem
} from '@mui/material';
import { useState, ChangeEvent, useEffect } from 'react';
import EditTwoToneIcon from '@mui/icons-material/EditTwoTone';
import DoneTwoToneIcon from '@mui/icons-material/DoneTwoTone';
import Text from 'src/components/Text';
import Label from 'src/components/Label';
import Tooltip from '@mui/material/Tooltip';
import { SelectorModel, StepsTabChangeProps } from '../models/TypeModels';
import SelectorComponent from 'src/components/Selector';
import { GetPropertyPairsApi } from '../../Constants/ApiConstants';
import ApiService from 'src/api';
import { useRuleBuilderContext } from './Store/RuleBuilderContext';



function Step2Activity({ handleTabsChange, handleSnackBar }: StepsTabChangeProps) {

  const [validationForms, setValidationForm] = useState(true);
  const { entities, updateSelectedEntity, selectedEntityModel } = useRuleBuilderContext();
  useEffect(() => {
  }, [])


  function handleNextStep(event: ChangeEvent<{}>) {
    setValidationForm(true);
    if (selectedEntityModel == null) {
      handleSnackBar({
        message: "Fill Required Fields",
        open: true,
        severity: 'error'
      });
      setValidationForm(false);
      return;
    }

    const api = GetPropertyPairsApi + `&entityCode=${selectedEntityModel.Entity.value}`;
    ApiService.get(api).then((response) => {
      const propertyPairsData = response.map((property) => ({
        label: property.propertyName,
        value: property.propertyName,
        originalItem: property
      }));
      selectedEntityModel.propertyEntityTypes = propertyPairsData;
      updateSelectedEntity(selectedEntityModel);
      handleTabsChange(event, "Step3")
    }).catch(error => {

    });
  }

  function handleBackStep(event: ChangeEvent<{}>) {
    handleTabsChange(event, "Step1")
  }

  function entitySelectorHandler(event: ChangeEvent<HTMLTextAreaElement>,selectedItem:SelectorModel) {
    updateSelectedEntity({
      Entity: selectedItem
    });
    setValidationForm(true);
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
                Choosing Entity Step
              </Typography>
              <Typography variant="subtitle2">
                Now, its time to choose your entity for scanning it's searchable fields
              </Typography>
            </Box>
          </Box>
          <Divider />
          <CardContent sx={{ p: 4 }}>
            <SelectorComponent isShowError={!validationForms} isRequired={true} selectorValues={entities} selectedValue={selectedEntityModel?.Entity} onChangeHandler={entitySelectorHandler}></SelectorComponent>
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
              <Tooltip arrow title="Back" placement="top-start">
                <Button variant="text" onClick={handleBackStep}>
                  Back
                </Button>
              </Tooltip>
            </Box>
            <Box>
              <Tooltip arrow title="Next" placement="top-start">
                <Button variant="text" onClick={handleNextStep}>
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

export default Step2Activity;
