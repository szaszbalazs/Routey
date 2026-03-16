import { Component, OnInit, Inject, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { SidebarComponent } from './sidebar/sidebar.component';
import { MapComponent } from './map/map.component';
import { AuthWidgetComponent } from './auth-widget/auth-widget.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [SidebarComponent, MapComponent, AuthWidgetComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {
  selectedRouteForMap: any = null;
  showMap: boolean = false;

  constructor(@Inject(PLATFORM_ID) private platformId: Object) {
    console.log("Adatok forrása: BKK Zrt., CC BY 4.0" + " https://opendata.bkk.hu/data-sources")
    console.log("Router:" + " https://www.opentripplanner.org")
    console.log("Leaflet:" + " https://leafletjs.com/")
    console.log("Topográfiai adatok:" + " https://portal.opentopography.org")
  }

  ngOnInit() {
    if (isPlatformBrowser(this.platformId)) {
      setTimeout(() => {
        this.showMap = true;
      }, 100);
    }
  }

  onSidebarRouteSelected(itinerary: any) {
    this.selectedRouteForMap = itinerary;
  }
  onGpsLocationUpdated(coords: {lat: number, lng: number} | null) {
    console.log("📍 App Component megkapta a GPS jelet a Sidebartól:", coords);

    // ITT KELL SZÓLNI A TÉRKÉPNEK!
    // Attól függően, hogyan éred el a térképet, kétféleképpen nézhet ki:
    
    // MEGOLDÁS A: Ha @ViewChild-al van bekötve a MapComponent:
    // this.mapComponent.updateUserLocationOnMap(coords);

    // MEGOLDÁS B: Ha egy Service-en keresztül kommunikálnak (pl. SideBarMapService):
    // this.sideBarMapService.updateGpsLocation(coords);
  }
}