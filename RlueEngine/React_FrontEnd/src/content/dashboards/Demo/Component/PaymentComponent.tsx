import { CardContent, Grid } from "@mui/material";
import Text from "src/components/Text";

export type PaymentProps = {
    DistributerPayment:number;
    CineplexPayment:number;
}
export default function PaymentComponent({DistributerPayment,CineplexPayment}:PaymentProps) {
    return <>

        <CardContent sx={{ p: 4 }}>
            <Grid container spacing={0}>
                <Grid item xs={12} sm={3} md={3} textAlign={{ sm: 'left' }}>
                    <Text >Pay to Distributer ( CAD )</Text>
                </Grid>
                <Grid item xs={12} sm={3} md={3} textAlign={{ sm: 'left' }}>
                    <Text >{DistributerPayment}</Text>
                </Grid>
            </Grid>
            <Grid pt={6} container spacing={0}>
                <Grid item xs={12} sm={3} md={3} textAlign={{ sm: 'left' }}>
                    <Text >Pay to Cineplex ( CAD )</Text>
                </Grid>
                <Grid item xs={12} sm={3} md={3} textAlign={{ sm: 'left' }}>
                    <Text >{CineplexPayment}</Text>
                </Grid>
            </Grid>
        </CardContent>
    </>
}