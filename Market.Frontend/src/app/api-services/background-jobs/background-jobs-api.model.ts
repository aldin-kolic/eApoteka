import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export type BackgroundJobStatus = 'Running' | 'Succeeded' | 'Failed';
export type BackgroundJobTrigger = 'Startup' | 'Scheduled' | 'Manual';

export interface BackgroundJobRunDto {
    id: number;
    jobName: string;
    trigger: BackgroundJobTrigger;
    status: BackgroundJobStatus;
    startedAtUtc: string;
    /** null dok proces traje */
    finishedAtUtc: string | null;
    /** Broj napravljenih obavijesti; null dok proces traje i kad nije uspio */
    createdCount: number | null;
    errorMessage: string | null;
}

export interface DailyStockCheckStatusDto {
    /** Da li se provjera pokreće automatski */
    isEnabled: boolean;
    isRunning: boolean;
    /** Posljednje završeno pokretanje */
    lastRun: BackgroundJobRunDto | null;
    /** null kad je automatsko pokretanje isključeno */
    nextRunAtUtc: string | null;
}

/** Historija pokretanja (uvijek najnovije prvo). */
export class ListBackgroundJobRunsRequest extends BasePagedQuery {
    /** null = svi statusi */
    status: BackgroundJobStatus | null = null;
}

export type ListBackgroundJobRunsResponse = PageResult<BackgroundJobRunDto>;
