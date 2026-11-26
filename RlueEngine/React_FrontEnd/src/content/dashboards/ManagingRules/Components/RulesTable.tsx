import { useEffect, useState } from "react";
import { RuleEntityModel } from "../../Builder/models/TypeModels";
import { Card, IconButton, Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Tooltip, Typography, useTheme } from "@mui/material";
import EditTwoToneIcon from '@mui/icons-material/EditTwoTone';
import AlertDialogComponent from "src/content/components/AlertDialogComponent";
import ApiService from "src/api";
import { DeleteRuleApi, GetRuleByIdApi } from "../../Constants/ApiConstants";
import { BusinessException } from "src/content/components/exceptions/BusinessException";
import { SnackBarState } from "src/components/SnackBar";

export type RulesTableProps = {
    rules: RuleEntityModel[],
    handleSnackBar(snackBar: SnackBarState): void,
    callRulesFunc():void
}
export const RulesTableComponent = ({ rules, handleSnackBar ,callRulesFunc}: RulesTableProps) => {
    const [data, setData] = useState<RuleEntityModel[]>([]);
    useEffect(() => {
        setData(rules);
    }, [rules]);

    const theme = useTheme();

    function onOkHanlder(data: RuleEntityModel) {
        setData([]);
        ApiService.delete(DeleteRuleApi + data.Id).then((response) => {
            callRulesFunc();
        }).catch((error) => {
            if (error instanceof BusinessException)
                handleSnackBar({
                    open: true,
                    message: error.message,
                    severity: 'error'
                });
                callRulesFunc();
        })
    }


    function onEditHanlder(data: RuleEntityModel) {
        console.log({data});
        ApiService.get(GetRuleByIdApi+data.Id).then((response)=>{
            console.log(response);
        })
    }

    function onCancelHanlder(data: RuleEntityModel) {
    }
    return <Card>
        <TableContainer>
            <Table>
                <TableHead>
                    <TableRow>
                        <TableCell>Rule Name</TableCell>
                        <TableCell>Entity</TableCell>
                        <TableCell>Rule Expression</TableCell>
                        <TableCell align="center">Actions</TableCell>
                    </TableRow>
                </TableHead>
                <TableBody>
                    {data.map((ruleItem) => {
                        // const isCryptoOrderSelected = selectedCryptoOrders.includes(
                        //     cryptoOrder.id
                        // );
                        const isCryptoOrderSelected = false;
                        return (
                            <TableRow
                                hover
                                key={ruleItem.Id}
                                selected={isCryptoOrderSelected}
                            >
                                <TableCell>
                                    <Typography
                                        variant="body1"
                                        fontWeight="bold"
                                        color="text.primary"
                                        gutterBottom
                                        noWrap
                                    >
                                        {ruleItem.RuleName}
                                    </Typography>
                                </TableCell>
                                <TableCell>
                                    <Typography
                                        variant="body1"
                                        fontWeight="bold"
                                        color="text.primary"
                                        gutterBottom
                                        noWrap
                                    >
                                        <Tooltip title={ruleItem.EntityCode} arrow>
                                            <IconButton
                                                sx={{
                                                    '&:hover': {
                                                        background: theme.colors.primary.lighter
                                                    },
                                                    color: theme.palette.primary.main
                                                }}
                                                color="inherit"
                                                size="small"
                                            >
                                                <>{ruleItem.EntityCode.length > 6 ? ruleItem.EntityCode.substring(0, 6) + '...' : ruleItem.EntityCode}</>

                                            </IconButton>
                                        </Tooltip>

                                    </Typography>
                                </TableCell>
                                <TableCell>
                                    <Typography
                                        variant="body1"
                                        fontWeight="bold"
                                        color="text.primary"
                                        gutterBottom
                                        noWrap
                                    >
                                        <Tooltip title={ruleItem.RuleExpression} arrow>
                                            <IconButton
                                                sx={{
                                                    '&:hover': {
                                                        background: theme.colors.primary.lighter
                                                    },
                                                    color: theme.palette.primary.main
                                                }}
                                                color="inherit"
                                                size="small"
                                            >
                                                <>{ruleItem.RuleExpression.length > 6 ? ruleItem.RuleExpression.substring(0, 6) + '...' : ruleItem.RuleExpression}</>

                                            </IconButton>
                                        </Tooltip>

                                    </Typography>
                                </TableCell>
                                <TableCell align="center">
                                    <Tooltip title="Edit Rule" arrow>
                                        <IconButton
                                            sx={{
                                                '&:hover': {
                                                    background: theme.colors.primary.lighter
                                                },
                                                color: theme.palette.primary.main
                                            }}
                                            color="inherit"
                                            size="small"
                                        >
                                            <AlertDialogComponent onOkHanlder={onEditHanlder} onCancelHandler={onCancelHanlder} data={ruleItem} title="Edit Rule" contentMessage="By clicking on OK, you'll be redirected to another page" agreeTitle="OK" disagreeTitle="Cancel" btnType="Edit"></AlertDialogComponent>

                                        </IconButton>
                                    </Tooltip>
                                    <Tooltip title="Delete Rule" arrow>
                                        <IconButton
                                            sx={{
                                                '&:hover': { background: theme.colors.error.lighter },
                                                color: theme.palette.error.main
                                            }}
                                            color="inherit"
                                            size="small"
                                        >
                                            <AlertDialogComponent onOkHanlder={onOkHanlder} onCancelHandler={onCancelHanlder} data={ruleItem} title="Delete Rule" contentMessage="Are you sure about deleting this rule?" agreeTitle="Yes" disagreeTitle="No" btnType="Delete"></AlertDialogComponent>
                                        </IconButton>
                                    </Tooltip>

                                </TableCell>
                            </TableRow>
                        );
                    })}
                </TableBody>
            </Table>
        </TableContainer>
    </Card>
}

export default RulesTableComponent;