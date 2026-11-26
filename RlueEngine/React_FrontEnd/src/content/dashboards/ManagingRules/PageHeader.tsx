import { Typography } from '@mui/material';

function PageHeader() {
    const user = {
        name: 'Cineplex',
        avatar: '/static/images/avatars/1.jpg'
    };

    return (
        <>
            <Typography variant="h3" component="h3" gutterBottom>
                Rule Builder
            </Typography>
            <Typography variant="subtitle2">
                {user.name}, you can manage you'r defined rule here.
            </Typography>
        </>
    )
}

export default PageHeader;