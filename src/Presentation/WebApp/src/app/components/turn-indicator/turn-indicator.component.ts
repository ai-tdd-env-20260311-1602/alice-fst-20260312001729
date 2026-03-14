import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Turn } from '../../models/turn.model';

@Component({
  selector: 'app-turn-indicator',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './turn-indicator.component.html',
  styleUrls: ['./turn-indicator.component.css']
})
export class TurnIndicatorComponent implements OnChanges {
  @Input() turn: Turn | null = null;

  displayText = '';
  colorClass = '';

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['turn'] && this.turn) {
      this.displayText = this.turn.displayText;
      this.colorClass = this.turn.playerColor.toLowerCase();
    }
  }
}
