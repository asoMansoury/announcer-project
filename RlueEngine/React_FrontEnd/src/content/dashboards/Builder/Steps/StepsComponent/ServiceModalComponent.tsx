import * as React from 'react';
import Button from '@mui/material/Button';
import { styled } from '@mui/material/styles';
import Dialog, { DialogProps } from '@mui/material/Dialog';
import DialogTitle from '@mui/material/DialogTitle';
import DialogContent from '@mui/material/DialogContent';
import DialogActions from '@mui/material/DialogActions';
import IconButton from '@mui/material/IconButton';
import CloseIcon from '@mui/icons-material/Close';
import Typography from '@mui/material/Typography';
import { ModalProps, PropertyEntityModel, SelectorModel } from '../../models/TypeModels';
import { useRuleBuilderContext } from '../Store/RuleBuilderContext';
import { useQueryBuilderContext } from '../Store/QueryBuilderContext';
import { Box, Card, CardContent, CardHeader, Divider, Grid, TextField } from '@mui/material';
import BuisinessServicesComponent from 'src/content/components/models/BuisinessServicesComponent';
import { SplittingArrays } from 'src/content/utilities/arrayUtility';
import Paper from '@mui/material/Paper';
import MappingToRuleEntityModel from '../../Mapper/ManualMapper';
import ApiService from 'src/api';
import { SavingDynamicQueryApi } from 'src/content/dashboards/Constants/ApiConstants';
import NumericField from '../../InputComponents/NumericField';
import { SnackBarState } from 'src/components/SnackBar';
import { BusinessException } from 'src/content/components/exceptions/BusinessException';
import { useNavigate } from 'react-router-dom';
const BootstrapDialog = styled(Dialog)(({ theme }) => ({
  '& .MuiDialogContent-root': {
    padding: theme.spacing(2),
  },
  '& .MuiDialogActions-root': {
    padding: theme.spacing(1),
  },
}));
const Item = styled(Paper)(({ theme }) => ({
  backgroundColor: theme.palette.mode === 'dark' ? '#1A2027' : '#fff',
  ...theme.typography.body2,
  padding: theme.spacing(1),
  textAlign: 'center',
  color: theme.palette.text.secondary,
}));


export type ServiceModalType = ModalProps & {
  handleTabsChange?(event: React.ChangeEvent<{}>, value: string): void,
  handleSnackBar?(snackBar: SnackBarState): void
}

function ServiceModalComponent({ handleClose, open, modalTitle,handleSnackBar,handleTabsChange }: ServiceModalType) {
  const navigate = useNavigate();

  const { ruleName, selectedEntityModel } = useRuleBuilderContext();
  const { conditionStorage,resetQueryBuilder } = useQueryBuilderContext();

  const [column, setColumn] = React.useState<number>(3);
  const [fullWidth, setFullWidth] = React.useState(true);
  const [maxWidth, setMaxWidth] = React.useState<DialogProps['maxWidth']>('lg');

  const [selectedService, setSelectedService] = React.useState<PropertyEntityModel>();
  const [fieldTypes, setFieldTypes] = React.useState<any[]>();
  const [data, setData] = React.useState<any>();
  React.useEffect(() => {
    if (open == true) {
    }
  }, [open]);

  function onSelectedServiceHandler(selectedBuisiness: PropertyEntityModel) {
    setSelectedService(selectedBuisiness);
    var obj = {};
    selectedBuisiness.propertyEntityTypes.map((item) => {
      obj[item.label] = "";
    })
    setData(obj);

    var splittedArray = SplittingArrays(selectedBuisiness.propertyEntityTypes, column);
    setFieldTypes(splittedArray);
  }

  function onNumericInputChange(event: React.ChangeEvent<HTMLTextAreaElement>, value: number) {
    var obj = { ...data };
    obj[event.target.id] = value;
    setData(obj);
  }

  function onTextInputChange(event: React.ChangeEvent<HTMLTextAreaElement>) {
    var obj = { ...data };
    obj[event.target.id] = event.target.value;
    setData(obj);
  }



  async function handleSaveRule(event: React.ChangeEvent<{}>) {

    var mappedData = MappingToRuleEntityModel(ruleName, selectedEntityModel, conditionStorage,selectedService, data);
    ApiService.post(SavingDynamicQueryApi, mappedData).then((result) => {
      handleClose();
      resetQueryBuilder();
      handleSnackBar({
        open: true,
        message: "Rule has been saved successfully!",
        severity: 'success'
      });
      const timer = setTimeout(() => {

        navigate('/dashboards/manageRules');
      }, 1500);

    }).catch((error) => {

      if (error instanceof BusinessException) {
        // Handle BusinessException
        handleClose();
        handleSnackBar({
          open:true,
          message:error.message,
          severity:'error'
        });
      } else {
        // Handle other types of exceptions
        console.error("An error occurred:", error);
      }
    });

  }

  return (
    <React.Fragment>
      <BootstrapDialog
        fullWidth={fullWidth}
        maxWidth={maxWidth}
        onClose={handleClose}
        aria-labelledby="customized-dialog-title"
        open={open}
      >
        <DialogTitle sx={{ m: 0, p: 2 }} id="customized-dialog-title">
          {modalTitle}
        </DialogTitle>
        <IconButton
          aria-label="close"
          onClick={handleClose}
          sx={{
            position: 'absolute',
            right: 8,
            top: 8,
            color: (theme) => theme.palette.grey[500],
          }}
        >
          <CloseIcon />
        </IconButton>
        <DialogContent dividers>
          <Card>
            <CardHeader title="Which Service being triggered?" />
            <Divider />
            <CardContent sx={{ p: 4 }}>
              <Grid container spacing={2}>
                <Grid item sm={12}>
                  <BuisinessServicesComponent onSelectedServiceHandler={onSelectedServiceHandler}></BuisinessServicesComponent>
                </Grid>
              </Grid>
              {
                fieldTypes != undefined && fieldTypes.map((item, index) => {
                  return <Grid key={index} container spacing={2}>
                    {
                      item.map((child: SelectorModel, index2) => {
                        return <Grid key={index2} item sm={column} >
                          {child.originalItem.propertyType === "String" && <TextField style={{ padding: 2 }} id={child.label} label={child.label} onChange={onTextInputChange} value={data[child.label]} variant="outlined" />}
                          {child.originalItem.propertyType === "Int32" && <NumericField id={child.label} label={child.label} onTextInputChange={onNumericInputChange} value={data[child.label]} />}
                        </Grid>
                      })
                    }
                  </Grid>
                })
              }

            </CardContent>
            <Divider />
          </Card>
        </DialogContent>
        <DialogActions>
          <Button autoFocus onClick={handleSaveRule}>
            Save changes
          </Button>
        </DialogActions>
      </BootstrapDialog>
    </React.Fragment>
  );
}

export default ServiceModalComponent;