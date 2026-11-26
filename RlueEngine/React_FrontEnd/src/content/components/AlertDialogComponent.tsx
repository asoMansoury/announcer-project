import * as React from 'react';
import Button from '@mui/material/Button';
import Dialog from '@mui/material/Dialog';
import DialogActions from '@mui/material/DialogActions';
import DialogContent from '@mui/material/DialogContent';
import DialogContentText from '@mui/material/DialogContentText';
import DialogTitle from '@mui/material/DialogTitle';
import { AlertDialogComponentProps } from './models/AlertDialogModel';
import DeleteTwoToneIcon from '@mui/icons-material/DeleteTwoTone';
import { RuleEntityModel } from '../dashboards/Builder/models/TypeModels';
import EditTwoToneIcon from '@mui/icons-material/EditTwoTone';
export default function AlertDialogComponent({ title, contentMessage, agreeTitle, disagreeTitle, btnType, onOkHanlder, onCancelHandler, data }: AlertDialogComponentProps<RuleEntityModel>) {
  const [open, setOpen] = React.useState(false);


  const handleClickOpen = () => {
    onOkHanlder(data);
    setOpen(false);
  };

  const handleClose = () => {
    setOpen(false);
    onCancelHandler(data);

  };

  return (
    <React.Fragment>
      {/* <Button variant="outlined" onClick={handleClickOpen}>{title}</Button> */}
      {
        btnType == 'Delete'  && <DeleteTwoToneIcon onClick={(e)=>setOpen(true)} fontSize="small" />
      }
      {
        btnType === 'Edit' && <EditTwoToneIcon onClick={(e)=>setOpen(true)} fontSize="small" />
      }

      <Dialog
        open={open}
        onClose={handleClose}
        aria-labelledby="alert-dialog-title"
        aria-describedby="alert-dialog-description"
      >
        <DialogTitle id="alert-dialog-title">
          {title}
        </DialogTitle>
        <DialogContent>
          <DialogContentText id="alert-dialog-description">
            {
              contentMessage
            }
          </DialogContentText>
        </DialogContent>
        <DialogActions>
          <Button onClick={handleClose}>{disagreeTitle}</Button>
          <Button onClick={handleClickOpen} autoFocus>
            {agreeTitle}
          </Button>
        </DialogActions>
      </Dialog>
    </React.Fragment>
  );
}