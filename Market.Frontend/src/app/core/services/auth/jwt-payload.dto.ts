// payload kako dolazi iz JWT-a
export interface JwtPayloadDto {
  sub: string;
  email: string;
  is_admin: string;
  is_doctor: string;
  is_pharmacist: string;
  is_patient: string;
  ver: string;
  iat: number;
  exp: number;
  aud: string;
  iss: string;
}
