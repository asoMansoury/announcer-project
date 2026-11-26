import { Helmet } from 'react-helmet-async';
import PageTitleWrapper from 'src/components/PageTitleWrapper';
import { Box, Button, Card, CardActionArea, CardContent, Container, Divider, Grid, TextField, Tooltip, Typography } from '@mui/material';
import Footer from 'src/components/Footer';
import Text from 'src/components/Text';
import Label from 'src/components/Label';
import PageHeader from './PageHeader';
import { ChangeEvent, MouseEvent, useEffect, useState } from 'react';
import ApiService from 'src/api';
import { ExecuteMethodByNameApi, ExecuteMethodByRuleEntityIDApi, GenericDynamicQueryApi, GetAllRulesApi, GetDistinctMovieApi, GetDistinctProvinceApi, GetPropertyPairsApi, TaxCalculateApi } from '../Constants/ApiConstants';
import { PropertyEntityModel, SelectorModel } from '../Builder/models/TypeModels';
import SelectorComponent from 'src/components/Selector';
import PaymentComponent, { PaymentProps } from './Component/PaymentComponent';
import FlexibleTableComponent from 'src/components/Tables';
import ModalFlexibleTable from 'src/components/Tables/ModalFlexibleTable';
import SnackBarComponent, { SnackBarState } from 'src/components/SnackBar';
import { BusinessException } from 'src/content/components/exceptions/BusinessException';

interface TaxlCalcModelRequest {
  MovieCode: string;
  ProvinceCode: string;
  Value: number;
  TaxValue: number;
}
function Demo() {
  const [isClick, setIsClick] = useState<boolean>(false);
  const [results, setResults] = useState<any[]>([]);
  const [snackBar, setSnackBar] = useState<SnackBarState>({
    open: false,
    message: "Fill Required Fields",
    severity: 'error'
});
  const [open, setOpen] = useState(false);
  const [data,setData] = useState({
    Movie:"",
    Distributer:"",
    Province:"",
    EarnedAmount:0
  })
  const handleClose = () => {
    setOpen(false);
  };

  const [paymentProps, setPaymentProps] = useState<PaymentProps>({
    CineplexPayment: 0,
    DistributerPayment: 0
  });

  useEffect(() => {

  }, []);

  function handleRuleSelector(event: ChangeEvent<HTMLTextAreaElement>, selectedItem: SelectorModel) {
  }

  function handleValueOnchange(event: ChangeEvent<HTMLTextAreaElement>) {
    if (!isNaN(Number(event.target.value))) {
      setData({...data,EarnedAmount:Number(event.target.value)});
      if (Number(event.target.value) <= 0)
        setIsClick(false);
    }
  }

  const handleSnackBar = (snackBarConfig: SnackBarState) => {
    setSnackBar(snackBarConfig);
}

  function handleCalculateBtn(event: MouseEvent<HTMLButtonElement>) {
    setPaymentProps({
      CineplexPayment:0,
      DistributerPayment:0
    })
    const body = {
      ruleEntity: {
        Movie:data.Movie,
        Distributor:data.Distributer,
        Province:data.Province,
        EarnedAmount: data.EarnedAmount, 
      },
      EarnedAmount: data.EarnedAmount, 
    };
     ApiService.post(ExecuteMethodByNameApi,body ).then((result) => {
      setIsClick(true);
      setPaymentProps({
        CineplexPayment:result.cineplexTax,
        DistributerPayment:result.distributerTax
      });
      handleSnackBar({
        open:true,
        message:"Operation was successful",
        severity:'success'
      });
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
    <>
      <Helmet>
        <title>This page is only for demo</title>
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
                        Movie:
                      </Box>
                    </Grid>
                    <Grid pt={2} item xs={12} sm={8} md={9}>
                      <Box pr={3} pb={2}>
                        <TextField name='Movie' required={true}  placeholder='Movie' onChange={(e)=> setData({...data,Movie:e.target.value})}></TextField>
                      </Box>
                    </Grid>

                    <Grid pt={4} item xs={12} sm={3} md={2} textAlign={{ sm: 'left' }}>
                      <Box pr={3} pb={2}>
                        Province:
                      </Box>
                    </Grid>
                    <Grid pt={2} item xs={12} sm={8} md={9}>
                      <Box pr={3} pb={2}>
                        <TextField name='Province' required={true} placeholder='Province' onChange={(e)=> setData({...data,Province:e.target.value})}></TextField>
                      </Box>
                    </Grid>

                    <Grid pt={4} item xs={12} sm={3} md={2} textAlign={{ sm: 'left' }}>
                      <Box pr={3} pb={2}>
                        Distributer:
                      </Box>
                    </Grid>
                    <Grid pt={2} item xs={12} sm={8} md={9}>
                      <Box pr={3} pb={2}>
                        <TextField name='Distributer' required={true}  placeholder='Distributer' onChange={(e)=> setData({...data,Distributer:e.target.value})}></TextField>
                      </Box>
                    </Grid>



                    <Grid pt={4} item xs={12} sm={3} md={2} textAlign={{ sm: 'left' }}>
                      <Box pr={3} pb={2}>
                        Enter Value( CAD )
                      </Box>
                    </Grid>
                    <Grid pt={2} item xs={12} sm={3} md={3}>
                      <Box sx={{ maxWidth: { xs: 'auto', sm: 300 } }}>
                        <TextField required={true} value={data.EarnedAmount} onChange={handleValueOnchange} placeholder='value'></TextField>
                      </Box>
                    </Grid>
                    {
                      data.EarnedAmount > 0 && (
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
                  <SnackBarComponent open={snackBar.open} severity={snackBar.severity} message={snackBar.message} key={1} onSnackBarHanler={handleSnackBar}></SnackBarComponent>
                </Typography>
              </CardContent>

              <Divider />
              {
                isClick && (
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
