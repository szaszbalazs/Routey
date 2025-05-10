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
  map: any;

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
    
    
    //this.popup.setLatLng(e.latlng).setContent(`${e.latlng.toString()}`).openOn(this.map);
    function reverseGeocode(lat : any, lng: any) {
      const url = `https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=${lat}&lon=${lng}`;

      fetch(url)
        .then(response => response.json())
        .then(data => {
          console.log(`Address: ${data.display_name}`)
          
        })
        .catch(err => console.error(err));
    }
    function Geocode(address: string){
      const url = `https://nominatim.openstreetmap.org/search?format=json&q=${address}`
      fetch(url)
        .then(response => response.json())
        .then(data => console.log(data))
    }

    this.map.on('click', function(e : any) {
      const { lat, lng } = e.latlng;
      console.log(reverseGeocode(lat, lng));
      self.popup.setLatLng(e.latlng).setContent(`${e.latlng.toString()}`).openOn(self.map) ;
      
    });
    
    this.map.on('click', this.onMapClick);
  }
}
