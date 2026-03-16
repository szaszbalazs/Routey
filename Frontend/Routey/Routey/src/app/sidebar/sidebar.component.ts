import { Component, OnDestroy, Output, EventEmitter } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { OtpService } from '../Services/otp-service.service';
import { BackendApi, FutarApi } from '../environment';
import { Subject, Subscription, of } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap } from 'rxjs/operators';
import { RouteListComponent } from '../components/route-list/route-list.component';
import { SideBarMapServiceService } from '../Services/side-bar-map-service.service';
import { AuthenticatedButtonsService } from '../Services/authenticated-buttons.service';
import { HttpClient } from '@angular/common/http';
import polyline from '@mapbox/polyline';

@Component({
  selector: 'app-sidebar',
  standalone: true, 
  imports: [FormsModule, CommonModule, RouteListComponent], 
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.css'
})

export class SidebarComponent implements OnDestroy {
  @Output() routeFound = new EventEmitter<any>();
  @Output() gpsLocationUpdated = new EventEmitter<{lat: number, lng: number} | null>();
  locations: Map<string, string>;
  startLocation: string = "";
  destination: string = "";
  foundItineraries: any[] = [];
  
  routeyLogo: string = "Routey!";
  BackendApi: BackendApi;
  FutarApi: FutarApi;

  suggestions: any[] = [];
  activeField: 'start' | 'finish' | null = null;
  private searchSubject = new Subject<string>();
  private searchSubscription: Subscription;

  isUserLoggedIn: boolean = false; 
  private authSubscription!: Subscription;

  activeModal: 'locations' | 'stops' | 'routes' | null = null;
  currentUserId: string | null = null;
  favoriteData: any[] = [];
  isLoadingFavorites = false;

  stopSearchQuery: string = '';
  stopSearchResults: any[] = [];
  private stopSearchSubject = new Subject<string>();
  private stopSearchSubscription!: Subscription;

  myFavLocations: any[] = [];
  myFavStops: any[] = [];
  showFavoritesDropdown: boolean = false;

  activeJourney: any = null;
  gpsTrackingId: number | null = null;
  userMarker: any = null;


