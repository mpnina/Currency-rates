import { CommonModule } from '@angular/common';
import { Component, ElementRef, Input, OnChanges, ViewChild } from '@angular/core';

import {
  Chart,
  ChartConfiguration,
  ChartOptions,
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  LineController,
  Tooltip,
  Legend
} from 'chart.js';
import { Rate } from '../../models/rate';

Chart.register(
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  LineController,
  Tooltip,
  Legend
);

@Component({
  selector: 'app-rates-chart',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './rates-chart.component.html',
  styleUrl: './rates-chart.component.css'
})
export class RatesChartComponent implements OnChanges {

  @Input() rates: Rate[] = [];
  @Input() highlightIndex: number | null = null;

  @ViewChild('canvas') canvasRef!: ElementRef<HTMLCanvasElement>;

  private chart!: Chart<'line'>;

  public data: ChartConfiguration<'line'>['data'] = {
    labels: [],
    datasets: [
      {
        data: [],
        label: 'Average Rate',
        borderWidth: 2,
        tension: 0.3,
        pointBackgroundColor: '#ba005c',
        pointBorderColor: '#ba005c'
      }
    ]
  };

  public options: ChartOptions<'line'> = {
    responsive: true,
    maintainAspectRatio: false,

    plugins: {
      legend: {
        labels: { usePointStyle: false, boxWidth: 0 }
      },

      tooltip: {
        callbacks: {
          label: (context) => {
            const index = context.dataIndex;
            const rate = context.raw;

            return index === this.highlightIndex
              ? `Selected month: ${rate}`
              : `Rate: ${rate}`;
          }
        },

        backgroundColor: (context) => {
          const index = context.tooltip.dataPoints[0].dataIndex;
          return index === this.highlightIndex
            ? '#f8dedaff'
            : 'black';
        },
        
        borderColor: (context) => {
          const index = context.tooltip.dataPoints[0].dataIndex;
          return index === this.highlightIndex
            ? '#ba005c'
            : '#ffffff';
        },

        borderWidth: (context) => {
          const index = context.tooltip.dataPoints[0].dataIndex;
          return index === this.highlightIndex ? 3 : 1;
        },

        titleFont: {
          weight: 'bold',
          size: 14
        }
      }
    },

    scales: {
      x: { title: { display: true, text: 'Year-Month' } },
      y: { title: { display: true, text: 'Rate' } }
    }
  };

  ngAfterViewInit(): void {
    this.chart = new Chart(this.canvasRef.nativeElement, {
      type: 'line',
      data: this.data,
      options: this.options
    });

    if (this.rates.length) this.updateChart();
  }

  ngOnChanges(): void {
    if (!this.chart) return;
    this.updateChart();
  }

  private updateChart(): void {
  this.chart.data.labels =
    this.rates.map(r => `${r.year}-${r.month}`);

  const dataset = this.chart.data.datasets[0] as any;

  dataset.data = this.rates.map(r => r.avgRate);

  dataset.pointRadius = (ctx: any) =>
    ctx.dataIndex === this.highlightIndex ? 12 : 4;

  dataset.pointBackgroundColor = (ctx: any) =>
    ctx.dataIndex === this.highlightIndex
      ? '#f8dedaff'      
      : '#ba005c';

  dataset.pointBorderWidth = (ctx: any) =>
    ctx.dataIndex === this.highlightIndex ? 3 : 1;

  this.chart.update();
}

}
