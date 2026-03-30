import { Component, OnInit, HostListener, OnDestroy, Input, Inject, PLATFORM_ID } from '@angular/core';
import { CommonModule, isPlatformBrowser } from '@angular/common';
import * as L from 'leaflet'
import { HttpClient } from '@angular/common/http';
import { AuthenticatedButtonsService } from '../Services/authenticated-buttons.service';

//Leaflet missing icon fix:
const iconRetinaUrl = 'https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon-2x.png';
const iconUrl = 'https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon.png';
const shadowUrl = 'https://unpkg.com/leaflet@1.9.4/dist/images/marker-shadow.png';
const iconDefault = L.icon({
  iconRetinaUrl,
  iconUrl,
  shadowUrl,
  iconSize: [25, 41],
  iconAnchor: [12, 41],
  popupAnchor: [1, -34],
  tooltipAnchor: [16, -28],
  shadowSize: [41, 41]
});
L.Marker.prototype.options.icon = iconDefault;

import { ShapePoint } from '../map/types/types';
import rawShapes from '../test_data/58_test_shape.json'
import * as polyline from '@mapbox/polyline';
import { Subscription } from 'rxjs';
import { SideBarMapServiceService } from '../Services/side-bar-map-service.service';
import { environment } from '../environment';

@Component({
  selector: 'app-map',
  imports: [CommonModule],
  standalone: true,
  templateUrl: './map.component.html',
  styleUrl: './map.component.css'
})
export class MapComponent implements OnInit, OnDestroy {
  popup: any;
  lastLatLng: any;
  map: any;
  currentMarker: any;

  routeLayerGroup!: L.FeatureGroup; 
  routeSubscription!: Subscription;

  isEditMode: boolean = false;
  closurePoints: any[] = [];
  closureMarkers: any[] = [];
  closureLine: any = null;

  private _pendingItinerary: any = null;

  currentUserId: string | null = null;
  myLocationMarker: L.Marker | null = null;

  existingClosuresLayer!: L.FeatureGroup;

  @Input() set routeToDraw(itinerary: any) {
    if (!itinerary) return;
    
    if (isPlatformBrowser(this.platformId)) {
      if (this.routeLayerGroup) {
        this.drawItinerary(itinerary);
      } else {
        this._pendingItinerary = itinerary;
      }
    }
  }

  constructor(
    private sideBarMapService: SideBarMapServiceService,
    private authService: AuthenticatedButtonsService,
    private http: HttpClient,
    @Inject(PLATFORM_ID) private platformId: Object) {}

  ngOnInit(): void {
    if (isPlatformBrowser(this.platformId)) {
      this.configmap();
      this.routeLayerGroup = L.featureGroup().addTo(this.map);
      this.existingClosuresLayer = L.featureGroup().addTo(this.map);
      
      if (this._pendingItinerary) {
        this.drawItinerary(this._pendingItinerary);
        this._pendingItinerary = null;
      }
    }
    if (isPlatformBrowser(this.platformId)) {
      this.authService.userId$.subscribe(id => this.currentUserId = id);
    }
    this.sideBarMapService.gpsLocation$.subscribe(coords => {
      
      if (!coords) {
        if (this.myLocationMarker) {
          this.map.removeLayer(this.myLocationMarker);
          this.myLocationMarker = null;
        }
        return;
      }

      if (this.myLocationMarker) {
        this.myLocationMarker.setLatLng([coords.lat, coords.lng]);
      } 
      else {
        this.myLocationMarker = L.marker([coords.lat, coords.lng])
          .addTo(this.map)
          .bindPopup('📍 Itt vagyok most!')
          .openPopup();
          
        this.map.setView([coords.lat, coords.lng], 16);
      }
    });
    this.sideBarMapService.focusLeg$.subscribe(leg => {

      if (!leg) return;

      try {
        if (leg.legGeometry && leg.legGeometry.points) {
          const decodedCoordinates = polyline.decode(leg.legGeometry.points) as [number, number][];
          const poly = L.polyline(decodedCoordinates);
          
          this.map.fitBounds(poly.getBounds(), { 
            padding: [50, 50],
            maxZoom: 17,
            animate: true,
            duration: 0.5
          });
        } 
        else if (leg.from && leg.to) {
          const fromLat = leg.from.lat || leg.from.latitude;
          const fromLon = leg.from.lon || leg.from.longitude;
          const toLat = leg.to.lat || leg.to.latitude;
          const toLon = leg.to.lon || leg.to.longitude;

          if (fromLat && fromLon && toLat && toLon) {
            const bounds = L.latLngBounds([fromLat, fromLon], [toLat, toLon]);
            this.map.fitBounds(bounds, { padding: [50, 50], maxZoom: 17, animate: true });
          } else {
            console.warn("Nincsenek meg a koordináták a zoomoláshoz!");
          }
        }
      } catch (err) {
        console.error("Hiba történt a rázoomolás közben:", err);
      }
    });
  }

