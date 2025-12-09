import { HttpErrorResponse, HttpHandler, HttpHandlerFn, HttpInterceptorFn, HttpRequest, HttpResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from './auth.service';
import { catchError, Observable, switchMap, throwError } from 'rxjs';
import { error } from 'console';

let isrefreshing =false;

export const tokenInterceptor: HttpInterceptorFn = (req, next) => {

  const authservice = inject(AuthService);
  const accesstoken = authservice.getAccessToken();

  let authreq = req;
  //attach token
  if (accesstoken){
    authreq=req.clone ({
      headers:req.headers.set ('Authorization',`Bearer ${accesstoken}`)
    });
  }
  return next(authreq).pipe(
    catchError((error:any)=>{
      if (error instanceof HttpErrorResponse && error.status===401){
        return handleRefreshToken (req,next,authservice);
      }
      return throwError (()=> error);
    })
  );
};

// Refresh Token Function

function handleRefreshToken (
  req:HttpRequest<any>,
  next:HttpHandlerFn,
  authservice:AuthService
):Observable<any>{

  if (!isrefreshing) 
    {
      isrefreshing=true;
      return authservice.refreshToken().pipe(
    switchMap((tokenResponse:any)=>     
    {
      isrefreshing =false;
      // store new access token
      localStorage.setItem('accessToken',tokenResponse.accessToken);

      // retry original request
      const newRequest = req.clone({
        headers:req.headers.set ('Authorization',`Bearer ${tokenResponse.accesstoken}`)
      });
      return next (newRequest);
    }),
    catchError (error =>{
      isrefreshing =false;
      authservice.Logout();
      return throwError(()=>error);
    })
  );
} else
{
  return next (req);
}
}