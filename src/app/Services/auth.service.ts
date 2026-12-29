import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  //base ApiUrl
  apiUrl = 'http://localhost:5260/api';

  constructor(private http: HttpClient) { }

  // Login Api call
  login(data: any) {
    return this.http.post(
      `${this.apiUrl}/auth/login`,
      data
    );
  }

  // logout 
  logout(userId: number) {
    return this.http.post(
      `${this.apiUrl}/auth/logout/${userId}`,
      {}
    );
  }
}