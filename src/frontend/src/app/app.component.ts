import { Component } from '@angular/core';
import { RatesWrapperComponent } from './components/rates-wrapper/rates-wrapper.component';

@Component({
  selector: 'app-root',
  imports: [RatesWrapperComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
}
