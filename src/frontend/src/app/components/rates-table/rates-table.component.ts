import { Component, Input, OnChanges } from '@angular/core';
import { Rate } from '../../models/rate';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
@Component({
  selector: 'app-rates-table',
  standalone: true,
  imports: [CommonModule,MatTableModule,MatButtonModule],
  templateUrl: './rates-table.component.html',
  styleUrl: './rates-table.component.css'
})

export class RatesTableComponent implements OnChanges {
  @Input() rates: Rate[] = [];
  @Input() highlightIndex: number | null = null
  displayedColumns: string[] = ['monthYear', 'averageRate'];
  maxRate: number = 0;
  minRate: number = 0;

  ngOnChanges(): void {
    if (!this.rates || this.rates.length === 0) {
      return;
    }
    const values = this.rates.map((x: Rate) => x.avgRate);
    this.maxRate = Math.max(...values);
    this.minRate = Math.min(...values);
  }

  getColor(rate: number): string| null {
    if (rate === this.maxRate) return '#52f352ff';
    if (rate === this.minRate) return '#fa6565ff';
    return null
  }
}
