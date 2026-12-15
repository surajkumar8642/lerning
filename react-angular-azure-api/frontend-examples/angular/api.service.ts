import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private http = inject(HttpClient);

  getMessage() {
    return this.http.get<{ message: string }>(
      'http://localhost:5000/api/hello'
    );
  }
}