  updateUserLocationOnMap(coords: {lat: number, lng: number} | null) {
    if (!coords) {
      if (this.myLocationMarker) {
        this.map.removeLayer(this.myLocationMarker);
        this.myLocationMarker = null;
      }
      return;
    }

    if (this.myLocationMarker) {
      this.myLocationMarker.setLatLng([coords.lat, coords.lng]);
    } 
    else {
      this.myLocationMarker = L.marker([coords.lat, coords.lng])
        .addTo(this.map)
        .bindPopup('Itt vagyok!')
        .openPopup();
      
      this.map.setView([coords.lat, coords.lng], 16);
    }
  }

  clearClosureSelection() {
    this.closurePoints = [];
    this.closureMarkers.forEach(m => this.map.removeLayer(m));
    this.closureMarkers = [];
    
    if (this.closureLine) {
      this.map.removeLayer(this.closureLine);
      this.closureLine = null;
    }
  }

  toggleEditMode() {
    this.isEditMode = !this.isEditMode;
    if (!this.isEditMode) {
      this.clearClosureSelection();
      this.existingClosuresLayer.clearLayers();
    } else {
      this.loadExistingClosures();
    }
  }

  loadExistingClosures() {
    this.sideBarMapService.getClosures().subscribe({
      next: (closures) => {
        this.drawExistingClosures(closures);
      },
      error: (err) => console.error("Hiba a lezárások betöltésekor", err)
    });
  }

  drawExistingClosures(closures: any[]) {
    this.existingClosuresLayer.clearLayers();
    
    closures.forEach(closure => {
      // 1. Koordináták átalakítása Leaflet formátumba
      const coords = closure.coordinates.map((c: any) => [c.lat, c.lng] as [number, number]);
      
      // 2. Piros, szaggatott vonal létrehozása
      const poly = L.polyline(coords, { 
        color: 'red', 
        weight: 6, 
        dashArray: '10, 10'
      });

      poly.on('click', (e: any) => {
        L.DomEvent.stopPropagation(e);
        
        if (confirm('Biztosan törölni szeretnéd ezt az útzárat?')) {
          this.sideBarMapService.deleteClosure(closure.wayId).subscribe({
            next: () => {
              alert('Lezárás sikeresen törölve! A térkép frissül.');
              this.existingClosuresLayer.removeLayer(poly); // Azonnal levesszük a térképről
            },
            error: (err) => alert('Hiba a törlés során!')
          });
        }
      });

      this.existingClosuresLayer.addLayer(poly);
    });
  }

  onRouteClick(e: any) {
    if (!this.isEditMode) return;
    
    L.DomEvent.stopPropagation(e);

    // Ha már van 5 pont, nem engedünk többet lerakni
    if (this.closurePoints.length >= 5) {
      alert("Maximum 5 pontot jelölhetsz ki!");
      return;
    }

    const latlng = e.latlng;
    this.closurePoints.push(latlng);

    const marker = L.circleMarker(latlng, { color: 'orange', radius: 8, fillOpacity: 1 }).addTo(this.map);
    this.closureMarkers.push(marker);
  }
  submitClosure() {
    console.log("Beküldendő pontok a backendnek:", this.closurePoints);
    
    this.sideBarMapService.sendClosurePoints(this.closurePoints).subscribe({
      next: (response) => {
        console.log("Backend válasz:", response);
        alert('Sikeresen rögzítettük a lezárást! Térkép hamarosan frissül.');
        this.toggleEditMode();
      },
      error: (err) => {
        console.error("Hiba a beküldésnél:", err);
        alert('Hiba történt a lezárás rögzítésekor: ' + (err.error?.message || err.message));
      }
    });
  }
  
