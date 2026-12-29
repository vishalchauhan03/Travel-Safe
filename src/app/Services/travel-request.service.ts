import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class TravelRequestService {

  // base ApiUrl
  apiUrl = 'http://localhost:5260/api';

  constructor(private http: HttpClient) {}

  // Get all travel requests
  getAll() {
    return this.http.get(
      `${this.apiUrl}/travelrequests`
    );
  }

  // Get travel request by ID
  getById(id: number) {
    return this.http.get(
      `${this.apiUrl}/travelrequests/${id}`
    );
  }

  // Create travel request
  create(data: any) {
    return this.http.post(
      `${this.apiUrl}/travelrequests`,
      data,{
        responseType: 'text'
      }
    );
  }

  // Update travel request
  update(id: number, data: any) {
    return this.http.put(
      `${this.apiUrl}/travelrequests/${id}`,
      data,{
        responseType: 'text'
      }
    );
  }

  // Delete travel request
  delete(id: number) {
    return this.http.delete(
      `${this.apiUrl}/travelrequests/${id}`
    );
  }
}