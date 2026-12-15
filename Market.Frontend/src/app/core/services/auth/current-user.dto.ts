export interface CurrentUserDto {
  userId: number;
  email: string;
  isAdmin: boolean;
  isDoctor: boolean;
  isPharmacist: boolean;
  isPatient: boolean;
  tokenVersion: number;
}