  @HostListener('window:resize')
  onWindowResize() {
    if (this.map) {
      this.map.invalidateSize();
    }
  }

  configmap() {
    this.map = L.map('map', {
      center: [47.50711395177493, 19.045675895149003],
      zoom: 14,
      zoomControl: false
    });

    L.control.zoom({ position: 'bottomright' }).addTo(this.map);
    
    L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19,
      attribution: 'OpenStreetMap'
    }).addTo(this.map);
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19,
      attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> | Adatok: <a href="https://opendata.bkk.hu/">BKK</a>, <a href="https://portal.opentopography.org/">OpenTopography</a> | Motor: <a href="https://www.opentripplanner.org/">OTP</a>'
    }).addTo(this.map);


    this.map.on('click', async (e: any) => {
      const { lat, lng } = e.latlng;

      if (this.isEditMode) {
        if (this.closurePoints.length >= 5) {
          alert("Maximum 5 pontot jelölhetsz ki!");
          return;
        }

        this.closurePoints.push(e.latlng);

        const marker = L.circleMarker(e.latlng, { color: 'red', radius: 6, fillOpacity: 1 }).addTo(this.map);
        this.closureMarkers.push(marker);

        if (this.closureLine) {
          this.map.removeLayer(this.closureLine);
        }
        
        if (this.closurePoints.length > 1) {
          this.closureLine = L.polyline(this.closurePoints, { 
            color: 'red', 
            weight: 4, 
            dashArray: '5, 5'
          }).addTo(this.map);
        }
        
        return;
      }

      if (this.currentMarker) {
        this.map.removeLayer(this.currentMarker);
      }
      this.currentMarker = L.marker([lat, lng])
        .addTo(this.map)
        .bindPopup('Loading address...')
        .openPopup();

      this.lastLatLng = { lat, lng };

      try {
        const data = await this.sideBarMapService.reverseGeocoding(lat, lng);
        const locationString = data.display_name;
        
        let popupHtml = `
          <div style="text-align: center; min-width: 180px;">
            <p style="margin-bottom: 12px; font-weight: bold; border-bottom: 1px solid #ccc; padding-bottom: 8px;">${locationString}</p>
            
            <div style="display: flex; gap: 5px; margin-bottom: 8px;">
              <button id="set-start-btn" style="flex: 1; padding: 6px; background-color: #28a745; color: white; border: none; border-radius: 4px; cursor: pointer; font-weight: bold;" data-lat="${lat}" data-lon="${lng}" data-name="${locationString}">
                🏁 Start
              </button>
              <button id="set-finish-btn" style="flex: 1; padding: 6px; background-color: #0d6efd; color: white; border: none; border-radius: 4px; cursor: pointer; font-weight: bold;" data-lat="${lat}" data-lon="${lng}" data-name="${locationString}">
                📍 Cél
              </button>
            </div>
        `;

        if (this.currentUserId) {
          popupHtml += `
            <button id="save-location-btn" style="width: 100%; padding: 6px; background-color: #ffc107; color: black; border: none; border-radius: 4px; cursor: pointer; font-weight: bold;" data-lat="${lat}" data-lon="${lng}" data-name="${locationString}">
              ⭐ Kedvencekhez adás
            </button>
          `;
        } else {
          popupHtml += `<small style="color: gray; display: block; margin-top: 5px;">Jelentkezz be a mentéshez!</small>`;
        }
        
        popupHtml += `</div>`;
        
        this.currentMarker.setPopupContent(popupHtml);
        
        setTimeout(() => {
          const bindBtn = (id: string, action: (lat: number, lon: number, name: string) => void) => {
            const btn = document.getElementById(id);
            if (btn) {
              btn.addEventListener('click', (event) => {
                const target = event.currentTarget as HTMLElement;
                const bLat = parseFloat(target.getAttribute('data-lat') || '0');
                const bLon = parseFloat(target.getAttribute('data-lon') || '0');
                const bName = target.getAttribute('data-name') || 'Ismeretlen hely';
                action(bLat, bLon, bName);
              });
            }
          };

          bindBtn('save-location-btn', (l, lon, n) => this.saveFavoriteLocation(l, lon, n));
          
          bindBtn('set-start-btn', (l, lon, n) => {
            this.sideBarMapService.setRoutePointFromMap('start', l, lon, n);
            this.map.closePopup();
          });
          
          bindBtn('set-finish-btn', (l, lon, n) => {
            this.sideBarMapService.setRoutePointFromMap('finish', l, lon, n);
            this.map.closePopup();
          });
          
        }, 100);

      } catch (error) {
        this.currentMarker.setPopupContent("Address not found");
      }
    });
  }

  saveFavoriteLocation(lat: number, lon: number, defaultName: string) {
    if (!this.currentUserId) return;
    const shortName = defaultName.split(',')[0] || defaultName;
    const customName = prompt(`Milyen néven mentsük el ezt a helyet?`, shortName);

    if (customName) {
      const payload = {
        name: customName,
        latitude: lat,
        longitude: lon
      };

      this.http.post(`${environment.backendUrl}Favorites/${this.currentUserId}/locations`, payload)
        .subscribe({
          next: () => {
            alert('Helyszín sikeresen elmentve a kedvencek közé!');
            this.map.closePopup();
            this.sideBarMapService.notifyFavoritesChanged();
          },
          error: (err) => console.error('Hiba a helyszín mentésekor', err)
        });
    }
  }

  drawItinerary(itinerary: any) {
    if (!itinerary || !itinerary.legs) return;

    this.routeLayerGroup.clearLayers();

    itinerary.legs.forEach((leg: any) => {
      if (!leg.legGeometry || !leg.legGeometry.points) return;
      
      const decodedCoordinates = polyline.decode(leg.legGeometry.points) as [number, number][];
      
      let lineColor = '#007bff'; 
      let lineWeight = 10;
      let lineDashArray = '';

      if (leg.mode === 'WALK') {
        lineColor = '#6c757d'; 
        lineDashArray = '6, 8'; 
      } else if (leg.route && leg.route.color) {
        lineColor = '#' + leg.route.color; 
      }

      const polylineObj = L.polyline(decodedCoordinates, {
        color: lineColor,
        weight: lineWeight,
        dashArray: lineDashArray,
        opacity: 0.8,
        interactive: true
      });

      this.routeLayerGroup.addLayer(polylineObj);
    });

    const layers = this.routeLayerGroup.getLayers();
    if (layers.length > 0) {
      const bounds = this.routeLayerGroup.getBounds();
      if (bounds.isValid()) {
        this.map.fitBounds(bounds, { padding: [50, 50] });
      }
    }
  }

  processAndDrawShapes(data : Array<ShapePoint>) {
    let shapes : Array<ShapePoint> = [...data];

    shapes.sort((a: ShapePoint, b: ShapePoint) => {
        return parseInt(a.shapePtSequence) - parseInt(b.shapePtSequence);
    });

    const latLngs : [number,number][] = shapes.map((p: ShapePoint) => [p.shapePtLat, p.shapePtLon]);

    const polylineObj = L.polyline(latLngs, {
        color: '#2563eb',
        weight: 5,
        opacity: 0.8,
        smoothFactor: 1
    }).addTo(this.map);

    polylineObj.on('click', (e: any) => this.onRouteClick(e));
    this.routeLayerGroup.addLayer(polylineObj);

    const startPoint = latLngs[0];
    const endPoint = latLngs[latLngs.length - 1];

    L.circleMarker(startPoint, { color: 'green', radius: 6 }).addTo(this.map).bindPopup("Start");
    L.circleMarker(endPoint, { color: 'red', radius: 6 }).addTo(this.map).bindPopup("End");

    this.map.fitBounds(polylineObj.getBounds());
  }

  ngOnDestroy() {
    if (this.routeSubscription) {
      this.routeSubscription.unsubscribe();
    }
  }
}