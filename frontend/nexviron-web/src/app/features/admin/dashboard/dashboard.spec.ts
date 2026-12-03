
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import {
  Router,
  RouterLink,
  RouterLinkActive
} from '@angular/router';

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
    FormsModule,
    RouterLink,
    RouterLinkActive
  ],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class Dashboard {
  today = new Date();

  sidebarOpen = false;
  profileMenuOpen = false;
  searchText = '';

  // Keep false until the real dashboard APIs are integrated.
  dataConnected = false;

  stats: DashboardStats = {
    services: 0,
    projects: 0,
    enquiries: 0,
    applications: 0
  };

  constructor(private readonly router: Router) {}

  toggleSidebar(): void {
    this.sidebarOpen = !this.sidebarOpen;
  }

  closeSidebar(): void {
    this.sidebarOpen = false;
  }

  toggleProfileMenu(): void {
    this.profileMenuOpen = !this.profileMenuOpen;
  }

  closeProfileMenu(): void {
    this.profileMenuOpen = false;
  }

  onSearchChange(): void {
    // Search will be implemented when the admin modules
    // and their API data are connected.
  }

  logout(): void {
    this.closeProfileMenu();
    this.closeSidebar();

    // Temporary navigation only.
    // Integrate the real JWT logout service before production use.
    this.router.navigate(['/admin/login']);
  }
}
