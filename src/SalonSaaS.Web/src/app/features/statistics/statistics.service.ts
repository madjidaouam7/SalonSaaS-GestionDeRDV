import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export type StatisticsPeriod =
    | 'Today'
    | 'ThisWeek'
    | 'ThisMonth'
    | 'ThisYear'
    | 'Custom';

export interface StatisticsResponse {
    startDate: string;
    endDate: string;
    revenue: number;
    previousPeriodRevenue: number;
    revenueChangePercentage: number | null;
    averageTicket: number;
    financialCompletedAppointments: number;
    completedAppointments: number;
    cancelledAppointments: number;
    noShowAppointments: number;
    upcomingAppointments: number;
    realizationRate: number;
    revenuePoints: RevenuePoint[];
}

export interface RevenuePoint {
    date: string;
    revenue: number;
}

@Injectable({
    providedIn: 'root'
})
export class StatisticsService {
    private readonly http = inject(HttpClient);
    private readonly apiUrl = '/api/owner/appointments/statistics';

    getStatistics(
        period: StatisticsPeriod,
        customStartDate?: string,
        customEndDate?: string
    ): Observable<StatisticsResponse> {
        let params = new HttpParams().set('period', period);

        if (period === 'Custom') {
            if (customStartDate) {
                params = params.set('customStartDate', customStartDate);
            }

            if (customEndDate) {
                params = params.set('customEndDate', customEndDate);
            }
        }

        return this.http.get<StatisticsResponse>(
            this.apiUrl,
            { params }
        );
    }
}
