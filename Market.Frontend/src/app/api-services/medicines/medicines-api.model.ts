import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export class ListMedicinesRequest extends BasePagedQuery {
    search? : string | null;
    sortBy? : string | null;
    sortDescending? : boolean;
}

export interface ListMedicinesQueryDto {
    id : number;
    name : string;
    atcCode : string;
    form : string;
    manufacturer : string;
    isOnList : boolean;
    packageSize : number;
    price : number;
    participationAmount : number | null; 
    minStockLevel : number;
}

export type ListMedicinesResponse = PageResult<ListMedicinesQueryDto>;

/** Izbor lijeka u formama - smije svaki prijavljeni, bez cijena. */
export class LookupMedicinesRequest extends BasePagedQuery {
    search?: string | null;
    medicineId?: number | null;
}

export interface LookupMedicinesQueryDto {
    id: number;
    name: string;
    form: string;
    /** Broj jedinica u jednom komadu (inzulin); null = dozira se u komadima. */
    unitsPerPiece: number | null;
}

export type LookupMedicinesResponse = PageResult<LookupMedicinesQueryDto>;

export interface GetMedicineByIdQueryDto {
    id : number;
    name : string;
    atcCode : string;
    form : string;
    manufacturer : string;
    isOnList : boolean;
    packageSize : number;
    unitsPerPiece : number | null;
    price : number;
    participationAmount : number | null;
    minStockLevel : number;
}

export interface CreateMedicineCommand {
    name : string;
    atcCode : string;
    form : string;
    manufacturer : string;
    isOnList : boolean;
    packageSize : number;
    unitsPerPiece : number | null;
    price : number;
    participationAmount : number | null;
    minStockLevel : number; 
}

export interface UpdateMedicineCommand {
    name : string;
    atcCode : string;
    form : string;
    manufacturer : string;
    isOnList : boolean;
    packageSize : number;
    unitsPerPiece : number | null;
    price : number;
    participationAmount : number | null;
    minStockLevel : number; 
}