  ngOnInit() {
    this.authSubscription = this.authService.userId$.subscribe(id => {
      this.currentUserId = id;
      this.isUserLoggedIn = !!id;

      if (this.currentUserId) {
        this.loadUserFavoritesForDropdown();
      } else {
        this.myFavLocations = [];
        this.myFavStops = [];
      }
    });
    this.stopSearchSubscription = this.stopSearchSubject.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      switchMap((query) => {
        if (!query.trim()) return of([]);
        return this.sideBarMapService.searchStops(query); 
      })
  ).subscribe((results) => {
    this.stopSearchResults = results;
  });
  this.sideBarMapService.favoritesUpdated.subscribe(() => {
      if (this.currentUserId) {
        this.loadUserFavoritesForDropdown();
      }
    });
  }

  constructor(private sideBarMapService: SideBarMapServiceService, private otpService: OtpService, private authService: AuthenticatedButtonsService, private http: HttpClient) {
    this.locations = new Map([["start", this.startLocation], ["finish", this.destination]]);
    this.BackendApi = new BackendApi();
    this.FutarApi = new FutarApi();

    this.searchSubscription = this.searchSubject.pipe(
      debounceTime(300),
      distinctUntilChanged(), 
      switchMap((query) => this.sideBarMapService.searchAddress(query))
    ).subscribe((results) => {
      this.suggestions = results; 
    });
  }
  onInputBlur() {
    setTimeout(() => {
      this.showFavoritesDropdown = false;
    }, 200);
  }
  
  loadUserFavoritesForDropdown() {
    this.http.get<any[]>(`https://localhost:44362/api/Routey/Favorites/${this.currentUserId}/locations`)
      .subscribe({
        next: (res) => {
          console.log("KEDVENC HELYEK BETÖLTVE:", res);
          this.myFavLocations = res;
        },
        error: (err) => console.error("Hiba a helyek lekérésekor:", err)
      });
      
    this.http.get<any[]>(`https://localhost:44362/api/Routey/Favorites/${this.currentUserId}/stops`)
      .subscribe({
        next: (res) => {
          console.log("KEDVENC MEGÁLLÓK BETÖLTVE:", res);
          this.myFavStops = res;
        },
        error: (err) => console.error("Hiba a megállók lekérésekor:", err)
      });
  }

  onStopSearchInput() {
    this.stopSearchSubject.next(this.stopSearchQuery);
  }

  selectAndSaveStop(stop: any) {
    if (!this.currentUserId) return;

    const customName = prompt(`Milyen néven mentsük el ezt a megállót?\n(${stop.name})`, stop.name);

    if (customName) {
      const payload = {
        name: customName,
        stopId: stop.id,
        latitude: stop.lat,
        longitude: stop.lon
      };

      this.http.post(`https://localhost:44362/api/Routey/Favorites/${this.currentUserId}/stops`, payload)
        .subscribe({
          next: () => {
            alert('Megálló sikeresen elmentve!');
            this.stopSearchQuery = '';
            this.stopSearchResults = [];
            this.openModal('stops');
            this.loadUserFavoritesForDropdown();
            this.sideBarMapService.notifyFavoritesChanged();
          },
          error: (err) => console.error('Hiba a megálló mentésekor', err)
        });
    }
  }

  selectFavoriteLocation(fav: any) {
    const coords = `${fav.latitude},${fav.longitude}`;
    
    if (this.activeField === 'start') {
      this.startLocation = fav.name; 
      this.locations.set("start", coords);     
    } else {
      this.destination = fav.name;
      this.locations.set("finish", coords);
    }

    this.activeField = null;
    this.showFavoritesDropdown = false;
  }

  selectFavoriteStop(favStop: any) {
    const coords = `${favStop.latitude},${favStop.longitude}`; 
    
    if (this.activeField === 'start') {
      this.startLocation = favStop.name; 
      this.locations.set("start", coords);     
    } else {
      this.destination = favStop.name;
      this.locations.set("finish", coords);
    }

    this.activeField = null;
    this.showFavoritesDropdown = false;
  }

  openModal(type: 'locations' | 'stops' | 'routes') {
    this.activeModal = type;
    this.favoriteData = [];
    
    if (this.currentUserId) {
      this.isLoadingFavorites = true;
      
      this.http.get<any[]>(`https://localhost:44362/api/Routey/Favorites/${this.currentUserId}/${type}`)
        .subscribe({
          next: (data) => {
            this.favoriteData = data;
            this.isLoadingFavorites = false;
          },
          error: (err) => {
            console.error("Hiba az adatok lekérésekor", err);
            this.isLoadingFavorites = false;
          }
        });
    }
  }

  closeModal() {
    this.activeModal = null;
  }

  onInputFocus(field: 'start' | 'finish', currentValue: string) {
    this.activeField = field;
    if (!currentValue || currentValue.trim() === '') {
      this.showFavoritesDropdown = true;
      this.suggestions = [];
    }
  }

 onInputChange(query: string, field: 'start' | 'finish') {
    this.activeField = field;
    
    if (!query || query.trim() === '') {
      this.showFavoritesDropdown = true;
      this.suggestions = [];
    } else {
      this.showFavoritesDropdown = false;
      this.searchSubject.next(query); 
    }
  }

  selectSuggestion(result: any) {
    const coords = `${result.lat},${result.lon}`;
    
    if (this.activeField === 'start') {
      this.startLocation = result.display_name; 
      this.locations.set("start", coords);     
    } else {
      this.destination = result.display_name;
      this.locations.set("finish", coords);
    }

    this.suggestions = [];
    this.activeField = null;
  }

  selectItemFromModal(item: any) {
    if (this.activeModal === 'routes') {
      
      this.startLocation = item.fromName || item.fromname || "Mentett Kezdőpont";
      this.destination = item.toName || item.toname || "Mentett Végpont";

      const startCoords = `${item.fromLat || item.fromlat},${item.fromLon || item.fromlon}`;
      const endCoords = `${item.toLat || item.tolat},${item.toLon || item.tolon}`;
      
      this.locations.set("start", startCoords);
      this.locations.set("finish", endCoords);

      this.closeModal();

      this.updateRouteArray(item.routeIds || item.routeids);
      
    } 
    else if (this.activeModal === 'locations') {
      this.activeField = 'finish'; 
      this.selectFavoriteLocation(item);
      this.closeModal();
    }
    else if (this.activeModal === 'stops') {
      this.activeField = 'finish'; 
      this.selectFavoriteStop(item);
      this.closeModal();
    }
  }

  searchButtonClick = () => {
    this.updateRouteArray();
  }

  updateRouteArray = (preferredRouteIds?: string) => {
    const startRaw = this.locations.get("start");
    const endRaw = this.locations.get("finish");

    if (!startRaw || !endRaw) return;

    const parseLocationData = (rawData: string): any => {
      if (rawData.includes(',')) {
        const parts = rawData.split(',');
        return { lat: parseFloat(parts[0]), lon: parseFloat(parts[1]) };
      } else {
        return rawData; 
      }
    };

    const fromData = parseLocationData(startRaw);
    const toData = parseLocationData(endRaw);

    this.otpService.planJourney(fromData, toData).subscribe({
      next: (itineraries) => {
        console.log(itineraries, "Útvonalak")
        this.foundItineraries = itineraries;
        if (itineraries.length > 0) {
          this.routeFound.emit(itineraries[0]);
        }
      },
      error: (err) => console.error("Hiba az OTP lekérésnél", err)
    });
  }

  onRouteSelected(selectedItinerary: any) {
    this.routeFound.emit(selectedItinerary);
  }

  onRouteStarted(selectedItinerary: any) {
    this.routeFound.emit(selectedItinerary);
    
    this.activeJourney = selectedItinerary;
    this.startGpsTracking();
  }

  stopJourney() {
    this.activeJourney = null;
    this.stopGpsTracking();
    this.startLocation = '';
    this.destination = '';
    this.locations.set('start', '');
    this.locations.set('finish', '');
    this.foundItineraries = [];
    this.routeFound.emit(null); 
  }

  formatTime(timeValue: any): string {
    if (!timeValue) return '--:--';

    let date: Date;
    if (!isNaN(Number(timeValue)) && String(timeValue).trim() !== '') {
      date = new Date(Number(timeValue));
    } 

    else {
      date = new Date(timeValue);
    }

    if (!isNaN(date.getTime())) {
      return date.toLocaleTimeString('hu-HU', { hour: '2-digit', minute: '2-digit' });
    }

    return String(timeValue);
  }

  startGpsTracking() {
    if ('geolocation' in navigator) {
      this.gpsTrackingId = navigator.geolocation.watchPosition(
        (position) => {
          const lat = position.coords.latitude;
          const lng = position.coords.longitude;
          
          this.sideBarMapService.updateGpsLocation({ lat, lng });
        },
        (error) => console.warn("GPS hiba:", error.message),
        { enableHighAccuracy: true, maximumAge: 10000, timeout: 5000 }
      );
    }
  }

  stopGpsTracking() {
    if (this.gpsTrackingId !== null) {
      navigator.geolocation.clearWatch(this.gpsTrackingId);
      this.gpsTrackingId = null;
      
      this.sideBarMapService.updateGpsLocation(null);
    }
  }

  focusOnLeg(leg: any) {
    this.sideBarMapService.focusOnLeg(leg);
  }


  reportObstacle(leg: any) {
    if (confirm('Biztosan le akarod tiltani ezt a teljes gyalogos szakaszt?')) {
      
      let exactPathPoints: any[] = [];

      if (leg.legGeometry && leg.legGeometry.points) {
        const decoded = polyline.decode(leg.legGeometry.points) as [number, number][];
        
        exactPathPoints = decoded.map(coords => ({
          lat: coords[0],
          lng: coords[1]
        }));
      } 
      else {
        exactPathPoints = [
          { lat: leg.from.lat, lng: leg.from.lon },
          { lat: leg.to.lat, lng: leg.to.lon }
        ];
      }

      console.log("Tiltandó útvonal (részletes pontok) elküldése a backendnek:", exactPathPoints);

      this.sideBarMapService.sendClosurePoints(exactPathPoints).subscribe({
        next: (response) => {
          console.log("Backend válasz:", response);
          alert('Akadály bejelentve! Az OTP gráf hamarosan frissül.');
        },
        error: (err) => {
          console.error("Hiba a beküldésnél:", err);
          alert('Hiba történt a lezárás rögzítésekor!');
        }
      });
    }
  }

  deleteFavorite(itemId: number, event: Event) {
    event.stopPropagation();

    if (!this.currentUserId || !this.activeModal) return;

    if (!confirm('Biztosan törölni szeretnéd ezt a kedvencet?')) return;

    const deleteUrl = `https://localhost:44362/api/Routey/Favorites/${this.currentUserId}/${this.activeModal}/${itemId}`;

    this.http.delete(deleteUrl,{ responseType: 'text' }).subscribe({
      next: () => {
        this.favoriteData = this.favoriteData.filter(fav => fav.id !== itemId);
        this.loadUserFavoritesForDropdown();
      },
      error: (err) => {
        console.error("Hiba a kedvenc törlésekor:", err);
        alert('Nem sikerült törölni a kedvencet.');
      }
    });
  }

  ngOnDestroy() {
    this.searchSubscription.unsubscribe();
    if(this.authSubscription) {
      this.authSubscription.unsubscribe();
    }
    if (this.stopSearchSubscription) this.stopSearchSubscription.unsubscribe();
    this.stopGpsTracking();
  }

  onFavLocationsClick() { this.openModal('locations'); }
  onFavStopsClick() { this.openModal('stops'); }
  onFavRoutesClick() { this.openModal('routes'); }
}