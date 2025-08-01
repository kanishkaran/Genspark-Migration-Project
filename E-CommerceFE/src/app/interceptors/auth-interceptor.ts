import { HttpHandlerFn, HttpRequest } from "@angular/common/http";
import { inject } from "@angular/core";
import { AuthService } from "../services/auth/auth.service";



export function authInterceptor(req: HttpRequest<unknown>, next: HttpHandlerFn) {
  
  const authToken = inject(AuthService).getAccessToken();
  console.log("auth")
 if(authToken){
    req = req.clone({
        setHeaders : {
            Authorization: `Bearer ${authToken}`
        }
  });
 }
  return next(req);
}