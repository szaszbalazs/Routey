import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FavoritesService } from '../../Services/favorites.service';
import { AuthenticatedButtonsService } from '../../Services/authenticated-buttons.service';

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
  @Output() routeStarted = new EventEmitter<any>();

  currentUserId: string | null = null;

  constructor(
    private favoritesService: FavoritesService,
    private authService: AuthenticatedButtonsService
  ) {
    this.authService.userId$.subscribe(id => this.currentUserId = id);
  }
  
  selectRoute(itinerary: any) {
    this.routeSelected.emit(itinerary);
  }

  startRoute(itinerary: any, event: Event) {
    event.stopPropagation();
    this.routeStarted.emit(itinerary);
  }
  
  saveFavoriteRoute(itinerary: any) {
    if (!this.currentUserId) {
      alert("Kérlek, jelentkezz be a kedvencek mentéséhez!");
      return;
    }

    const routeIdsArray = itinerary.legs
      .filter((leg: any) => leg.mode !== 'WALK' && (leg.routeId || leg.route?.shortName))
      .map((leg: any) => leg.routeId || leg.route?.shortName);
    
    const routeIdsString = routeIdsArray.join(',');

    const displayPathArray = itinerary.legs.map((leg: any) => {
      if (leg.mode === 'WALK') return 'Séta';
      const routeName = leg.route?.shortName || leg.route || '?';
      return `${routeName} (${leg.mode})`;
    });
    
    const displayPathString = displayPathArray.join(' -> ');

    const routeName = prompt("Milyen néven mentsük el ezt az útvonalat?", "Kedvenc útvonalam");
    
    if (routeName) {
      
      const firstLeg = itinerary.legs[0];
      const lastLeg = itinerary.legs[itinerary.legs.length - 1];

      const payload = {
        name: routeName,
        routeIds: routeIdsString,
        displayPath: displayPathString,
        fromLat: firstLeg.from.lat,
        fromLon: firstLeg.from.lon,
        fromName: firstLeg.from.name || "Indulás",
        toLat: lastLeg.to.lat,
        toLon: lastLeg.to.lon,
        toName: lastLeg.to.name || "Érkezés"
      };

      console.log("Ezt küldjük a backendnek:", payload);

      this.favoritesService.addRoute(this.currentUserId, payload).subscribe({
        next: (res) => alert("Sikeresen elmentve a kedvencek közé!"),
        error: (err) => console.error("Hiba mentéskor", err)
      });
    }
  }
  onSelect(itinerary: any) {
    this.routeSelected.emit(itinerary);
  }

  getDurationInMinutes(seconds: number): number {
    return Math.round(seconds / 60);
  }

  formatTime(timestamp: number): string {
    return new Date(timestamp).toLocaleTimeString('hu-HU', { hour: '2-digit', minute: '2-digit' });
  }
  
  getModeName(mode: string): string {
    switch (mode?.toUpperCase()) {
      case 'WALK': return 'Séta';
      case 'BUS': return 'Busz';
      case 'TRAM': return 'Villamos';
      case 'SUBWAY': return 'Metró';
      case 'TROLLEYBUS': return 'Troli';
      case 'RAIL': return 'Vonat';
      case 'FERRY': return 'Hajó';
      case 'BICYCLE': return 'Bicikli';
      default: return mode || 'Ismeretlen';
    }
  }

  getModeIcon(mode: string): string {
    switch (mode?.toUpperCase()) {
      case 'WALK': return '🚶';
      case 'BUS': return '🚌';
      case 'TRAM': return '🚋';
      case 'SUBWAY': return '🚇';
      case 'TROLLEYBUS': return '🚎';
      case 'RAIL': return '🚆';
      case 'FERRY': return '⛴️';
      case 'BICYCLE': return '🚲';
      default: return '📍';
    }
  }
}