import { Component, OnInit, OnDestroy, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration, ChartOptions, Plugin, Chart } from 'chart.js';
import {
    StatisticsPeriod,
    StatisticsResponse,
    StatisticsService
} from './statistics.service';

@Component({
    selector: 'app-statistics',
    standalone: true,
    imports: [CommonModule, FormsModule, BaseChartDirective],
    templateUrl: './statistics.component.html',
    styleUrl: './statistics.component.scss'
})
export class StatisticsComponent implements OnInit, OnDestroy {
    private readonly statisticsService = inject(StatisticsService);
    private readonly cdr = inject(ChangeDetectorRef);
    private revenueAnimationProgress = 0;
    private revenueChartInstance?: Chart<'line'>;
    private revenueAnimationFrame: number | null = null;
    private readonly revenueAnimationDuration = 1500;

    selectedPeriod: StatisticsPeriod = 'ThisMonth';

    statistics: StatisticsResponse | null = null;

    isLoading = false;
    errorMessage = '';

    customStartDate = '';
    customEndDate = '';

    animationProgress = 0;
    private animationInterval: ReturnType<typeof setInterval> | null = null;

    maxDate = this.getTodayDate();

    readonly periods: { value: StatisticsPeriod; label: string }[] = [
        { value: 'Today', label: "Aujourd'hui" },
        { value: 'ThisWeek', label: 'Cette semaine' },
        { value: 'ThisMonth', label: 'Ce mois' },
        { value: 'ThisYear', label: 'Cette année' },
        { value: 'Custom', label: 'Personnalisée' }
    ];

    ngOnInit(): void {
        const savedPeriod = sessionStorage.getItem('statisticsPeriod');

        const validPeriods: StatisticsPeriod[] = [
            'Today',
            'ThisWeek',
            'ThisMonth',
            'ThisYear',
            'Custom'
        ];

        if (savedPeriod && validPeriods.includes(savedPeriod as StatisticsPeriod)) {
            this.selectedPeriod = savedPeriod as StatisticsPeriod;
        }

        this.loadStatistics();
    }

    onPeriodChange(period: StatisticsPeriod): void {
        this.selectedPeriod = period;

        sessionStorage.setItem('statisticsPeriod', period);

        if (period !== 'Custom') {
            this.loadStatistics();
        }
    }

    applyCustomPeriod(): void {
        if (!this.customStartDate || !this.customEndDate) {
            return;
        }

        if (this.customStartDate > this.customEndDate) {
            this.errorMessage = 'La date de début doit précéder la date de fin.';
            return;
        }

        if (this.customEndDate > this.maxDate) {
            this.errorMessage = 'Veuillez sélectionner une date de fin qui n’est pas dans le futur.';
            return;
        }

        this.loadStatistics();
    }

    loadStatistics(): void {
        this.isLoading = true;
        this.errorMessage = '';

        this.statisticsService.getStatistics(
            this.selectedPeriod,
            this.customStartDate,
            this.customEndDate
        ).subscribe({
            next: (response) => {
                this.statistics = response;
                this.updateRevenueChart();
                this.isLoading = false;
                this.startCountAnimation();
                this.cdr.detectChanges();
                this.startRevenueLineAnimation();
            },
            error: () => {
                this.errorMessage = 'Impossible de charger les statistiques.';
                this.isLoading = false;
                this.cdr.detectChanges();
            }
        });
    }

    private getTodayDate(): string {
        const today = new Date();

        const year = today.getFullYear();
        const month = String(today.getMonth() + 1).padStart(2, '0');
        const day = String(today.getDate()).padStart(2, '0');

        return `${year}-${month}-${day}`;
    }

    private startCountAnimation(): void {
        if (this.animationInterval) {
            clearInterval(this.animationInterval);
        }

        this.animationProgress = 0;

        const duration = 1000;
        const startTime = Date.now();

        this.animationInterval = setInterval(() => {
            const elapsed = Date.now() - startTime;

            const progress = Math.min(elapsed / duration, 1);
            this.animationProgress = 1 - Math.pow(1 - progress, 3);

            this.cdr.detectChanges();

            if (this.animationProgress >= 1) {
                if (this.animationInterval) {
                    clearInterval(this.animationInterval);
                    this.animationInterval = null;
                }
            }
        }, 16);
    }

    ngOnDestroy(): void {
        if (this.animationInterval) {
            clearInterval(this.animationInterval);
        }
        if (this.revenueAnimationFrame !== null) {
            cancelAnimationFrame(this.revenueAnimationFrame);
        }
    }


    get activityTotal(): number {
        if (!this.statistics) return 0;

        return (
            this.statistics.completedAppointments +
            this.statistics.cancelledAppointments +
            this.statistics.noShowAppointments +
            this.statistics.upcomingAppointments
        );
    }

