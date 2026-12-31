```mermaid
classDiagram
    direction LR

    class BaseEntity {
        +int Id
        +bool IsDeleted
        +DateTime CreatedAtUtc
        +DateTime? ModifiedAtUtc
    }
    note for BaseEntity "Sve klase nasljeđuju BaseEntity"

    class User {
        +string Firstname
        +string Lastname
        +string Email
        +string PasswordHash
        +string? Address
        +string? City
        +bool IsAdmin
        +bool IsDoctor
        +bool IsPharmacist
        +bool IsPatient
        +bool IsEnabled
        +List~Notification~ Notifications
    }

    class Patient {
        +string Jmbg
        +string FirstName
        +string LastName
        +DateOnly DateOfBirth
        +string? Phone
        +string? Address
        +string? City
        +int DoctorId
        +User Doctor
        +int? UserId
        +User? User
        +List~SpecialistFinding~ Findings
        +List~Therapy~ Therapies
    }

    class SpecialistFinding {
        +int PatientId
        +Patient Patient
        +string SpecialistName
        +string Specialty
        +DateOnly FindingDate
        +string DiagnosisCode
        +string Diagnosis
        +string Description
    }

    class Medicine {
        +string Name
        +string AtcCode
        +string Form
        +string Manufacturer
        +bool IsOnList
        +int PackageSize
        +int? UnitsPerPiece
        +decimal Price
        +decimal? ParticipationAmount
        +int MinStockLevel
        +List~StockBatch~ StockBatches
    }

    class StockBatch {
        +int MedicineId
        +Medicine Medicine
        +string BatchNumber
        +DateOnly ExpiryDate
        +int QuantityReceived
        +int QuantityAvailable
        +byte[] RowVersion
    }

    class TherapyRequest {
        +int PatientId
        +Patient Patient
        +int DoctorId
        +User Doctor
        +int MedicineId
        +Medicine Medicine
        +string Note
        +TherapyRequestStatus Status
        +string? DoctorComment
    }

    class Therapy {
        +int PatientId
        +Patient Patient
        +int DoctorId
        +User Doctor
        +int? TherapyRequestId
        +TherapyRequest? TherapyRequest
        +int? SpecialistFindingId
        +SpecialistFinding? SpecialistFinding
        +string DiagnosisCode
        +string Diagnosis
        +DateOnly StartDate
        +int DurationDays
        +Guid QrCode
        +List~TherapyItem~ Items
    }

    class TherapyItem {
        +int TherapyId
        +Therapy Therapy
        +int MedicineId
        +Medicine Medicine
        +string Dosage
        +int BoxesNeeded
        +string? Instructions
    }

    class Dispensing {
        +int PatientId
        +Patient Patient
        +int PharmacistId
        +User Pharmacist
        +int? TherapyId
        +Therapy? Therapy
        +DispensingStatus Status
        +decimal TotalFullPrice
        +decimal TotalToPay
        +DateTime? CancelledAtUtc
        +int? CancelledById
        +User? CancelledBy
        +string? CancellationReason
        +List~DispensingItem~ Items
        +Payment? Payment
    }

    class DispensingItem {
        +int DispensingId
        +Dispensing Dispensing
        +int StockBatchId
        +StockBatch StockBatch
        +int MedicineId
        +Medicine Medicine
        +int? TherapyItemId
        +TherapyItem? TherapyItem
        +int Quantity
        +decimal UnitPrice
        +decimal PatientPays
        +bool PrescriptionConfirmed
    }

    class Payment {
        +int DispensingId
        +Dispensing Dispensing
        +int CurrencyId
        +Currency Currency
        +decimal Amount
        +decimal AmountInBam
        +decimal ExchangeRate
        +Refund? Refund
    }

    note for Payment "Najviše jedna po izdavanju; kurs se čuva iz trenutka uplate"

    class Refund {
        +int PaymentId
        +Payment Payment
        +int CurrencyId
        +Currency Currency
        +decimal Amount
        +decimal AmountInBam
        +decimal ExchangeRate
    }

    note for Refund "Prepisuje valutu, iznos i kurs uplate"

    class Currency {
        +string Code
        +string Name
        +string Symbol
        +int DecimalPlaces
        +bool IsBase
        +bool IsEnabled
        +List~ExchangeRate~ ExchangeRates
    }

    class ExchangeRate {
        +int CurrencyId
        +Currency Currency
        +decimal RateToBase
        +DateTime ValidFromUtc
        +string Source
    }

    class Notification {
        +int UserId
        +User User
        +NotificationType Type
        +string Subject
        +int? MedicineId
        +Medicine? Medicine
        +int? StockBatchId
        +StockBatch? StockBatch
        +bool IsRead
    }

    class Pharmacy {
        +string Name
        +string Address
        +string City
        +string Phone
        +string Email
        +string? WorkingHours
    }

    class BackgroundJobRun {
        +string JobName
        +BackgroundJobTrigger Trigger
        +BackgroundJobStatus Status
        +DateTime StartedAtUtc
        +DateTime? FinishedAtUtc
        +int? CreatedCount
        +string? ErrorMessage
    }
    note for BackgroundJobRun "Najviše jedan red Running po procesu"

    class AppSettings {
        +int ExpiryWarningDays
        +int DefaultMinStockLevel
    }

    class Jmbg {
        <<static>>
        +IsValid(string? jmbg)$ bool
        +TryGetDateOfBirth(string? jmbg, out DateOnly dateOfBirth)$ bool
        -ControlDigit(string first12)$ int
    }
    note for Jmbg "Pravila JMBG-a (13 cifara, datum, kontrolna cifra) na jednom mjestu"

    class Dosage {
        <<static>>
        +IsValid(string? dosage, bool inUnits)$ bool
        +DailyDose(string dosage)$ int
    }
    note for Dosage "Ujutro-podne-naveče: 1-0-1 ili u jedinicama 12-0-20"

    class BoxCalculator {
        <<static>>
        +Calculate(string dosage, int durationDays, int packageSize, int? unitsPerPiece)$ int
    }

    class PickupSchedule {
        <<static>>
        +int PeriodDays$
        +AllowedBoxes(TherapyItem item, DateOnly startDate, int durationDays, IReadOnlyCollection~Pickup~ pickups, DateOnly today)$ int
        +Upcoming(TherapyItem item, DateOnly startDate, int durationDays, IReadOnlyCollection~Pickup~ pickups, DateOnly today)$ IReadOnlyList~Pickup~
    }
    note for PickupSchedule "Podiže se samo za tekući mjesec (30 dana), propušteni propada"

    class FefoAllocator {
        <<static>>
        +Allocate(IEnumerable~StockBatch~ batches, int quantity, DateOnly today)$ IReadOnlyList~FefoAllocation~
    }
    note for FefoAllocator "Prvo serija kojoj najprije ističe rok; null = nema dovoljno"

    class PriceCalculator {
        <<static>>
        +Calculate(bool isOnList, decimal price, decimal? participation, int quantity)$ PriceResult
    }
    note for PriceCalculator "S liste: participacija, van liste: puna cijena"

    note for Therapy "QrCode je slučajan kod, bez podataka o pacijentu"

    class TherapyRequestStatus {
        <<enumeration>>
        Pending
        Approved
        Rejected
    }

    class BackgroundJobStatus {
        <<enumeration>>
        Running
        Succeeded
        Failed
    }

    class BackgroundJobTrigger {
        <<enumeration>>
        Startup
        Scheduled
        Manual
    }

    class NotificationType {
        <<enumeration>>
        TherapyRequestApproved
        TherapyRequestRejected
        TherapyPrescribed
        LowStock
        BatchExpiring
    }

    class DispensingStatus {
        <<enumeration>>
        Completed
        Cancelled
    }

    %% Veze: "1" -- "*" znači jedan prema više
    User "1" -- "*" Patient : doktor
    User "1" -- "0..1" Patient : nalog
    User "1" -- "*" Notification
    Medicine "0..1" -- "*" Notification
    StockBatch "0..1" -- "*" Notification
    Patient "1" -- "*" SpecialistFinding
    Patient "1" -- "*" TherapyRequest
    Patient "1" -- "*" Therapy
    Patient "1" -- "*" Dispensing
    User "1" -- "*" TherapyRequest : doktor
    User "1" -- "*" Therapy : doktor
    Medicine "1" -- "*" TherapyRequest
    TherapyRequest "0..1" -- "0..1" Therapy
    SpecialistFinding "0..1" -- "*" Therapy
    Therapy "1" *-- "*" TherapyItem
    Medicine "1" -- "*" TherapyItem
    Medicine "1" -- "*" StockBatch
    Therapy "0..1" -- "*" Dispensing
    User "1" -- "*" Dispensing : farmaceut
    User "0..1" -- "*" Dispensing : stornirao
    Dispensing "1" *-- "*" DispensingItem
    StockBatch "1" -- "*" DispensingItem
    Medicine "1" -- "*" DispensingItem
    TherapyItem "0..1" -- "*" DispensingItem
    Dispensing "1" -- "0..1" Payment
    Currency "1" -- "*" Payment
    Currency "1" *-- "*" ExchangeRate
    Payment "1" -- "0..1" Refund
    Currency "1" -- "*" Refund

    Patient ..> Jmbg : provjera JMBG-a
    TherapyItem ..> Dosage : provjera doziranja
    BoxCalculator ..> Dosage : dnevna doza
    PickupSchedule ..> Dosage : dnevna doza
    FefoAllocator ..> StockBatch : bira serije
    DispensingItem ..> PriceCalculator : obračun cijene
    TherapyRequest --> TherapyRequestStatus
    Dispensing --> DispensingStatus
    Notification --> NotificationType
    BackgroundJobRun --> BackgroundJobStatus
    BackgroundJobRun --> BackgroundJobTrigger
```