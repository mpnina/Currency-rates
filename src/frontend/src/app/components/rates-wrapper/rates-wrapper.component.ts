import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { APIService } from '../../services/rates.service';
import { RatesTableComponent } from '../rates-table/rates-table.component';
import { RatesChartComponent } from '../rates-chart/rates-chart.component';
import { Rate } from '../../models/rate';
import { FormControl, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { Subscription } from 'rxjs';
import { MatButtonModule } from '@angular/material/button';
import { ForecastDiffMatrixComponent } from '../forecast-diff-matrix/forecast-diff-matrix.component';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-rates-wrapper',
  standalone: true,
  imports: [
    ReactiveFormsModule,MatCardModule,CommonModule,RatesTableComponent,RatesChartComponent, ForecastDiffMatrixComponent,FormsModule,
    MatFormFieldModule,MatButtonModule,MatSelectModule
  ],
  templateUrl: './rates-wrapper.component.html',
  styleUrls: ['./rates-wrapper.component.css']
})
export class RatesWrapperComponent implements OnInit, OnDestroy {
  title: string = 'Currency-rates';
  rates: Rate[] = [];
  highlightIndex: number | null = null;
  error: string | null = null;
  showen: boolean = false;
  sortOptions = [
    { label: 'Month Asc', sortBy: 'month', order: 'asc' },
    { label: 'Month Desc', sortBy: 'month', order: 'desc' },
    { label: 'Rate Asc', sortBy: 'average_rate', order: 'asc' },
    { label: 'Rate Desc', sortBy: 'average_rate', order: 'desc' }
  ];

  sortCtrl = new FormControl(this.sortOptions[0]);
  monthYearCtrl = new FormControl('');
  selectMonthOptions: string[] = [];

  private subscriptions: Subscription = new Subscription();

  constructor(private api: APIService) { }

  ngOnInit(): void {
    this.loadRates();

    this.subscriptions.add(
      this.sortCtrl.valueChanges.subscribe(() => {
        this.loadRates();
      })
    );

    this.subscriptions.add(
      this.monthYearCtrl.valueChanges.subscribe(value => {
        if (!value) return;
        const [month, year] = value.split('/').map(Number);
        this.loadRatesByMonth(month, year);
      })
    );
  }

  private loadRates(): void {
    const sort = this.sortCtrl.value;
    if (!sort) return;

    const { sortBy, order } = sort;
    this.api.getRates({ sortBy, order }).subscribe({
      next: data => {
        this.rates = data;

        this.selectMonthOptions = Array.from(
          new Set(this.rates.map(r => `${r.month}/${r.year}`))
        )

        this.error = null;
      },
      error: () => {
        this.error = 'An error occurred while fetching rates.';
      }
    });
  }

  private loadRatesByMonth(month: number, year: number): void {
    this.api.getSearch({ month, year }).subscribe({
      next: data => {
        this.highlightIndex = this.rates.findIndex(
          r => r.month === data.month && r.year === data.year
        );
        this.error = null;
      },
      error: () => {
        this.error = 'An error occurred while fetching rates for the selected month and year.';
      }
    });
  }

  show(): void {
    this.showen = !this.showen;
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }
}
