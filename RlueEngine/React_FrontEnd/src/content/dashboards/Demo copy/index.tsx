import { Helmet } from 'react-helmet-async';
import PageTitleWrapper from 'src/components/PageTitleWrapper';
import { Box, Button, Card, CardActionArea, CardContent, Container, Divider, Grid, TextField, Tooltip, Typography } from '@mui/material';
import Footer from 'src/components/Footer';
import Text from 'src/components/Text';
import Label from 'src/components/Label';
import PageHeader from './PageHeader';
import { ChangeEvent, MouseEvent, useEffect, useState } from 'react';
import ApiService from 'src/api';
import {  ExecuteMethodByRuleEntityIDApi, GenericDynamicQueryApi, GetAllRulesApi, GetDistinctMovieApi, GetDistinctProvinceApi, GetPropertyPairsApi, TaxCalculateApi } from '../Constants/ApiConstants';
import { PropertyEntityModel, SelectorModel } from '../Builder/models/TypeModels';
import SelectorComponent from 'src/components/Selector';
import PaymentComponent, { PaymentProps } from './Component/PaymentComponent';
import FlexibleTableComponent from 'src/components/Tables';
import ModalFlexibleTable from 'src/components/Tables/ModalFlexibleTable';

interface TaxlCalcModelRequest {
  MovieCode: string;
  ProvinceCode: string;
  Value: number;
  TaxValue: number;
}
function Demo() {
  const [value, setValue] = useState<number>(0);
  const [isClick, setIsClick] = useState<boolean>(false);
  const [results, setResults] = useState<any[]>([]);
  const [rulesSelector, setRules] = useState<PropertyEntityModel>({
    propertyEntityTypes: [],
    Entity: {
      label: "",
      value: ""
    }
  });
  const [open, setOpen] = useState(false);

  const handleClose = () => {
    setOpen(false);
  };

  const [paymentProps, setPaymentProps] = useState<PaymentProps>({
    CineplexPayment: 0,
    DistributerPayment: 0
  });

  function CallRules() {
    ApiService.get(GetAllRulesApi).then((response) => {
      var tmpRules: SelectorModel[] = [];
      tmpRules = response.map((rule) => {
        var model: SelectorModel = {
          label: rule.ruleName,
          value: rule.id,
          originalItem: rule
        }
        return model;
      })
      setRules({
        ...rulesSelector,
        propertyEntityTypes: tmpRules
      })
    });
  }

  useEffect(() => {
    CallRules();

  }, []);

  function handleRuleSelector(event: ChangeEvent<HTMLTextAreaElement>, selectedItem: SelectorModel) {
    setRules({
      ...rulesSelector,
      Entity: selectedItem
    })
  }

  function handleValueOnchange(event: ChangeEvent<HTMLTextAreaElement>) {
    if (!isNaN(Number(event.target.value))) {
      setValue(Number(event.target.value));
      if (Number(event.target.value) <= 0)
        setIsClick(false);
    }
  }

  function handleShowingResult() {
    ApiService.post(GenericDynamicQueryApi, rulesSelector.Entity.originalItem).then((result) => {
      setResults(result);
      setOpen(true);
    }).catch((reason) => {
      console.log(reason);
    });
  }

  function handleCalculateBtn(event: MouseEvent<HTMLButtonElement>) {
    // rulesSelector.Entity.originalItem
    rulesSelector.Entity.originalItem.value = {
      RefundAmound:value
    }
    ApiService.post(ExecuteMethodByRuleEntityIDApi, rulesSelector.Entity.originalItem).then((result) => {
      setPaymentProps({
        DistributerPayment: result.distributerTax,
        CineplexPayment: result.cineplexTax
      });
      setIsClick(true);
    });
  }

  return (
    <>
      <Helmet>
        <title>This page only is for demo</title>
      </Helmet>
      <PageTitleWrapper>
        <PageHeader />
      </PageTitleWrapper>
      <Container maxWidth="lg">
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
                    Search
                  </Typography>
                  <Typography variant="subtitle2">
                    Just do search & then run tax function to see results.
                  </Typography>
                </Box>
              </Box>

              <Divider />
              <CardContent sx={{ p: 4 }}>
                <Typography variant="subtitle2">
                  <Grid container spacing={0}>
                    <Grid pt={4} item xs={12} sm={3} md={2} textAlign={{ sm: 'left' }}>
                      <Box pr={3} pb={2}>
                        Select Rule:
                      </Box>
                    </Grid>
                    <Grid pt={2} item xs={12} sm={8} md={9}>
                      <Box pr={3} pb={2}>
                        <SelectorComponent isRequired={true} selectedValue={rulesSelector.Entity} selectorValues={rulesSelector.propertyEntityTypes} onChangeHandler={handleRuleSelector}></SelectorComponent>
                        {
                          rulesSelector.Entity.value != "" && (
                            <span>
                              <Button variant="text" onClick={handleShowingResult}>
                                Show Result
                              </Button>
                            </span>
                          )
                        }
                      </Box>
                      <ModalFlexibleTable data={results} handleClose={handleClose} open={open}></ModalFlexibleTable>
                    </Grid>

                    <Grid pt={4} item xs={12} sm={3} md={2} textAlign={{ sm: 'left' }}>
                      <Box pr={3} pb={2}>
                        Enter Value( CAD )
                      </Box>
                    </Grid>
                    <Grid pt={2} item xs={12} sm={3} md={3}>
                      <Box sx={{ maxWidth: { xs: 'auto', sm: 300 } }}>
                        <TextField required={true} value={value} onChange={handleValueOnchange} placeholder='value'></TextField>
                      </Box>
                    </Grid>
                    {
                      value > 0 && rulesSelector.Entity.value != "" && (
                        <>
                          <Divider />
                          <Grid pt={4} item xs={12} sm={4} md={4} textAlign={{ sm: 'left' }}>
                            <Box >
                              <Button variant="contained" onClick={handleCalculateBtn}>
                                Calculate
                              </Button>
                            </Box>
                          </Grid>
                        </>
                      )
                    }

                  </Grid>
                </Typography>
              </CardContent>

              <Divider />
              {
                isClick && (rulesSelector.Entity != undefined && rulesSelector.Entity.label != "") && (
                  <>
                    <Divider />
                    <PaymentComponent CineplexPayment={paymentProps.CineplexPayment} DistributerPayment={paymentProps.DistributerPayment}></PaymentComponent>
                  </>
                )
              }

            </Card>
          </Grid>
        </Grid>
      </Container>
      <Footer />
    </>
  );
}

export default Demo;
