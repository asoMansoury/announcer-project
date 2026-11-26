export type AlertDialogComponentProps<T> = {
    title:string,
    contentMessage?:string,
    disagreeTitle:string,
    agreeTitle:string,
    btnType:"Delete" | "Add" | "Edit",
    data:T,
    onOkHanlder(data:T):void,
    onCancelHandler(data:T):void
}