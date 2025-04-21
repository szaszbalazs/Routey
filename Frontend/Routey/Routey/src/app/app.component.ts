import { Component } from '@angular/core';
import { SidebarComponent } from './sidebar/sidebar.component';
import { MapComponent } from './map/map.component';

@Component({
  selector: 'app-root',
  imports: [SidebarComponent, MapComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {}
