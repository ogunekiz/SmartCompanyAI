import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface ChatRequest {
  message: string;
}

export interface ChatResponse {
  response: string;
}

@Injectable({
  providedIn: 'root',
})
export class ChatService {

  private baseApiUrl = 'http://localhost:5001/api';

  constructor(private http: HttpClient) { }

  sendMessage(message: string, targetController: string): Observable<any> {
    return this.http.post<any>(`${this.baseApiUrl}/${targetController}/chat`, { message });
  }
}
