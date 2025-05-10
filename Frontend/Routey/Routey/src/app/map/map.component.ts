import { Component, OnInit } from '@angular/core';
import * as L from 'leaflet'
import * as F from 'leaflet-control-geocoder'
import { SideBarMapServiceService } from '../Services/side-bar-map-service.service';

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
  map: any;
  constructor(private sideBarMapService : SideBarMapServiceService){}

  ngOnInit(): void {
    this.configmap();
    
  }


  configmap(){
    this.map = L.map('map', {
      center: [47.50711395177493, 19.045675895149003],
      zoom: 14
    });

    L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19
    }).addTo(this.map);
    F.geocoder().addTo(this.map)

    this.popup = L.popup().setLatLng([47.50711395177493, 19.045675895149003]).setContent('center').openOn(this.map);  
    let self = this;
    
     this.map.on('click', async function(e : any) {
      const { lat, lng } = e.latlng;
      const locationString = (await self.sideBarMapService.reverseGeocoding(lat,lng)).display_name;
      self.popup.setLatLng(e.latlng).setContent(`${locationString}`).openOn(self.map);
      
    });
    
    this.map.on('click', this.onMapClick);
  }

  
}
