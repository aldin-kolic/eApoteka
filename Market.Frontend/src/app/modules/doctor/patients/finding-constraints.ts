/**
 * Pravila za polja nalaza – isto kao SpecialistFindingEntity.Constraints i validator na backendu.
 */
export const FINDING_CONSTRAINTS = {
  specialistNameMaxLength: 100,
  specialtyMaxLength: 100,
  diagnosisMaxLength: 200,
  descriptionMaxLength: 2000
} as const;

/**
 * MKB-10 sifra: slovo + 2 cifre, opciono tacka + 1-2 cifre (I10, E11.9, J45.0).
 * Isti regex kao na backendu; razmaci sa strane su dozvoljeni (i backend ih skida).
 */
export const DIAGNOSIS_CODE_PATTERN = /^\s*[A-Za-z][0-9]{2}(\.[0-9]{1,2})?\s*$/;
