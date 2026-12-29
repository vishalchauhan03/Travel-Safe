import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { RouterModule } from '@angular/router';
import { TravelRequestService } from '../../Services/travel-request.service';

@Component({
  selector: 'app-travel-request-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterModule
  ],
  templateUrl: './travel-request-form.component.html',
  styleUrls: ['./travel-request-form.component.css']
})
export class TravelRequestFormComponent implements OnInit {

  // Travel request form
  requestForm!: FormGroup;

  // Request details
  requestId = 0;
  isEditMode = false;

  // Popup properties
  showPopup = false;
  popupTitle = '';
  popupMessage = '';
  navigateOnClose = false;


  // Show popup message
  openPopup(title: string, message: string) {
    this.popupTitle = title;
    this.popupMessage = message;
    this.showPopup = true;
  }

  // Close popup
  closePopup() {
    this.showPopup = false;
  }

  // Navigate to dashboard
  goToDashboard() {
    this.showPopup = false;
    this.router.navigate(['/employee']);
  }

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private travelService: TravelRequestService
  ) { }

  ngOnInit(): void {

    this.requestForm = this.fb.group({

      employeeId: [0],
      country: ['', Validators.required],
      travelStartDate: ['', Validators.required],
      travelEndDate: ['', Validators.required],
      purpose: ['', Validators.required],
      riskLevel: ['', Validators.required]
    });

    this.route.params.subscribe(params => {

      if (params['id']) {

        this.requestId = +params['id'];
        this.isEditMode = true;

        this.loadRequest();
      }
    });
  }

  // Get request details by ID
  loadRequest() {
    this.travelService.getById(this.requestId).subscribe((response: any) => {

      this.requestForm.patchValue({
        employeeId: response.employeeId,
        country: response.country,
        travelStartDate: response.travelStartDate,
        travelEndDate: response.travelEndDate,
        purpose: response.purpose,
        riskLevel: response.riskLevel
      });
    });
  }

  // Save travel request
  save() {

    if (this.requestForm.invalid) {
      this.requestForm.markAllAsTouched();
      return;
    }
    if (!this.validateDates()) {
      return;
    }

    const currentUser = JSON.parse(
      localStorage.getItem('currentUser') || '{}'
    );

    console.log('Current User:', currentUser);

    this.requestForm.patchValue({
      employeeId: currentUser.id || currentUser.Id
    });

    console.log('Request Data:', this.requestForm.value);

    // Update existing request
    if (this.isEditMode) {

      this.travelService.update(
        this.requestId,
        this.requestForm.value
      )
        .subscribe({
          next: () => {
            // console.log(response);
            this.openPopup(
              'Success',
              'Travel Request Updated Successfully'
            );
          },
          error: (err) => {
            console.log(err);
            this.openPopup(
              'Error',
              'Unable to update request'
            );
          }
        });
    }
    else {

      // Create new request
      this.travelService.create(this.requestForm.value).subscribe({
        next: (response) => {

          console.log('Create Success', response);
          this.openPopup(
            'Success',
            'Travel Request Created Successfully'
          );
        },
        error: (err) => {
          console.log(err);
          this.openPopup(
            'Error',
            'Unable to create request'
          );
        }
      });
    }
  }

  // Navigate back to dashboard
  back() {
    this.router.navigate(['/employee']);
  }

  // Validate travel dates
  validateDates(): boolean {

    const today = new Date();
    today.setHours(0, 0, 0, 0);

    const startDate = new Date(
      this.requestForm.value.travelStartDate
    );

    const endDate = new Date(
      this.requestForm.value.travelEndDate
    );

    if (startDate < today) {
      this.openPopup(
        'Error',
        "Travel Start Date cannot be earlier than today's date."
      );
      return false;
    }

    if (endDate < startDate) {
      this.openPopup(
        'Error',
        "Travel End Date cannot be earlier than Travel Start Date."
      );
      return false;
    }
    return true;
  }

  // Current date for date picker
  todayDate = new Date().toISOString().split('T')[0];

}
