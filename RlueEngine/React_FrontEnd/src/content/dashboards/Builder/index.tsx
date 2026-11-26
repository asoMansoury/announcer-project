import { Helmet } from 'react-helmet-async';
import PageTitleWrapper from 'src/components/PageTitleWrapper';
import PageHeader from './PageHeader';
import { Container, Tabs, Tab, Grid } from '@mui/material';
import { styled } from '@mui/material/styles';
import { useState, ChangeEvent, useEffect } from 'react';
import Step1Activity from './Steps/Step1Activity';
import Step2Activity from './Steps/Step2Activity';
import { RuleEntityProps } from './models/TypeModels';
import SnackBarComponent, { SnackBarState } from 'src/components/SnackBar';
import Step3Activity from './Steps/Step3Activity';
import RuleBuilderContextProvider, { useRuleBuilderContext } from './Steps/Store/RuleBuilderContext';
import QueryBuilderContextProvider from './Steps/Store/QueryBuilderContext';

const TabsWrapper = styled(Tabs)(
    () => `
      .MuiTabs-scrollableX {
        overflow-x: auto !important;
      }
  `
);

export function Builder() {
    const [currentTab, setCurrentTab] = useState<string>('Step1');
    const [snackBar, setSnackBar] = useState<SnackBarState>({
        open: false,
        message: "Fill Required Fields",
        severity: 'error'
    });


    useEffect(() => {
    }, [])


    const tabs = [
        { value: 'Step1', label: 'Step1' },
        { value: 'Step2', label: 'Step2' },
        { value: 'Step3', label: 'Step3' }
    ];

    const handleTabsChange = (event: ChangeEvent<{}>, value: string): void => {
        setCurrentTab(value);
    }

    const handleSnackBar = (snackBarConfig: SnackBarState) => {
        setSnackBar(snackBarConfig);
    }


    return (
        <>
            <RuleBuilderContextProvider>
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
                            <TabsWrapper
                                value={currentTab}
                                variant="scrollable"
                                scrollButtons="auto"
                                textColor="primary"
                                indicatorColor="primary"
                            >
                                {
                                    tabs.map((tab) => (
                                        <Tab key={tab.value} label={tab.label} value={tab.value} />
                                    ))}
                            </TabsWrapper>
                        </Grid>
                        <Grid item xs={12}>
                            {currentTab === 'Step1' && <Step1Activity handleTabsChange={handleTabsChange} handleSnackBar={handleSnackBar} />}
                            {currentTab === 'Step2' && <Step2Activity handleTabsChange={handleTabsChange} handleSnackBar={handleSnackBar} />}
                            {currentTab === 'Step3' && <QueryBuilderContextProvider><Step3Activity handleTabsChange={handleTabsChange} handleSnackBar={handleSnackBar} /></QueryBuilderContextProvider>}
                        </Grid>
                        <SnackBarComponent open={snackBar.open} severity={snackBar.severity} message={snackBar.message} key={1} onSnackBarHanler={handleSnackBar}></SnackBarComponent>
                    </Grid>
                </Container>
            </RuleBuilderContextProvider>
        </>
    )
}

export default Builder;