/** Ista ogranicenja kao na backendu (TherapyEntity.Constraints i TherapyItemEntity.Constraints). */
export const THERAPY_CONSTRAINTS = {
  maxItems: 10,
  instructionsMaxLength: 500,
  minDurationDays: 1,
  maxDurationDays: 90,
} as const;
