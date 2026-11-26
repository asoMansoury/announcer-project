import axios, { AxiosResponse } from "axios";
import { BusinessException } from "src/content/components/exceptions/BusinessException";

export default class ApiService{

    static async get(url:string):Promise<any>{
        try{
                const response: AxiosResponse = await axios.get(url, {
                  headers: {
                      'Authorization': `Bearer eyJ0eXAiOiJKV1QiLCJhbGciOiJSUzI1NiIsIng1dCI6InEtMjNmYWxldlpoaEQzaG05Q1Fia1A1TVF5VSIsImtpZCI6InEtMjNmYWxldlpoaEQzaG05Q1Fia1A1TVF5VSJ9.eyJhdWQiOiJhcGk6Ly8xMDQzZGE4MC1jMjI4LTQxMzUtOWRmNi03YmZiMWE2MWU1MmIiLCJpc3MiOiJodHRwczovL3N0cy53aW5kb3dzLm5ldC9jZjc5ZjdmZi0yYjI5LTQ0NGUtYjVmYS04Zjc3MmNjMjliM2EvIiwiaWF0IjoxNzEzNDQ3MjQ0LCJuYmYiOjE3MTM0NDcyNDQsImV4cCI6MTcxMzQ1MjM3MCwiYWNyIjoiMSIsImFpbyI6IkFVUUF1LzhXQUFBQXFJZTNzVVNibFhUSFBjUUZPRHF1R3g1VTVkeG4yWVQ5ZEJpRzk0OFdVM2NTU1NiTWlzdThEbml3djY3UWpPN3k3SEJhb3d0U0dXVFd5L2VjVnZTT1lnPT0iLCJhbXIiOlsicHdkIl0sImFwcGlkIjoiMTA0M2RhODAtYzIyOC00MTM1LTlkZjYtN2JmYjFhNjFlNTJiIiwiYXBwaWRhY3IiOiIwIiwiZmFtaWx5X25hbWUiOiJNYW5zb3VyaSIsImdpdmVuX25hbWUiOiJSYWhtYW4iLCJncm91cHMiOlsiMDBmYzdiMDAtZDQwNi00NGEwLTgwNWQtZDJhZTNlMzhkNGNiIiwiMjc4ZGRkMDItZDBiNC00M2QyLWFiZDMtZWUzNWE2ZDA4ZmZhIiwiZTNhYjc2MDMtODg1OS00ZTI4LTllZGEtNDI0MzQyNWRjZTE1IiwiNGZiN2M4MGYtOGEwMi00MTViLTliZDUtNjYyMGU1ZmViMjk5IiwiYTlhNWQ5MTMtOTdkNC00NWRiLWE0M2YtYWViZmVlNTNlMzgzIiwiMzY5ODAyMWQtMDQyYS00NGQ0LTlmYzAtNjg3ZmQyMmEyNTJmIiwiNTNiMzZmMjgtODMwOC00MDdlLTg3YWMtODU5NWI2ZDkzYmNlIiwiZDcwYzU3MmEtOTIwNS00MzhlLWJmYjItYWFiNTU0OWY2OTYzIiwiZTUyYjRmMmQtM2RjNi00Y2FkLTkyODQtNDlkZjU0ZjMzMzU3IiwiNGM3ZmQxMzEtM2EwYy00MTA5LTg2NmQtMTk3M2EwZjk5MDZkIiwiMDg0NjY2M2QtZWIzYi00MTRhLTlkYjUtY2E1ZjNkODJiYTZjIiwiMjEyZTg0NGQtYzZkMy00YmE1LTlhNDQtN2U3MGZjMzBkYWZiIiwiYzM5ZWJiNGUtODBmNi00YjFkLTk5M2UtODRhZmIzZDBjMWRhIiwiNGY5YmY0NTEtZmFiMi00YzgwLWIyNmEtNDNlYjk0Y2I3ZTczIiwiMGFjNTBkNWMtMGMxZi00NDc5LTkzM2YtNmMxMzhlMzI4ZmZjIiwiZGEwMjk4NWMtNjhiNC00NzI1LTlkMGItZjA1ODY0YzE5ODdjIiwiYzIzODcyNjAtOWY3Yi00NmI4LWE5YmUtN2Y2M2I4YzUwN2ZlIiwiMzM3MGZmNjItNGE3Ny00MDcwLThhOTEtMTYwMDQyNDc0OGVlIiwiYjY0MDgzNjgtYTNmNi00YjVhLWE3YjktODRhNjgxZDFmMjZlIiwiMDU1MTY5NjktMDlhMC00MThjLWFjZWMtNDEwYTc1YTc1MjJlIiwiMDFhNDBlNzAtM2EyMC00MDhjLWEyMjItOGZjYzcxNGQ1YjU5IiwiMzMwMGE1NzMtNWM3NC00YmQyLTg4ZTgtOThhZDE5Mjc0MzFmIiwiZTQxNGY4NzUtMGQ4NC00NzlkLThjNzYtMmZlNDJiYmY0OGM0IiwiNjg0ZGMwOTItNmY4Mi00Y2YwLWE3NGUtYmEzYjliYzhiZWI4IiwiZTM5YmI1OTMtMzZiNi00Njk4LTg0OTYtNTVjMWQ1YWM0MzJmIiwiODBhMjIzYTUtN2NjNy00MDcyLWE2OGQtNzI3YWNmY2UwNGFiIiwiOTNkMTg1YzEtMzE0ZC00Yjk5LThjMjQtYzQ3OTgwZWI1MWY3IiwiMzViZmY1YzQtMzQ1ZS00ODA2LWIyMDYtMDk1MzU0NjEzODkxIiwiMjAzMjA1YzgtOGVkZi00ZTJkLTgyNzEtMzdkZDVlZmRlOWI3IiwiYzk3NjczZDctNGE2Yi00ZWRjLThhNzAtNDk0ZWRiZWIzNDdlIiwiY2I1YzNmZDgtM2FiYS00MzM4LWIxYzItZDYwNmVlZGExNTJmIiwiYWFkZjBkZGItNzU5Ni00NmIwLWJlNTctYWRmODViODI5NDFiIiwiN2RjM2QyZTktNmM4ZS00MzAxLTliMjMtMjE3NzU5NTgzNjFiIiwiMzA0NzU0ZjMtZGQ5ZC00YTZmLWE4ZWQtMzA5ZTc0N2JmYTMxIiwiYTMzNTkyZmYtOGQ4MS00YWNiLThjNzYtMjE2MzkwZWRlNmJmIiwiZjZkMjdjZDgtNzMzYi00YmFjLThiMGUtYjFhM2E4ZGJlYWUwIiwiZmYxNmFhZTctY2ViMC00ZmRhLTk0NDMtNzBlYmFlODFiNDZjIiwiYTZhMGFlZmYtZDE0NS00ZmY1LTk5MzgtMWIxYWIxNWE5YzYxIiwiOTQ2N2I1NmEtYWU5ZC00NmM3LTliNWEtYTRjYmE0NTMxZmUwIiwiYmUzY2Q3NTEtYTVlMi00YmEyLTgwZWQtZGFmYTlmNTNjMTNjIiwiZmUzODk5Y2QtOGY2Yi00M2ExLWI4NDItZDdhZmQxZTYzYmRhIiwiZWJiNWU1NmYtOThmMS00MjRkLTllNGUtNjAxYjA1OWFiNWQ4IiwiNTE1ZGM4NDAtZmJjYy00MDliLWJmY2YtYjQxYjZjN2RhMzYxIiwiNzgxZjExYWMtNzU1NS00ZjE5LTkzMDMtYmYxZTNiYzVmOWE4IiwiMTlkMWI4MDctYWVkYi00MDI4LWE0YzAtOGUyMzcwZDIxYzBjIiwiOTMwODA0N2UtODhhYi00ZTVmLWFiYmUtYWExNjU2NTVlM2ZmIiwiNjdlMDQ1NTMtODc1OC00YjdlLWE0OWQtM2RhZjNmZjM1ZGU5IiwiOGZhOWNmZjEtMzczNy00MzY0LTgzYjItMGZmYmY0NjJkOGQ4IiwiZDVkOTlhMGUtYTVmZS00ZDdiLTg0YjItYWI5MzI0MjJmM2M5Il0sImlwYWRkciI6IjE3NC45MC4xMjIuMTM1IiwibmFtZSI6IlJhaG1hbiBNYW5zb3VyaSIsIm9pZCI6IjUwMWQ4ZjBkLTVlNDAtNDVlMy05NTA1LWM2MmJkYWQ5NDc0NyIsIm9ucHJlbV9zaWQiOiJTLTEtNS0yMS01MTUwNzI5MzgtMjM2OTUxMTcyNy0xMzc2MjY0OTkzLTM1OTg3NiIsInJoIjoiMC5BUVFBX19kNXp5a3JUa1MxLW85M0xNS2JPb0RhUXhBb3dqVkJuZlo3LXhwaDVTc0VBQU0uIiwicm9sZXMiOlsiQWRtaW4iXSwic2NwIjoiYWNjZXNzX3RvX2FwaXMiLCJzdWIiOiJOekNISFZlV3NkTFNVWDFFVUo2enBsR2lVdmdWMXpjQXdGaVhDY3NLNUdZIiwidGlkIjoiY2Y3OWY3ZmYtMmIyOS00NDRlLWI1ZmEtOGY3NzJjYzI5YjNhIiwidW5pcXVlX25hbWUiOiJSYWhtYW4uTWFuc291cmlAY2luZXBsZXguY29tIiwidXBuIjoiUmFobWFuLk1hbnNvdXJpQGNpbmVwbGV4LmNvbSIsInV0aSI6IjRFQmpMLXRBMVVTYUF0N0F2bE5aQUEiLCJ2ZXIiOiIxLjAiLCJ3aWRzIjpbImI3OWZiZjRkLTNlZjktNDY4OS04MTQzLTc2YjE5NGU4NTUwOSJdfQ.WBu_Iq6Jjq8MCkM0XaasNJuXB9cGRUs3JLLCn5VlZY6xzDj7BWpsbDSqoMM8L6DcnkhdpWWhfi1IrCZigK7KHbLH9NJjfB1046cGLTojkKByJMxSCNamPmBj83et751iW6PfKofai6XS1rKdjycwT4RQ5I2l1KFzlRtxoZSE08MLY8m82nfzjd2JBoYFPm-L3-cLVBttGvVu4VPCRANyHrkpn0JxuohMvwZXwh6XmTk0vgJ6O9IEGwsiKSk3lw9ozM5EkJIz0n-ZcdYPB9aqVpGhhPaaZaFVthvB2_A5NrGdUELjXcCG9pI6SoYKoyGJDFRwYos7Um5NsPLpOkxRyA`
                  }
              });
            return response.data;
        }catch(error){
          if(error.response.status === 400){
            throw new BusinessException(error.response.data);
          }
          throw new Error(`Failed to Post data to API ${error}`)
        }
    }

    static async post(url: string, data: any): Promise<any> {
        try {
          const response: AxiosResponse = await axios.post(url, data);
          return response.data;
        } catch (error) {
          if(error.response.status === 400){
            throw new BusinessException(error.response.data);
          }
          throw new Error(`Failed to Post data to API ${error}`)
        }
      }

      static async delete(url:string):Promise<any>{
        try{
          const response: AxiosResponse = await axios.delete(url);
          return response;
        }catch(error){
          if(error.response.status === 400){
            throw new BusinessException(error.response.data);
          }
          throw new Error(`Failed to Post data to API ${error}`)
        }
      }
}