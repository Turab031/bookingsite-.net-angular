import { Component, OnInit, inject } from '@angular/core';
import { ApiService } from '../../services/api.service';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-hotel-detail',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './hotel-detail.component.html',
  styleUrl: './hotel-detail.component.css'
})
export class HotelDetailComponent implements OnInit {
  api = inject(ApiService);
  route = inject(ActivatedRoute);
  router = inject(Router);

  hotel: any;
  loading = true;
  bookingData = { checkIn: '', checkOut: '' };
  bookingToken: string | null = null;
  error: string | null = null;

  ngOnInit() {
    this.route.paramMap.subscribe(params => {
      const id = Number(params.get('id'));
      if (id) {
        this.api.getHotel(id).subscribe({
          next: data => { this.hotel = data; this.loading = false; },
          error: () => this.loading = false
        });
      }
    });
  }

  bookRoom(roomId: number) {
    if (!this.api.isAuthed) {
      this.router.navigate(['/auth']);
      return;
    }
    if (!this.bookingData.checkIn || !this.bookingData.checkOut) {
      this.error = "Please select check-in and check-out dates";
      return;
    }

    this.api.createBooking({ roomId, ...this.bookingData }).subscribe({
      next: (res: any) => {
        this.bookingToken = res.bookingToken;
        this.error = null;
        // Mark locally
        const r = this.hotel.rooms.find((rm: any) => rm.id === roomId);
        if (r) r.isAvailable = false;
      },
      error: (err) => {
        this.error = err.error?.message || "Booking failed";
      }
    });
  }
}
