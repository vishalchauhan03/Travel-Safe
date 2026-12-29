import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { TravelRequestService } from '../../Services/travel-request.service';
import { ApprovalService } from '../../Services/approval.service';
import { HeaderComponent } from '../header/header.component';
import { FooterComponent } from '../footer/footer.component';
import { AuthService } from '../../Services/auth.service';

@Component({
  selector: 'app-employee-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule, HeaderComponent, FooterComponent],
  templateUrl: './employee-dashboard.component.html',
  styleUrls: ['./employee-dashboard.component.css']
})
export class EmployeeDashboardComponent implements OnInit {

  // Employee travel requests
  requests: any[] = [];

  // Logged-in user details
  user: any;

  // Popup properties
  showPopup = false;
  popupTitle = '';
  popupMessage = '';
  deleteId = 0;

  // For pagination
  currentPage = 1;
  pageSize = 5;

  // For commnents
  showCommentsPopup = false;
  managerComments = '';
  approvalStatus = '';

  constructor(
    private service: TravelRequestService,
    private approvalService: ApprovalService,
    private authService: AuthService,
    private router: Router
  ) { }


  ngOnInit() {
    console.log('Employee Dashboard Loaded');
    this.user = JSON.parse(
      localStorage.getItem('currentUser') || '{}'
    );

    this.loadRequests();
  }

  // Get employee travel requests
  loadRequests() {

    this.service.getAll().subscribe((response: any) => {

      this.requests = response.filter(
        (x: any) => x.employeeId === this.user.id
      );
    });
  }

  // Delete travel request
  deleteRequest(id: number) {

    this.service.delete(id).subscribe(() => {

      alert('Deleted Successfully');
      this.loadRequests();

    });
  }

  // Logout user
  // logout() {

  //   localStorage.clear();
  //   this.router.navigate(['/']);
  // }
  logout() {

    const userId = Number(localStorage.getItem('userId'));
    console.log('UserId:', userId);

    this.authService
      .logout(userId).subscribe({
        next: () => {

          localStorage.clear();
          this.router.navigate(['/login']);
        },
        error: (err) => {
          console.error(err);
        }
      });
  }

  // Open delete confirmation popup
  openDeletePopup(id: number) {

    this.deleteId = id;

    this.popupTitle = 'Delete Request';
    this.popupMessage = 'Are you sure you want to delete this travel request?';

    this.showPopup = true;

  }

  // Close popup
  closePopup() {

    this.showPopup = false;

  }

  // Confirm delete action
  confirmDelete() {

    this.service.delete(this.deleteId).subscribe({
      next: () => {

        this.popupTitle = 'Success';
        this.popupMessage = 'Travel Request Deleted Successfully';

        this.loadRequests();

      },
      error: () => {

        this.popupTitle = 'Error';
        this.popupMessage = 'Unable to Delete Travel Request';
      }
    });
  }

  // Pagination methods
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

  // for view comments
  viewComments(requestId: number) {

    this.approvalService.getCommentsByRequestId(requestId).subscribe((response: any) => {

      this.managerComments = response?.comments || '';
      this.approvalStatus = response?.status || '';

      this.showCommentsPopup = true;
    });
  }
}
