import { CurrencyPipe, DatePipe } from '@angular/common';
import { AfterViewInit, Component, ElementRef, Input, OnChanges, OnDestroy, ViewChild } from '@angular/core';
import {
  CategoryScale,
  Chart,
  LineController,
  LineElement,
  LinearScale,
  PointElement,
  Tooltip,
} from 'chart.js';
import { StoreHistory } from '../../core/models';
import { getStoreColor } from './store-colors';

// Register only the parts of Chart.js that a line chart needs. This keeps the download small.
Chart.register(CategoryScale, LineController, LineElement, LinearScale, PointElement, Tooltip);

const ONE_DAY_MS = 24 * 60 * 60 * 1000;

/** Draws one line per store. The same numbers are in a table below it, for people who cannot use the chart. */
@Component({
  selector: 'app-price-chart',
  standalone: true,
  imports: [CurrencyPipe, DatePipe],
  templateUrl: './price-chart.component.html',
  styleUrl: './price-chart.component.scss',
})
export class PriceChartComponent implements OnChanges, AfterViewInit, OnDestroy {
  @Input({ required: true }) history!: StoreHistory[];
  @ViewChild('canvas') private canvas!: ElementRef<HTMLCanvasElement>;

  private chart?: Chart;

  /** One row per day. A price is null if nothing was saved for that store on that day. */
  days: { date: string; prices: (number | null)[] }[] = [];

  ngOnChanges() {
    this.days = getDays(this.history);
    if (this.chart) {
      this.drawChart();
    }
  }

  ngAfterViewInit() {
    this.drawChart(); // the canvas exists only after the view is ready
  }

  ngOnDestroy() {
    this.chart?.destroy();
  }

  private drawChart() {
    this.chart?.destroy();

    this.chart = new Chart(this.canvas.nativeElement, {
      type: 'line',
      data: {
        labels: this.days.map((day) => formatDay(day.date)),
        datasets: this.history.map((store, index) => ({
          label: store.storeName,
          data: this.days.map((day) => day.prices[index]),
          borderColor: getStoreColor(store.storeId),
          backgroundColor: getStoreColor(store.storeId),
          borderWidth: 2,
          pointRadius: 0,
          pointHoverRadius: 4,
          spanGaps: true, // connect the line across days when the app was not running
        })),
      },
      options: {
        animation: false,
        maintainAspectRatio: false,
        font: { family: 'Inter, sans-serif' },
        interaction: { mode: 'index', intersect: false }, // hovering a day shows all stores
        scales: {
          x: { grid: { display: false }, ticks: { maxTicksLimit: 7, maxRotation: 0 } },
          y: {
            border: { display: false },
            grid: { color: '#e8ece9' },
            ticks: { maxTicksLimit: 6, callback: (value) => `₹${value}` },
          },
        },
        plugins: {
          tooltip: {
            itemSort: (a, b) => (a.parsed.y ?? 0) - (b.parsed.y ?? 0), // cheapest first
            callbacks: { label: (line) => ` ₹${line.parsed.y}  ${line.dataset.label}` },
          },
        },
      },
    });
  }
}

/** Lists every day from the first to the last saved price, so missing days still take up space. */
function getDays(history: StoreHistory[]) {
  const dates = history.flatMap((store) => store.points.map((point) => point.date)).sort();
  if (dates.length === 0) {
    return [];
  }

  const pricesByStore = history.map((store) => new Map(store.points.map((p) => [p.date, p.amount])));
  const days = [];

  // A plain date is read as midnight UTC, so adding 24 hours always gives the next day.
  for (let time = Date.parse(dates[0]); time <= Date.parse(dates[dates.length - 1]); time += ONE_DAY_MS) {
    const date = new Date(time).toISOString().slice(0, 10);
    days.push({ date, prices: pricesByStore.map((prices) => prices.get(date) ?? null) });
  }
  return days;
}

function formatDay(date: string) {
  return new Date(date).toLocaleDateString('en-IN', { day: 'numeric', month: 'short', timeZone: 'UTC' });
}
