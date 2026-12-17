import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// Backend salje ulogu kao tekst (JsonStringEnumConverter), npr. "Doctor"
export type UserRole = 'Admin' | 'Doctor' | 'Pharmacist' | 'Patient';

export class ListUsersRequest extends BasePagedQuery {
    search? : string | null;
    sortBy? : string | null;
    sortDescending? : boolean;
    role? : UserRole | null;        // null = sve uloge
    isEnabled? : boolean | null;    // null = svi statusi
}

export interface ListUsersQueryDto {
    id : number;
    firstname : string;
    lastname : string;
    email : string;
    city : string | null;
    role : UserRole;
    isEnabled : boolean;
    createdAtUtc : string;
}

export type ListUsersResponse = PageResult<ListUsersQueryDto>;

export interface GetUserByIdQueryDto {
    id : number;
    firstname : string;
    lastname : string;
    email : string;
    address : string | null;
    city : string | null;
    role : UserRole;
    isEnabled : boolean;
    createdAtUtc : string;
}

export interface CreateUserCommand {
    firstname : string;
    lastname : string;
    email : string;
    password : string;
    address : string | null;
    city : string | null;
    role : UserRole;
}

export interface UpdateUserCommand {
    firstname : string;
    lastname : string;
    email : string;
    address : string | null;
    city : string | null;
    role : UserRole;
}
