import { Component, inject } from '@angular/core';
import { ApiService } from './api.service';

@Component({
  selector: 'app-root',
  template: `
    <h1>Angular API Demo</h1>
    <button (click)="loadMessage()">Call API</button>
    <p>{{ message }}</p>
  `
})
export class AppComponent {
  private api = inject(ApiService);
  message = '';

  loadMessage() {
    this.api.getMessage().subscribe(result => {
      this.message = result.message;
    });
  }
}
