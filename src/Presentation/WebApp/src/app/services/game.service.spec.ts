import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { GameService, PlaceDiscResult, GameCreatedResponse } from './game.service';
import { Turn } from '../models/turn.model';

describe('GameService', () => {
  let service: GameService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [GameService]
    });
    service = TestBed.inject(GameService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should create a new game', () => {
    const mockResponse: GameCreatedResponse = {
      gameId: '123e4567-e89b-12d3-a456-426614174000',
      currentTurn: {
        playerNumber: 1,
        playerColor: 'Red',
        displayText: "Player 1's Turn (Red)"
      }
    };

    service.createGame().subscribe(response => {
      expect(response.gameId).toBe('123e4567-e89b-12d3-a456-426614174000');
      expect(response.currentTurn?.playerNumber).toBe(1);
      expect(response.currentTurn?.playerColor).toBe('Red');
    });

    const req = httpMock.expectOne('/api/game');
    expect(req.request.method).toBe('POST');
    req.flush(mockResponse);
  });

  it('should place a disc and return updated turn', () => {
    const gameId = '123e4567-e89b-12d3-a456-426614174000';
    const column = 3;
    const mockResponse: PlaceDiscResult = {
      success: true,
      currentTurn: {
        playerNumber: 2,
        playerColor: 'Yellow',
        displayText: "Player 2's Turn (Yellow)"
      }
    };

    service.placeDisc(gameId, column).subscribe(response => {
      expect(response.success).toBe(true);
      expect(response.currentTurn?.playerNumber).toBe(2);
      expect(response.currentTurn?.playerColor).toBe('Yellow');
    });

    const req = httpMock.expectOne(`/api/game/${gameId}/place-disc`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ column: 3 });
    req.flush(mockResponse);
  });

  it('should get current turn', () => {
    const gameId = '123e4567-e89b-12d3-a456-426614174000';
    const mockTurn: Turn = {
      playerNumber: 1,
      playerColor: 'Red',
      displayText: "Player 1's Turn (Red)"
    };

    service.getCurrentTurn(gameId).subscribe(turn => {
      expect(turn.playerNumber).toBe(1);
      expect(turn.playerColor).toBe('Red');
      expect(turn.displayText).toBe("Player 1's Turn (Red)");
    });

    const req = httpMock.expectOne(`/api/game/${gameId}/current-turn`);
    expect(req.request.method).toBe('GET');
    req.flush(mockTurn);
  });

  it('should handle place disc error for full column', () => {
    const gameId = '123e4567-e89b-12d3-a456-426614174000';
    const mockResponse: PlaceDiscResult = {
      success: false,
      errorMessage: 'Column full, try another',
      currentTurn: {
        playerNumber: 1,
        playerColor: 'Red',
        displayText: "Player 1's Turn (Red)"
      }
    };

    service.placeDisc(gameId, 0).subscribe(response => {
      expect(response.success).toBe(false);
      expect(response.errorMessage).toBe('Column full, try another');
      expect(response.currentTurn?.playerNumber).toBe(1);
    });

    const req = httpMock.expectOne(`/api/game/${gameId}/place-disc`);
    req.flush(mockResponse);
  });
});
