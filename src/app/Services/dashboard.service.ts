import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {

  apiUrl = 'http://localhost:5260/api';

  constructor(private http: HttpClient) {}

  getSummary() {
    return this.http.get(
      `${this.apiUrl}/dashboard/summary`
    );
  }
}
