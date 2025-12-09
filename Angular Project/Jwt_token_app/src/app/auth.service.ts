import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private baseurl ="https://localhost:7274/api/Auth";

  constructor(private http:HttpClient,private router :Router){}

  login (model :any) :Observable<any>{
    return this.http.post(`${this.baseurl}/login` ,model ).pipe(
      tap((res:any)=>
      {
          localStorage.setItem('accessToken',res.accessToken);
          localStorage.setItem('refreshToken',res.refreshToken);
      })
    )
    };

    Logout (){
      localStorage.removeItem('accessToken');
      //localStorage.removeItem('refreshToken');
      this.router.navigate(['/login']);
    }

    getAccessToken(){
      return localStorage.getItem("accessToken");
    }

    getRefreshToken(){
      return localStorage.getItem("refreshToken");
    }

    refreshToken():Observable<any> {
      const model = {
        accessToken :this.getAccessToken(),
        refreshToken:this.getRefreshToken()
      };
      return this.http.post(`${this.baseurl}/refresh`,model);
    };

    

// end of class

}
