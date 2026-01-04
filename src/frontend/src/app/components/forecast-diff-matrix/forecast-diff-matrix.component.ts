import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { APIService } from '../../services/rates.service';
import { forecastDiffRate } from '../../models/difference-rate';
import { MatTableModule } from '@angular/material/table';

@Component({
  selector: 'app-forecast-diff-matrix',
  standalone: true,
  imports: [CommonModule, MatTableModule],
  templateUrl: './forecast-diff-matrix.component.html',
  styleUrl: './forecast-diff-matrix.component.css'
})
export class ForecastDiffMatrixComponent {
  forecastDiffRate: forecastDiffRate[] = [];
  displayedColumns: string[] = []
  error: string | null = null;

  constructor(private api: APIService) { }

  ngOnInit(): void {
    this.api.getForecastDiffMatrix().subscribe({
      next: (data) => {        
        this.forecastDiffRate = data.rows
        this.displayedColumns = Object.keys(this.forecastDiffRate[0]).filter(value => value != 'year');
        console.log(this.displayedColumns);
        
      },
      error: (err) => {
        console.error('API error', err);
        this.error = 'internal error';
      }
    })
  }
}
