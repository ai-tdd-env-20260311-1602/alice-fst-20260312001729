import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Turn } from '../models/turn.model';

export interface PlaceDiscResult {
  success: boolean;
  errorMessage?: string;
  currentTurn?: Turn;
}

export interface GameCreatedResponse {
  gameId: string;
  currentTurn?: Turn;
}

@Injectable({
  providedIn: 'root'
})
export class GameService {
  private apiUrl = '/api/game';

  constructor(private http: HttpClient) {}

  createGame(): Observable<GameCreatedResponse> {
    return this.http.post<GameCreatedResponse>(this.apiUrl, {});
  }

  placeDisc(gameId: string, column: number): Observable<PlaceDiscResult> {
    return this.http.post<PlaceDiscResult>(`${this.apiUrl}/${gameId}/place-disc`, { column });
  }

  getCurrentTurn(gameId: string): Observable<Turn> {
    return this.http.get<Turn>(`${this.apiUrl}/${gameId}/current-turn`);
  }
}
