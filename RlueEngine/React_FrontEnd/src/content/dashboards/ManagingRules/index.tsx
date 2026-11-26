import { Helmet } from 'react-helmet-async';
import PageTitleWrapper from 'src/components/PageTitleWrapper';
import PageHeader from './PageHeader';
import { Container, Tabs, Tab, Grid } from '@mui/material';
import { styled } from '@mui/material/styles';
import { useState, ChangeEvent, useEffect } from 'react';
import SnackBarComponent, { SnackBarState } from 'src/components/SnackBar';
import ApiService from 'src/api';
import { GetAllRulesApi } from '../Constants/ApiConstants';
import { mapToRuleEntityModel } from './Mapping/manualMapping';
import RulesTableComponent from './Components/RulesTable';
import { RuleEntityModel } from '../Builder/models/TypeModels';


export function Builder() {
    const [snackBar, setSnackBar] = useState<SnackBarState>({
        open: false,
        message: "Fill Required Fields",
        severity: 'error'
    });

    const [rules,setRules] = useState<RuleEntityModel[]>([]);

    function CallRules() {
        setRules([]);
        ApiService.get(GetAllRulesApi).then((response) => {
            var mappedData =mapToRuleEntityModel(response);
            setRules(mappedData);
        });
      }

    useEffect(() => {
        CallRules();
    
      }, []);




    const handleSnackBar = (snackBarConfig: SnackBarState) => {
        setSnackBar(snackBarConfig);
    }


    return (
        <>
            <Helmet>
                Rule Enginge Builder Form
            </Helmet>
            <PageTitleWrapper>
                <PageHeader></PageHeader>
            </PageTitleWrapper>
            <Container maxWidth="lg">
                <Grid
                    container
                    direction="row"
                    justifyContent="center"
                    alignItems="stretch"
                    spacing={3}>
                    <Grid item xs={12}>
                        <RulesTableComponent callRulesFunc={CallRules} handleSnackBar={handleSnackBar} rules={rules}></RulesTableComponent>
                    </Grid>
                    <SnackBarComponent open={snackBar.open} severity={snackBar.severity} message={snackBar.message} key={1} onSnackBarHanler={handleSnackBar}></SnackBarComponent>
                </Grid>
            </Container>
        </>
    )
}

export default Builder;