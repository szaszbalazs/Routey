import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-route-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './route-list.component.html',
  styleUrls: ['./route-list.component.css']
})
export class RouteListComponent {
  @Input() itineraries: any[] = [];
  
  @Output() routeSelected = new EventEmitter<any>();

  onSelect(itinerary: any) {
    this.routeSelected.emit(itinerary);
  }

  getDurationInMinutes(seconds: number): number {
    return Math.round(seconds / 60);
  }

  formatTime(timestamp: number): string {
    return new Date(timestamp).toLocaleTimeString('hu-HU', { hour: '2-digit', minute: '2-digit' });
  }
}