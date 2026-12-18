// Postoji samo jedna apoteka (jedan red u bazi), pa nema id-a u rutama ni u komandi.

export interface GetPharmacyQueryDto {
    id : number;
    name : string;
    address : string;
    city : string;
    phone : string;
    email : string;
    workingHours : string | null;
}

export interface UpdatePharmacyCommand {
    name : string;
    address : string;
    city : string;
    phone : string;
    email : string;
    workingHours : string | null;
}
