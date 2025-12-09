import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { AuthService } from '../auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  imports: [],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {

  loading = false;
loginForm: any;
  errorMessage:string |null =null ;
  constructor (
    private fb:FormBuilder,
    private auth :AuthService,
    private router:Router
  ){}

  ngonInit (){
    this.loginForm= this.fb.group({
    username:['',Validators.required],
    password:['',Validators.required]
  });
  }


  login(){
    if (this.loginForm.invalid) return;
    this.loading =true;
    this.errorMessage = null ;
    this.auth.login (this.loginForm.value).subscribe ({
      next:(res)=>
      {
        this.loading =false;
        this.router.navigate(['/dashboard']);
      },
      error:(err)=>{
        this.loading=false;
        this.errorMessage ="Invalid username or password";
      }
    });
  }


}
