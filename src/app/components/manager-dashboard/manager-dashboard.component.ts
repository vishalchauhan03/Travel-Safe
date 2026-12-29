import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { DashboardService } from '../../Services/dashboard.service';
import { ApprovalService } from '../../Services/approval.service';
import { AuthService } from '../../Services/auth.service';
import { FormsModule } from '@angular/forms';
import { HeaderComponent } from '../header/header.component';
import {  FooterComponent } from '../footer/footer.component';
@Component({
  selector: 'app-manager-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, HeaderComponent, FooterComponent],
  templateUrl: './manager-dashboard.component.html',
  styleUrl: './manager-dashboard.component.css'
})
export class ManagerDashboardComponent implements OnInit {

  // Dashboard summary data
  summary: any;

  // Logged-in manager details
  manager: any;

  // Requests list
  requests: any[] = [];

  // Selected request details
  selectedRequestId = 0;
  actionType = '';

  // Manager comments
  comments = '';

  // Popup messages
  popupTitle = '';
  popupMessage = '';

  // Popup controls
  showPopup = false;
  showSuccessPopup = false;

  // Search properties
  searchEmployeeId = '';
  allRequests: any[] = [];
  searchError = '';

  // Status filter
  selectedStatus = 'All';

  //Pagination
  currentPage = 1;
  pageSize = 5;

  constructor(
    private dashboardService: DashboardService,
    private approvalService: ApprovalService,
    private authService: AuthService,
    private router: Router
  ) { }

  ngOnInit(): void {

    // Load manager details
    this.manager = JSON.parse(
      localStorage.getItem('currentUser') || '{}'
    );

    this.loadSummary();
    this.loadRequests();
  }

  // Get dashboard summary
  loadSummary() {
    this.dashboardService.getSummary().subscribe((response) => {
      this.summary = response;
    });
  }

  // Get all travel requests
  loadRequests() {

    this.approvalService.getAllRequests().subscribe((res: any) => {
      console.log(res);
      this.allRequests = res;
      this.requests = res;
    });
  }

  // Open approve popup
  approve(item: any) {

    this.selectedRequestId = item.id;
    this.actionType = 'Approved';
    this.comments = '';
    this.showPopup = true;
  }

  // Open reject popup
  reject(item: any) {

    this.selectedRequestId = item.id;
    this.actionType = 'Rejected';
    this.comments = '';
    this.showPopup = true;
  }

  // Close action popup
  closePopup() {
    this.showPopup = false;
  }

  // Close success popup
  closeSuccessPopup() {
    this.showSuccessPopup = false;
  }

  // Submit approval/rejection
  submitAction() {

    console.log('submit clicked');
    const manager = JSON.parse(
      localStorage.getItem('currentUser') || '{}'
    );

    const request = {
      actionBy: manager.id,
      comments: this.comments
    };

    // Approve request
    if (this.actionType === 'Approved') {

      this.approvalService.approve(this.selectedRequestId, request).subscribe({

        next: (response) => {
          console.log('Approve Success', response);

          this.showPopup = false;
          this.popupTitle = 'Success';
          this.popupMessage = 'Travel Request Approved Successfully';

          this.showSuccessPopup = true;

          this.loadSummary();
          this.loadRequests();
        },
        error: (err) => {
          console.log('Approve Error', err);
        }
      });

    } else {

      // Reject request
      this.approvalService.reject(this.selectedRequestId, request).subscribe({

        next: (response) => {

          console.log('Reject Success', response);

          this.showPopup = false;
          this.popupTitle = 'Success';

          this.popupMessage = 'Travel Request Rejected Successfully';

          this.showSuccessPopup = true;

          this.loadSummary();
          this.loadRequests();
        },
        error: (err) => {
          console.log('Reject Error', err);
        }
      });
    }
  }

  // Logout manager
  // logout() {
  //   localStorage.clear();
  //   this.router.navigate(['/']);
  // }
  logout() {
    const userId = Number(localStorage.getItem('userId'));
    this.authService
      .logout(userId)
      .subscribe(() => {

        localStorage.clear();
        this.router.navigate(['/login']);
      });
  }

  // Search requests
  searchRequests() {

    let filteredRequests = this.allRequests;
    this.searchError = '';

    // Employee Id Validation

    if (this.searchEmployeeId) {
      const pattern = /^[0-9]+$/;

      if (!pattern.test(this.searchEmployeeId)) {

        this.searchError = 'Please enter a valid Employee ID (numbers only).';
        this.requests = [];

        return;
      }
      const employeeId = Number(this.searchEmployeeId);

      filteredRequests = filteredRequests.filter(
        x => x.employeeId === employeeId
      );
    }

    // Status Filter
    if (this.selectedStatus !== 'All') {

      filteredRequests = filteredRequests.filter(
        x => x.status === this.selectedStatus
      );
    }
    this.requests = filteredRequests;
  }

  // Reset search filters
  clearSearch() {
    this.searchEmployeeId = '';
    this.selectedStatus = 'All';
    this.searchError = '';
    this.requests = this.allRequests;
  }

  get totalPages(): number {
    return Math.ceil(this.requests.length / this.pageSize);
  }

  get paginatedRequests() {
    const startIndex =
      (this.currentPage - 1) * this.pageSize;

    return this.requests.slice(
      startIndex,
      startIndex + this.pageSize
    );
  }

  goToFirstPage() {
    this.currentPage = 1;
  }

  goToLastPage() {
    this.currentPage = this.totalPages;
  }

  nextPage() {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
    }

  }

  previousPage() {
    if (this.currentPage > 1) {
      this.currentPage--;
    }
  }

  get startRecord(): number {
    if (this.requests.length === 0) {
      return 0;
    }
    return (this.currentPage - 1) * this.pageSize + 1;
  }

  get endRecord(): number {
    return Math.min(
      this.currentPage * this.pageSize,
      this.requests.length
    );
  }
}