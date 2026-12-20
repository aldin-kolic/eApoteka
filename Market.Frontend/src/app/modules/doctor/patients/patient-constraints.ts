/**
 * Pravila za polja pacijenta – isto kao PatientEntity.Constraints i validator na backendu.
 * Pravila JMBG-a su u core/forms/validators.ts (AppValidators.jmbg).
 */
export const PATIENT_CONSTRAINTS = {
  jmbgLength: 13,
  firstNameMaxLength: 100,
  lastNameMaxLength: 100,
  phoneMaxLength: 20,
  addressMaxLength: 100,
  cityMaxLength: 50
} as const;

/** Telefon: cifre, razmak i znakovi + - / ( )  (isto pravilo kao kod apoteke i na backendu). */
export const PHONE_PATTERN = /^[0-9+\-/() ]+$/;
