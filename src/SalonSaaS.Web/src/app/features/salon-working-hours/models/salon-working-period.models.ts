
export interface SalonWorkingPeriodResponse {
    id: string;
    dayOfWeek: number;
    startTime: string;
    endTime: string;
}

export interface GetAllSalonWorkingPeriodsResponse {
    workingPeriods: SalonWorkingPeriodResponse[];
}

export interface CreateSalonWorkingPeriodRequest {
    daysOfWeek: number[];
    startTime: string;
    endTime: string;
}

export interface UpdateSalonWorkingPeriodRequest {
    dayOfWeek: number;
    startTime: string;
    endTime: string;
}