    get activityChartGradient(): string {
        if (!this.statistics || this.activityTotal === 0) {
            return 'conic-gradient(#ffffff20 0deg 360deg)';
        }

        const total = this.activityTotal;
        const progress = this.animationProgress;

        const segments = [
            {
                value: this.statistics.completedAppointments,
                color: '#4caf78'
            },
            {
                value: this.statistics.cancelledAppointments,
                color: '#e06b65'
            },
            {
                value: this.statistics.noShowAppointments,
                color: '#e5a34b'
            },
            {
                value: this.statistics.upcomingAppointments,
                color: '#659bd5'
            }
        ].filter(segment => segment.value > 0);

        const angles = segments.map(
            segment => segment.value / total * 360
        );

        const gap = segments.length > 1
            ? Math.min(1.4, Math.min(...angles) * 0.25)
            : 0;

        let currentAngle = 0;

        const firstStart = gap / 2;
        const stops: string[] = [
            `transparent 0deg ${firstStart}deg`
        ];

        segments.forEach((segment, index) => {
            const segmentAngle = angles[index];

            const start = currentAngle + gap / 2;
            const end = currentAngle + segmentAngle - gap / 2;

            const animatedEnd =
                start + (end - start) * progress;

            stops.push(
                `${segment.color} ${start}deg ${animatedEnd}deg`
            );

            currentAngle += segmentAngle;

            if (index < segments.length - 1) {
                stops.push(
                    `transparent ${animatedEnd}deg ${currentAngle + gap / 2}deg`
                );
            } else {
                stops.push(
                    `transparent ${animatedEnd}deg 360deg`
                );
            }
        });

        return `conic-gradient(${stops.join(', ')})`;
    }


    public revenueChartData: ChartConfiguration<'line'>['data'] = {
        labels: [],
        datasets: [
            {
                data: [],
                label: 'Revenus',
                fill: true,
                tension: 0.4,
                pointRadius: 0,
                pointHoverRadius: 0,
                pointHitRadius: 10,
                borderColor: '#C08A4B',
                backgroundColor: 'rgba(192, 138, 75, 0.15)',
                borderWidth: 3,
                borderCapStyle: 'round',
                borderJoinStyle: 'round'
            }
        ]
    };

    public revenueChartOptions: ChartOptions<'line'> = {
        responsive: true,
        maintainAspectRatio: false,

        animation: false,

        interaction: {
            mode: 'index',
            intersect: false
        },

        plugins: {
            legend: {
                display: false
            },
            tooltip: {
                enabled: true
            }
        },

        scales: {
            x: {
                grid: {
                    display: false
                }
            },
            y: {
                beginAtZero: true,
                grid: {
                    color: 'rgba(243, 235, 221, 0.08)'
                }
            }
        }
    };

    private updateRevenueChart(): void {
        if (!this.statistics) {
            return;
        }

        const points = this.statistics.revenuePoints;

        const useHourly = this.selectedPeriod === 'Today';

        const useMonthly =
            this.selectedPeriod === 'ThisYear' ||
            (this.selectedPeriod === 'Custom' &&
                (new Date(this.statistics.endDate).getTime() -
                    new Date(this.statistics.startDate).getTime()) /
                (1000 * 60 * 60 * 24) > 31);

        const labels = points.map(point => {
            const date = new Date(point.date);

            if (useHourly) {
                return date.toLocaleTimeString('fr-FR', {
                    hour: '2-digit',
                    minute: '2-digit'
                });
            }

            if (useMonthly) {
                return date.toLocaleDateString('fr-FR', {
                    month: 'short',
                    year: 'numeric'
                });
            }

            return date.toLocaleDateString('fr-FR', {
                day: '2-digit',
                month: 'short'
            });
        });

        this.revenueChartData = {
            labels,
            datasets: [
                {
                    ...this.revenueChartData.datasets[0],
                    data: points.map(point => point.revenue)
                }
            ]
        };
    }

    public revenueChartPlugins: Plugin<'line'>[] = [
        {
            id: 'progressive-revenue-line',

            beforeDatasetsDraw: (chart) => {
                this.revenueChartInstance = chart;

                const ctx = chart.ctx;
                const area = chart.chartArea;

                ctx.save();
                ctx.beginPath();

                ctx.rect(
                    area.left,
                    area.top,
                    area.width * this.revenueAnimationProgress,
                    area.height
                );

                ctx.clip();
            },

            afterDatasetsDraw: (chart) => {
                chart.ctx.restore();
            }
        }
    ];


    private startRevenueLineAnimation(): void {
        if (this.revenueAnimationFrame !== null) {
            cancelAnimationFrame(this.revenueAnimationFrame);
        }

        if (!this.revenueChartInstance) {
            return;
        }

        this.revenueAnimationProgress = 0;

        const chart = this.revenueChartInstance;
        const duration = this.revenueAnimationDuration;
        let startTime: number | null = null;

        const animate = (timestamp: number): void => {
            if (startTime === null) {
                startTime = timestamp;
            }

            const elapsed = timestamp - startTime;
            const progress = Math.min(elapsed / duration, 1);

            // Accélération douce au début et à la fin.
            this.revenueAnimationProgress =
                progress < 0.5
                    ? 2 * progress * progress
                    : 1 - Math.pow(-2 * progress + 2, 2) / 2;

            chart.draw();

            if (progress < 1) {
                this.revenueAnimationFrame =
                    requestAnimationFrame(animate);
            } else {
                this.revenueAnimationFrame = null;
            }
        };

        this.revenueAnimationFrame =
            requestAnimationFrame(animate);
    }
}
