import { Component, OnDestroy, Output, EventEmitter } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { OtpService } from '../Services/otp-service.service';
import { BackendApi, environment, FutarApi } from '../environment';
import { Subject, Subscription, of, interval } from 'rxjs';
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
  styleUrl: './sidebar.component.css',
})
export class SidebarComponent implements OnDestroy {
  @Output() routeFound = new EventEmitter<any>();
  @Output() gpsLocationUpdated = new EventEmitter<{
    lat: number;
    lng: number;
  } | null>();
  locations: Map<string, string>;
  startLocation: string = '';
  destination: string = '';
  foundItineraries: any[] = [];

  routeyLogo: string = 'Routey!';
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

  Math = Math;
  private realTimeSub!: Subscription;

  timeMode: 'DEPARTURE' | 'ARRIVAL' = 'DEPARTURE';
  selectedDate: string = '';
  selectedTime: string = '';

  isSidebarOpen: boolean = false;

  missedConnectionAlert: string | null = null;

  ngOnInit() {
    const now = new Date();
    this.selectedDate = now.toISOString().split('T')[0];
    this.selectedTime = now.toLocaleTimeString('en-GB', {
      hour: '2-digit',
      minute: '2-digit',
    });

    this.authSubscription = this.authService.userId$.subscribe((id) => {
      this.currentUserId = id;
      this.isUserLoggedIn = !!id;

      if (this.currentUserId) {
        this.loadUserFavoritesForDropdown();
      } else {
        this.myFavLocations = [];
        this.myFavStops = [];
      }
    });
    this.stopSearchSubscription = this.stopSearchSubject
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        switchMap((query) => {
          if (!query.trim()) return of([]);
          return this.otpService.searchStopsOTP(query);
        }),
      )
      .subscribe((results) => {
        this.stopSearchResults = results;
      });
    this.sideBarMapService.favoritesUpdated.subscribe(() => {
      if (this.currentUserId) {
        this.loadUserFavoritesForDropdown();
      }
    });

