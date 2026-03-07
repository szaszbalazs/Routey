import { Component, OnInit, HostListener } from '@angular/core';
import * as L from 'leaflet'
import * as F from 'leaflet-control-geocoder'
import { SideBarMapServiceService } from '../Services/side-bar-map-service.service';
import {ShapePoint} from '../map/types/types';
import rawShapes from '../test_data/58_test_shape.json'


@Component({
  selector: 'app-map',
  imports: [],
  templateUrl: './map.component.html',
  styleUrl: './map.component.css'
})
export class MapComponent implements OnInit {
  popup: any;
  lastLatLng: any;
  map: any;
  currentMarker: any;

  constructor(private sideBarMapService: SideBarMapServiceService) {}

  ngOnInit(): void {
    this.configmap();
    //this.processAndDrawShapes(rawShapes as Array<ShapePoint>); //Shapes drawing test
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

  processAndDrawShapes(data : Array<ShapePoint>) {
            let shapes : Array<ShapePoint> = [...data];

            shapes.sort((a: ShapePoint, b: ShapePoint) => {
                return parseInt(a.shapePtSequence) - parseInt(b.shapePtSequence);
            });

            const latLngs : [number,number][] = shapes.map((p: ShapePoint) => [p.shapePtLat, p.shapePtLon]);

            const polyline = L.polyline(latLngs, {
                color: '#2563eb',
                weight: 5,
                opacity: 0.8,
                smoothFactor: 1
            }).addTo(this.map);

            const startPoint = latLngs[0];
            const endPoint = latLngs[latLngs.length - 1];

            L.circleMarker(startPoint, { color: 'green', radius: 6 }).addTo(this.map).bindPopup("Start");
            L.circleMarker(endPoint, { color: 'red', radius: 6 }).addTo(this.map).bindPopup("End");

            this.map.fitBounds(polyline.getBounds());
        }
}