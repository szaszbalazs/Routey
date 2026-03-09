import { Component, OnInit, HostListener, OnDestroy, Input, Inject, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import * as L from 'leaflet'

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
//
import * as F from 'leaflet-control-geocoder'
import { ShapePoint } from '../map/types/types';
import rawShapes from '../test_data/58_test_shape.json'
import * as polyline from '@mapbox/polyline';
import { Subscription } from 'rxjs';
import { SideBarMapServiceService } from '../Services/side-bar-map-service.service';

@Component({
  selector: 'app-map',
  imports: [],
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

  private _pendingItinerary: any = null;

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
    @Inject(PLATFORM_ID) private platformId: Object) {}

  ngOnInit(): void {
    if (isPlatformBrowser(this.platformId)) {
      this.configmap();
      this.routeLayerGroup = L.featureGroup().addTo(this.map);
      
      if (this._pendingItinerary) {
        this.drawItinerary(this._pendingItinerary);
        this._pendingItinerary = null;
      }
    }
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
      zoom: 14
    });

    L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19,
      attribution: 'OpenStreetMap'
    }).addTo(this.map);

    F.geocoder().addTo(this.map);

    this.currentMarker = L.marker([47.50711395177493, 19.045675895149003])
      .addTo(this.map)
      .bindPopup('Országház')
      .openPopup();

    this.map.on('click', async (e: any) => {
      const { lat, lng } = e.latlng;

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
        this.currentMarker.setPopupContent(locationString);
      } catch (error) {
        this.currentMarker.setPopupContent("Address not found");
      }
    });
  }

  drawItinerary(itinerary: any) {
    if (!itinerary || !itinerary.legs) return;

    this.routeLayerGroup.clearLayers();

    itinerary.legs.forEach((leg: any) => {
      if (!leg.legGeometry || !leg.legGeometry.points) return;
      
      const decodedCoordinates = polyline.decode(leg.legGeometry.points) as [number, number][];
      
      let lineColor = '#007bff'; 
      let lineWeight = 6;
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
        opacity: 0.8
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