    this.sideBarMapService.setRoutePoint$.subscribe((point) => {
      const coords = `${point.lat},${point.lng}`;

      const exactName = point.name;

      if (point.type === 'start') {
        this.startLocation = exactName;
        this.locations.set('start', coords);
      } else {
        this.destination = exactName;
        this.locations.set('finish', coords);
      }
      if (window.innerWidth <= 768 && !this.isSidebarOpen) {
        this.toggleSidebar();
      }
    });
  }

  constructor(
    private sideBarMapService: SideBarMapServiceService,
    private otpService: OtpService,
    private authService: AuthenticatedButtonsService,
    private http: HttpClient,
  ) {
    this.locations = new Map([
      ['start', this.startLocation],
      ['finish', this.destination],
    ]);
    this.BackendApi = new BackendApi();
    this.FutarApi = new FutarApi();

    this.searchSubscription = this.searchSubject
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        switchMap((query) => this.sideBarMapService.searchAddress(query)),
      )
      .subscribe((results) => {
        this.suggestions = results;
      });
  }

  toggleSidebar() {
    this.isSidebarOpen = !this.isSidebarOpen;

    setTimeout(() => {
      window.dispatchEvent(new Event('resize'));
    }, 300);
  }

  getModeName(mode: string): string {
    switch (mode?.toUpperCase()) {
      case 'WALK':
        return 'Séta';
      case 'BUS':
        return 'Busz';
      case 'TRAM':
        return 'Villamos';
      case 'SUBWAY':
        return 'Metró';
      case 'TROLLEYBUS':
        return 'Troli';
      case 'RAIL':
        return 'Vonat';
      case 'FERRY':
        return 'Hajó';
      case 'BICYCLE':
        return 'Bicikli';
      default:
        return mode || 'Ismeretlen';
    }
  }

  getModeIcon(mode: string): string {
    switch (mode?.toUpperCase()) {
      case 'WALK':
        return '🚶';
      case 'BUS':
        return '🚌';
      case 'TRAM':
        return '🚋';
      case 'SUBWAY':
        return '🚇';
      case 'TROLLEYBUS':
        return '🚎';
      case 'RAIL':
        return '🚆';
      case 'FERRY':
        return '⛴️';
      case 'BICYCLE':
        return '🚲';
      default:
        return '📍';
    }
  }

  swapLocations() {
    const tempName = this.startLocation;
    this.startLocation = this.destination;
    this.destination = tempName;

    const startCoords = this.locations.get('start') || '';
    const finishCoords = this.locations.get('finish') || '';

    this.locations.set('start', finishCoords);
    this.locations.set('finish', startCoords);

    this.activeField = null;
    this.showFavoritesDropdown = false;
    this.suggestions = [];
  }

  checkForMissedConnection() {
    if (!this.activeJourney || !this.activeJourney.legs) return;

    let accumulatedDelay = 0;

    for (let i = 0; i < this.activeJourney.legs.length; i++) {
      const leg = this.activeJourney.legs[i];

      if (leg.mode !== 'WALK') {
        const scheduledDeparture = leg.startTime || leg.start;
        const actualDeparture =
          scheduledDeparture +
          (leg.departureDelay ? leg.departureDelay * 1000 : 0);

        if (i > 0) {
          const previousLeg = this.activeJourney.legs[i - 1];
          const scheduledPreviousArrival =
            previousLeg.endTime || previousLeg.end;

          const actualPreviousArrival =
            scheduledPreviousArrival + accumulatedDelay * 1000;

          if (actualPreviousArrival > actualDeparture) {
            const currentVehicle = leg.route?.shortName || leg.mode;
            this.missedConnectionAlert = `A korábbi késések miatt valószínűleg nem éred el a(z) ${currentVehicle} járatot. Érdemes újratervezni!`;
            return;
          }
        }

        accumulatedDelay = leg.arrivalDelay || 0;
      }
    }

    this.missedConnectionAlert = null;
  }

  replanDueToDelay() {
    this.missedConnectionAlert = null;
    this.useCurrentLocation();
    setTimeout(() => {
      this.searchButtonClick();
    }, 500);
  }

 async resolveAddressesForFavorites(favorites: any[]) {
    for (const item of favorites) {
      try {
        const geoData = await this.sideBarMapService.reverseGeocoding(
          item.latitude,
          item.longitude,
        );

        item.resolvedAddress = geoData.display_name;

        await new Promise(resolve => setTimeout(resolve, 1100));

      } catch (err) {
        console.warn('Nem sikerült feloldani a címet:', item.name);
        item.resolvedAddress = `${Number(item.latitude).toFixed(4)}, ${Number(item.longitude).toFixed(4)}`;
      }
    }
  }

  onInputBlur() {
    setTimeout(() => {
      this.showFavoritesDropdown = false;
    }, 200);
  }

  loadUserFavoritesForDropdown() {
    this.http
      .get<
        any[]
      >(`${environment.backendUrl}Favorites/${this.currentUserId}/locations`)
      .subscribe({
        next: (res) => {
          console.log('KEDVENC HELYEK BETÖLTVE:', res);
          this.myFavLocations = res;
          this.resolveAddressesForFavorites(this.myFavLocations);
        },
        error: (err) => console.error('Hiba a helyek lekérésekor:', err),
      });

    this.http
      .get<
        any[]
      >(`${environment.backendUrl}Favorites/${this.currentUserId}/stops`)
      .subscribe({
        next: (res) => {
          console.log('KEDVENC MEGÁLLÓK BETÖLTVE:', res);
          this.myFavStops = res;
          this.resolveAddressesForFavorites(this.myFavStops);
        },
        error: (err) => console.error('Hiba a megállók lekérésekor:', err),
      });
  }

  onStopSearchInput() {
    this.stopSearchSubject.next(this.stopSearchQuery);
  }

  selectAndSaveStop(stop: any) {
    if (!this.currentUserId) return;

    const customName = prompt(
      `Milyen néven mentsük el ezt a megállót?\n(${stop.name})`,
      stop.name,
    );

    if (customName) {
      const payload = {
        name: customName,
        stopId: stop.id,
        latitude: stop.lat,
        longitude: stop.lon,
      };

      this.http
        .post(
          `${environment.backendUrl}Favorites/${this.currentUserId}/stops`,
          payload,
        )
        .subscribe({
          next: () => {
            alert('Megálló sikeresen elmentve!');
            this.stopSearchQuery = '';
            this.stopSearchResults = [];
            this.openModal('stops');
            this.loadUserFavoritesForDropdown();
            this.sideBarMapService.notifyFavoritesChanged();
          },
          error: (err) => console.error('Hiba a megálló mentésekor', err),
        });
    }
  }

  selectFavoriteLocation(fav: any) {
    const coords = `${fav.latitude},${fav.longitude}`;

    if (this.activeField === 'start') {
      this.startLocation = fav.name;
      this.locations.set('start', coords);
    } else {
      this.destination = fav.name;
      this.locations.set('finish', coords);
    }

    this.activeField = null;
    this.showFavoritesDropdown = false;
  }

  selectFavoriteStop(favStop: any) {
    const coords = `${favStop.latitude},${favStop.longitude}`;

    if (this.activeField === 'start') {
      this.startLocation = favStop.name;
      this.locations.set('start', coords);
    } else {
      this.destination = favStop.name;
      this.locations.set('finish', coords);
    }

    this.activeField = null;
    this.showFavoritesDropdown = false;
  }

  openModal(type: 'locations' | 'stops' | 'routes') {
    this.activeModal = type;
    this.favoriteData = [];

    if (this.currentUserId) {
      this.isLoadingFavorites = true;

      this.http
        .get<
          any[]
        >(`${environment.backendUrl}Favorites/${this.currentUserId}/${type}`)
        .subscribe({
          next: (data) => {
            this.favoriteData = data;
            this.isLoadingFavorites = false;
          },
          error: (err) => {
            console.error('Hiba az adatok lekérésekor', err);
            this.isLoadingFavorites = false;
          },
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
      this.locations.set('start', coords);
    } else {
      this.destination = result.display_name;
      this.locations.set('finish', coords);
    }

    this.suggestions = [];
    this.activeField = null;
  }

  selectItemFromModal(item: any) {
    if (this.activeModal === 'routes') {
      this.startLocation =
        item.fromName || item.fromname || 'Mentett Kezdőpont';
      this.destination = item.toName || item.toname || 'Mentett Végpont';

      const startCoords = `${item.fromLat || item.fromlat},${item.fromLon || item.fromlon}`;
      const endCoords = `${item.toLat || item.tolat},${item.toLon || item.tolon}`;

      this.locations.set('start', startCoords);
      this.locations.set('finish', endCoords);

      this.closeModal();

      this.updateRouteArray(item.routeIds || item.routeids);
    } else if (this.activeModal === 'locations') {
      this.activeField = 'finish';
      this.selectFavoriteLocation(item);
      this.closeModal();
    } else if (this.activeModal === 'stops') {
      this.activeField = 'finish';
      this.selectFavoriteStop(item);
      this.closeModal();
    }
  }

  searchButtonClick = () => {
    this.updateRouteArray();
  };

  updateRouteArray = (preferredRouteIds?: string) => {
    const startRaw = this.locations.get('start');
    const endRaw = this.locations.get('finish');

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

    const isArrival = this.timeMode === 'ARRIVAL';

    let userPrefs = this.authService.getUserPreferences() || {
      walkSpeed: 1.33,
      maxWalkDistance: 1500,
      maxTransfers: 3,
      wheelChair: false
    };

    this.otpService
      .planJourney(
        fromData,
        toData,
        this.selectedDate,
        this.selectedTime,
        isArrival,
        userPrefs
      )
      .subscribe({
        next: (itineraries) => {
          
          itineraries.forEach((it: any) => {
            let tooltipParts = [];
            
            if (it.walkDistance > userPrefs.maxWalkDistance) {
              tooltipParts.push(`🚶 Séta: ${Math.round(it.walkDistance)}m (Preferált max: ${userPrefs.maxWalkDistance}m)`);
            }
            
            const transfers = Math.max(0, it.legs.filter((l: any) => l.mode !== 'WALK').length - 1);
            if (transfers > userPrefs.maxTransfers) {
              tooltipParts.push(`🔄 Átszállás: ${transfers} db (Preferált max: ${userPrefs.maxTransfers} db)`);
            }

            if (tooltipParts.length > 0) {
              it.matchTooltip = "Eltérések a profilodtól:\n" + tooltipParts.join('\n');
            } else {
              it.matchTooltip = "Tökéletesen megfelel a beállításaidnak! ✅";
            }
          });

          console.log(itineraries, 'Útvonalak a generált tooltippel');
          this.foundItineraries = itineraries;
          if (itineraries.length > 0) {
            this.routeFound.emit(itineraries[0]);
          }
        },
        error: (err) => console.error('Hiba az OTP lekérésnél', err),
      });
  };

  resetToCurrentTime() {
    const now = new Date();
    this.selectedDate = now.toISOString().split('T')[0];
    this.selectedTime = now.toLocaleTimeString('en-GB', {
      hour: '2-digit',
      minute: '2-digit',
    });
    this.timeMode = 'DEPARTURE';
  }

  onRouteSelected(selectedItinerary: any) {
    this.routeFound.emit(selectedItinerary);
  }

  onRouteStarted(selectedItinerary: any) {
    this.startRealTimeUpdates();
    this.routeFound.emit(selectedItinerary);
    this.activeJourney = selectedItinerary;
    this.startGpsTracking();
  }

  stopJourney() {
    this.activeJourney = null;
    this.stopGpsTracking();
    /* 
    this.startLocation = '';
    this.destination = '';
    this.locations.set('start', '');
    this.locations.set('finish', '');
    this.foundItineraries = [];
    this.routeFound.emit(null); 
    */
    this.stopRealTimeUpdates();
  }

  formatTime(timeValue: any): string {
    if (!timeValue) return '--:--';

    let date: Date;
    if (!isNaN(Number(timeValue)) && String(timeValue).trim() !== '') {
      date = new Date(Number(timeValue));
    } else {
      date = new Date(timeValue);
    }

    if (!isNaN(date.getTime())) {
      return date.toLocaleTimeString('hu-HU', {
        hour: '2-digit',
        minute: '2-digit',
      });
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
        (error) => console.warn('GPS hiba:', error.message),
        { enableHighAccuracy: true, maximumAge: 10000, timeout: 5000 },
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
        const decoded = polyline.decode(leg.legGeometry.points) as [
          number,
          number,
        ][];

        exactPathPoints = decoded.map((coords) => ({
          lat: coords[0],
          lng: coords[1],
        }));
      } else {
        exactPathPoints = [
          { lat: leg.from.lat, lng: leg.from.lon },
          { lat: leg.to.lat, lng: leg.to.lon },
        ];
      }

      console.log(
        'Tiltandó útvonal (részletes pontok) elküldése a backendnek:',
        exactPathPoints,
      );

      this.sideBarMapService.sendClosurePoints(exactPathPoints).subscribe({
        next: (response) => {
          console.log('Backend válasz:', response);
          alert('Akadály bejelentve! Az OTP gráf hamarosan frissül.');
        },
        error: (err) => {
          console.error('Hiba a beküldésnél:', err);
          alert('Hiba történt a lezárás rögzítésekor!');
        },
      });
    }
  }

  deleteFavorite(itemId: number, event: Event) {
    event.stopPropagation();

    if (!this.currentUserId || !this.activeModal) return;

    if (!confirm('Biztosan törölni szeretnéd ezt a kedvencet?')) return;

    const deleteUrl = `${environment.backendUrl}Favorites/${this.currentUserId}/${this.activeModal}/${itemId}`;

    this.http.delete(deleteUrl, { responseType: 'text' }).subscribe({
      next: () => {
        this.favoriteData = this.favoriteData.filter(
          (fav) => fav.id !== itemId,
        );
        this.loadUserFavoritesForDropdown();
      },
      error: (err) => {
        console.error('Hiba a kedvenc törlésekor:', err);
        alert('Nem sikerült törölni a kedvencet.');
      },
    });
  }

  startRealTimeUpdates() {
    this.realTimeSub = interval(60000).subscribe(() => {
      if (!this.activeJourney) return;

      this.activeJourney.legs.forEach((leg: any) => {
        if (leg.mode !== 'WALK' && leg.trip && leg.trip.gtfsId) {
          this.otpService.getTripDelay(leg.trip.gtfsId).subscribe({
            next: (tripData) => {
              if (tripData && tripData.stoptimes) {
                const myStop = tripData.stoptimes.find(
                  (st: any) => st.stop.name === leg.from.name,
                );

                if (myStop && myStop.realtimeState === 'UPDATED') {
                  leg.realTime = true;
                  leg.departureDelay = myStop.departureDelay;
                  leg.arrivalDelay = myStop.arrivalDelay;

                  console.log(
                    `[Élő adat] ${leg.route?.shortName || leg.mode} késése frissítve: ${myStop.departureDelay} mp`,
                  );

                  this.checkForMissedConnection();
                }
              }
            },
            error: (err) =>
              console.error(`Hiba a(z) ${leg.trip.id} frissítésekor:`, err),
          });
        }
      });
    });
  }

  useCurrentLocation() {
    if ('geolocation' in navigator) {
      navigator.geolocation.getCurrentPosition(
        (position) => {
          const lat = position.coords.latitude;
          const lng = position.coords.longitude;
          const coords = `${lat},${lng}`;

          this.startLocation = 'Jelenlegi pozícióm';

          this.locations.set('start', coords);

          this.activeField = null;
          this.showFavoritesDropdown = false;
        },
        (error) => {
          console.warn('GPS hiba:', error.message);
          alert(
            'Nem sikerült lekérni a pozíciódat. Kérlek, engedélyezd a böngészőben a helyhozzáférést!',
          );
        },
        { enableHighAccuracy: true, timeout: 5000, maximumAge: 0 },
      );
    } else {
      alert('A te böngésződ vagy eszközöd nem támogatja a helymeghatározást.');
    }
  }

  stopRealTimeUpdates() {
    if (this.realTimeSub) {
      this.realTimeSub.unsubscribe();
    }
  }

  setFavoriteAs(item: any, field: 'start' | 'finish') {
    const coords = `${item.latitude},${item.longitude}`;

    if (field === 'start') {
      this.startLocation = item.name;
      this.locations.set('start', coords);
    } else {
      this.destination = item.name;
      this.locations.set('finish', coords);
    }

    this.closeModal();
  }

  replanFromLeg(leg: any, event: Event) {
    event.stopPropagation();

    if (
      !confirm(
        `Biztosan újratervezed az utat ettől a megállótól?\n(${leg.from.name})`,
      )
    ) {
      return;
    }

    const newStartCoords = `${leg.from.lat},${leg.from.lon}`;
    this.startLocation = leg.from.name;
    this.locations.set('start', newStartCoords);

    this.activeJourney = null;
    this.stopRealTimeUpdates();

    this.searchButtonClick();
  }

  parseLocationData(rawData: string): any {
    if (rawData.includes(',')) {
      const parts = rawData.split(',');
      return { lat: parseFloat(parts[0]), lon: parseFloat(parts[1]) };
    } else {
      return rawData;
    }
  }

  ngOnDestroy() {
    this.searchSubscription.unsubscribe();
    if (this.authSubscription) {
      this.authSubscription.unsubscribe();
    }
    if (this.stopSearchSubscription) this.stopSearchSubscription.unsubscribe();
    this.stopGpsTracking();
    this.stopRealTimeUpdates();
  }

  onFavLocationsClick() {
    this.openModal('locations');
  }
  onFavStopsClick() {
    this.openModal('stops');
  }
  onFavRoutesClick() {
    this.openModal('routes');
  }
}
