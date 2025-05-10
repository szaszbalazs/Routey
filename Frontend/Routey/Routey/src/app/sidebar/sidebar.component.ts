import { Component, output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { SideBarMapServiceService } from '../Services/side-bar-map-service.service';
import { BackendApi } from '../environment';

@Component({
  selector: 'app-sidebar',
  imports: [FormsModule],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.css'
})
export class SidebarComponent {
  locations: Map<string,string>;
  startLocation: string;
  destination: string;
  routeyLogo: string;
  BackendApi: BackendApi;

  constructor(private sideBarMapService: SideBarMapServiceService) {
    this.routeyLogo = "Routey!";
    this.startLocation = "";
    this.destination = "";
    this.locations = new Map([["start",this.startLocation],["finish",this.destination]]);  
    this.BackendApi = new BackendApi;
  }

  searchButtonClick = () => {
    this.updateRouteArray();
    console.log(this.locations)
  }

  updateRouteArray = async () => {
    const startResults = await this.sideBarMapService.geocoding(this.startLocation);
    const finishResults = await this.sideBarMapService.geocoding(this.destination);

    this.locations.set("start", startResults[0].lat +','+ startResults[0].lon);
    this.locations.set("finish", finishResults[0].lat +','+ finishResults[0].lon);

    fetch(this.BackendApi.GetRoute(this.locations.get('start')!),{
      method: 'GET'
    } )
      .then(response => response.json())
      .then(data => console.log(data))
      .catch(err => console.log(err))
  }

}
