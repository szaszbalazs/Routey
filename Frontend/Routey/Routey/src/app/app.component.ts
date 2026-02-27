import { Component } from '@angular/core';
import { SidebarComponent } from './sidebar/sidebar.component';
import { MapComponent } from './map/map.component';
import { AuthWidgetComponent } from './auth-widget/auth-widget.component';

@Component({
  selector: 'app-root',
  imports: [SidebarComponent, MapComponent, AuthWidgetComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {}
