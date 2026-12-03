
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

interface DashboardStats {
  services: number;
  projects: number;
  enquiries: number;
  applications: number;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink
  ],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class Dashboard {
  today: Date = new Date();

  // API integration होईपर्यंत actual data उपलब्ध नाही.
  dataConnected = false;

  stats: DashboardStats = {
    services: 0,
    projects: 0,
    enquiries: 0,
    applications: 0
  };
}
