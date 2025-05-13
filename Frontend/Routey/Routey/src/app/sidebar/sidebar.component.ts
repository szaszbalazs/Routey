import { Component, output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { SideBarMapServiceService } from '../Services/side-bar-map-service.service';
import { BackendApi,FutarApi } from '../environment';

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
  FutarApi: FutarApi;

  constructor(private sideBarMapService: SideBarMapServiceService) {
    this.routeyLogo = "Routey!";
    this.startLocation = "";
    this.destination = "";
    this.locations = new Map([["start",this.startLocation],["finish",this.destination]]);  
    this.BackendApi = new BackendApi;
    this.FutarApi = new FutarApi;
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

    await fetch(this.BackendApi.GetRoute("/"),{
      method: 'GET'
    } )
      .then(response => response.json())
      .then(data => console.log(data))
      .catch(err => console.log(err))

    await fetch(this.FutarApi.GetRoute(""),{
      method: 'GET'
    } )
      .then(response => response)
      .then(data => console.log(data))
      .catch(err => console.log(err))
  }

}
