import { FC, ChangeEvent, useState, useEffect } from 'react';
import { format } from 'date-fns';
import numeral from 'numeral';
import PropTypes from 'prop-types';
import {
    Tooltip,
    Divider,
    Box,
    FormControl,
    InputLabel,
    Card,
    Checkbox,
    IconButton,
    Table,
    TableBody,
    TableCell,
    TableHead,
    TablePagination,
    TableRow,
    TableContainer,
    Select,
    MenuItem,
    Typography,
    useTheme,
    CardHeader
} from '@mui/material';


export interface FlexibleTableModel {
    rows: any[]
}
const FlexibleTableComponent: FC<FlexibleTableModel> = ({
    rows
}) => {
    const [theadTitles, setTheadTitles] = useState<string[]>([]);
    const [data, setData] = useState<any[]>([]);
    useEffect(() => {
        if (rows.length > 0) {
            setTheadTitles(Object.keys(rows[0]));
            generateRowsFunction();
            var tmpData = [];
            rows.map((itemData) => {
                var values = Object.keys(rows[0]).map((key) => itemData[key]);
                tmpData.push(values);
            });
            setData(tmpData);
        }
    }, [rows]);

    const generateRowsFunction = () => {

    }
    const theme = useTheme();
    return theadTitles.length > 0 && (<Card>
        <TableContainer>
            {
                <Table>
                    <TableHead>
                        <TableRow>
                            {
                                theadTitles.map((item) => {
                                    return <TableCell key={item}>{item}</TableCell>
                                })
                            }
                        </TableRow>
                    </TableHead>
                    <TableBody>
                        {
                            data.map((item, index) => {
                                return <TableRow
                                    hover
                                    key={index}
                                >
                                    {theadTitles.map((thTitle, index) => {
                                        return <TableCell key={index}>
                                            <Typography
                                                variant="body1"
                                                fontWeight="bold"
                                                color="text.primary"
                                                gutterBottom
                                                noWrap
                                            >
                                            </Typography>
                                            <Typography variant="body2" color="text.secondary" noWrap>
                                                {item[index]}
                                            </Typography>
                                        </TableCell>
                                    })}
                                </TableRow>
                            })
                        }
                    </TableBody>
                </Table>

            }
        </TableContainer>
    </Card>)
}

export default FlexibleTableComponent;