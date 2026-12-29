import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class ApprovalService {

  //base ApiUrl
  apiUrl = 'http://localhost:5260/api';

  constructor(private http: HttpClient) { }

  // Get all travel requests
  getAllRequests() {
    return this.http.get(
      `${this.apiUrl}/approvals/all`
    );
  }

  // Get pending requests
  getPendingRequests() {
    return this.http.get(
      `${this.apiUrl}/approvals/pending`
    );
  }

  // Approve travel request
  approve(id: number, data: any) {
    return this.http.post(
      `${this.apiUrl}/approvals/${id}/approve`,
      data,
      { responseType: 'text' }
    );
  }

  // Reject travel request
  reject(id: number, data: any) {
    return this.http.post(
      `${this.apiUrl}/approvals/${id}/reject`,
      data,
      { responseType: 'text' }
    );
  }

  // Approval/Rejected comments
  getCommentsByRequestId(requestId: number) {
    return this.http.get(
      `${this.apiUrl}/approvals/comments/${requestId}`
    );
  }

}