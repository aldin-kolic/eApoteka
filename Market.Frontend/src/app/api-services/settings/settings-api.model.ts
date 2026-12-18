// Postavke aplikacije: jedan red u bazi, pa nema id-a u rutama ni u komandi.

export interface GetAppSettingsQueryDto {
    expiryWarningDays : number;      // 1..365
    defaultMinStockLevel : number;   // 0..10000
}

export interface UpdateAppSettingsCommand {
    expiryWarningDays : number;
    defaultMinStockLevel : number;
}
