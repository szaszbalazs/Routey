import { Component, OnInit } from '@angular/core';
import * as L from 'leaflet'
import * as F from 'leaflet-control-geocoder'

@Component({
  selector: 'app-map',
  imports: [],
  templateUrl: './map.component.html',
  styleUrl: './map.component.css'
})

export class MapComponent implements OnInit {
  popup: any;
  onMapClick: any;
  lastLatLng: any; //output lesz a sidebar-nak. Akár lehetne parse-olni geocode-ra

  ngOnInit(): void {
    this.configmap();
  }

  map: any;

  configmap(){
    this.map = L.map('map', {
      center: [47.50711395177493, 19.045675895149003],
      zoom: 14
    });

    L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19
    }).addTo(this.map);
    

    this.popup = L.popup().setLatLng([47.50711395177493, 19.045675895149003]).setContent('center').openOn(this.map);  
  
    this.onMapClick = (e : any) => {
      this.lastLatLng = e.latlng;
      this.popup.setLatLng(e.latlng).setContent(`You clicked the map at ${e.latlng.toString()}`).openOn(this.map);
      console.log(this.lastLatLng)  
      
    }
    this.map.on('click', this.onMapClick);
  }
  
}
