import { Component, OnDestroy, Output, EventEmitter } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { OtpService } from '../Services/otp-service.service';
import { BackendApi, FutarApi } from '../environment';
import { Subject, Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap } from 'rxjs/operators';
import { RouteListComponent } from '../components/route-list/route-list.component';
import { SideBarMapServiceService } from '../Services/side-bar-map-service.service';
import { AuthenticatedButtonsService } from '../Services/authenticated-buttons.service';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-sidebar',
  standalone: true, 
  imports: [FormsModule, CommonModule, RouteListComponent], 
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.css'
})

export class SidebarComponent implements OnDestroy {
  @Output() routeFound = new EventEmitter<any>();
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


  ngOnInit() {
    this.authSubscription = this.authService.userId$.subscribe(id => {
    this.currentUserId = id;
    this.isUserLoggedIn = !!id;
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

  onInputChange(query: string, field: 'start' | 'finish') {
    this.activeField = field;
    this.searchSubject.next(query); 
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

  searchButtonClick = () => {
    this.updateRouteArray();
  }

  updateRouteArray = () => {
    const startParts = this.locations.get("start")?.split(',') || [];
    const endParts = this.locations.get("finish")?.split(',') || [];

    if (startParts.length < 2 || endParts.length < 2) return;

    const from = { lat: parseFloat(startParts[0]), lon: parseFloat(startParts[1]) };
    const to = { lat: parseFloat(endParts[0]), lon: parseFloat(endParts[1]) };

    this.otpService.planJourney(from, to).subscribe({
      next: (itineraries) => {
        console.log("útvonalak:", itineraries);
        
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

  ngOnDestroy() {
    this.searchSubscription.unsubscribe();
    if(this.authSubscription) {
      this.authSubscription.unsubscribe();
    }
  }

  onFavLocationsClick() { this.openModal('locations'); }
  onFavStopsClick() { this.openModal('stops'); }
  onFavRoutesClick() { this.openModal('routes'); }
}