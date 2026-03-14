import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TurnIndicatorComponent } from './turn-indicator.component';
import { Turn } from '../../models/turn.model';

describe('TurnIndicatorComponent', () => {
  let component: TurnIndicatorComponent;
  let fixture: ComponentFixture<TurnIndicatorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TurnIndicatorComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(TurnIndicatorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should display Player 1 Red turn correctly', () => {
    const turn: Turn = {
      playerNumber: 1,
      playerColor: 'Red',
      displayText: "Player 1's Turn (Red)"
    };

    component.turn = turn;
    component.ngOnChanges({
      turn: {
        currentValue: turn,
        previousValue: null,
        firstChange: true,
        isFirstChange: () => true
      }
    });
    fixture.detectChanges();

    expect(component.displayText).toBe("Player 1's Turn (Red)");
    expect(component.colorClass).toBe('red');
  });

  it('should display Player 2 Yellow turn correctly', () => {
    const turn: Turn = {
      playerNumber: 2,
      playerColor: 'Yellow',
      displayText: "Player 2's Turn (Yellow)"
    };

    component.turn = turn;
    component.ngOnChanges({
      turn: {
        currentValue: turn,
        previousValue: null,
        firstChange: true,
        isFirstChange: () => true
      }
    });
    fixture.detectChanges();

    expect(component.displayText).toBe("Player 2's Turn (Yellow)");
    expect(component.colorClass).toBe('yellow');
  });

  it('should update immediately on turn change', () => {
    const turn1: Turn = {
      playerNumber: 1,
      playerColor: 'Red',
      displayText: "Player 1's Turn (Red)"
    };

    component.turn = turn1;
    component.ngOnChanges({
      turn: {
        currentValue: turn1,
        previousValue: null,
        firstChange: true,
        isFirstChange: () => true
      }
    });
    fixture.detectChanges();

    expect(component.displayText).toBe("Player 1's Turn (Red)");

    const turn2: Turn = {
      playerNumber: 2,
      playerColor: 'Yellow',
      displayText: "Player 2's Turn (Yellow)"
    };

    component.turn = turn2;
    component.ngOnChanges({
      turn: {
        currentValue: turn2,
        previousValue: turn1,
        firstChange: false,
        isFirstChange: () => false
      }
    });
    fixture.detectChanges();

    expect(component.displayText).toBe("Player 2's Turn (Yellow)");
    expect(component.colorClass).toBe('yellow');
  });

  it('should have aria-live attribute for accessibility', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    const indicator = compiled.querySelector('.turn-indicator');
    expect(indicator?.getAttribute('aria-live')).toBe('polite');
  });

  it('should have role status for screen readers', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    const indicator = compiled.querySelector('.turn-indicator');
    expect(indicator?.getAttribute('role')).toBe('status');
  });
});
