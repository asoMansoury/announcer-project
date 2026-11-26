import Snackbar, { SnackbarOrigin } from '@mui/material/Snackbar';
import MuiAlert, { AlertColor, AlertProps } from '@mui/material/Alert';
import { type ReactNode, type PropsWithChildren, type FC, ChangeEvent, forwardRef, useState } from 'react';

export interface SnackBarState {
    open: boolean;
    severity?: AlertColor,
    message?: String,
}
export interface State extends SnackBarState {
    onSnackBarHanler: (snackBar: SnackBarState) => void
}

const Alert = forwardRef<HTMLDivElement, AlertProps>(function Alert(
    props,
    ref,
) {
    return <MuiAlert elevation={6} ref={ref} variant="filled" {...props} />;
});


const SnackBarComponent: FC<State> = ({ open, severity, message, onSnackBarHanler }) => {
    return (<Snackbar
        open={open}
        autoHideDuration={6000}
        onClose={() => onSnackBarHanler({
            message: '',
            open: false,
            severity: 'success'
        })}
        anchorOrigin={{ horizontal: 'right', vertical: 'bottom' }}
    >
        <Alert onClose={() => onSnackBarHanler({
            message: '',
            open: false,
            severity: 'success'
        })} severity={severity} sx={{ width: '100%' }}>
            {
                message
            }
        </Alert>
    </Snackbar>
    )
}

export default SnackBarComponent;