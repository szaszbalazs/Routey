import { Component, OnDestroy } from '@angular/core'; // Add OnDestroy
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common'; // Import CommonModule for *ngIf and *ngFor
import { SideBarMapServiceService } from '../Services/side-bar-map-service.service';
import { BackendApi, FutarApi } from '../environment';
import { Subject, Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap } from 'rxjs/operators';

@Component({
  selector: 'app-sidebar',
  standalone: true, 
  imports: [FormsModule, CommonModule], 
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.css'
})
export class SidebarComponent implements OnDestroy {
  locations: Map<string, string>;
  startLocation: string = "";
  destination: string = "";
  
  routeyLogo: string = "Routey!";
  BackendApi: BackendApi;
  FutarApi: FutarApi;

  suggestions: any[] = [];
  activeField: 'start' | 'finish' | null = null;
  private searchSubject = new Subject<string>();
  private searchSubscription: Subscription;

  constructor(private sideBarMapService: SideBarMapServiceService) {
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

  //Searchbar két location value "lat,lon" formában -> backend
  //backend route shape-t küld vissza.
  
  updateRouteArray = async () => {
    const locationValues = Array.from(this.locations.values());
    
    const start = locationValues[0]; 
    const end = locationValues[1]; 
    const now = new Date();
    const timeString = now.toLocaleTimeString('en-GB', { hour12: false }); 

    const queryParams = new URLSearchParams({
        startCoords: start,
        endCoords: end,
        clientTime: timeString
    });
    
    await fetch(this.BackendApi.GetRoute("/PlanJourney?" + queryParams.toString()), { method: 'GET' })
        .then(response => {
            if (!response.ok) throw new Error("Network response was not ok");
            return response.json();
        })
        .then(data => console.log(data))
        .catch(err => console.log(err));
}

  ngOnDestroy() {
    this.searchSubscription.unsubscribe();
  }
}