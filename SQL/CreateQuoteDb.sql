-- ============================================================
-- Script: CreateQuoteDb.sql
-- Base de datos: InsuranceQuoteDB
-- Descripción: Crea la BD y tabla principal para cotizaciones
-- ============================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'InsuranceQuoteDB')
BEGIN
    CREATE DATABASE InsuranceQuoteDB;
END
GO

USE InsuranceQuoteDB;
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'InsuranceQuotes')
BEGIN
    CREATE TABLE InsuranceQuotes (
        Id                          INT IDENTITY(1,1) PRIMARY KEY,
        CreatedAt                   DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        Status                      NVARCHAR(50) NOT NULL DEFAULT 'Draft',

        -- Paso 1: Información del Solicitante
        ApplicantName               NVARCHAR(300) NOT NULL,
        YearsInBusiness             INT NOT NULL DEFAULT 0,
        OperationsDescription       NVARCHAR(2000) NULL,
        HasOtherOperations          BIT NOT NULL DEFAULT 0,
        OtherOperationsExplanation  NVARCHAR(1000) NULL,
        ContractorLicenseNumber     NVARCHAR(100) NOT NULL,
        StatesOfOperation           NVARCHAR(500) NOT NULL,
        WorksInNYBoroughs           BIT NOT NULL DEFAULT 0,
        OtherBusinessNames          NVARCHAR(1000) NULL,
        OtherBusinessOperations     NVARCHAR(1000) NULL,
        OwnsOtherBusiness           BIT NOT NULL DEFAULT 0,
        OtherBusinessNameAndOwnership NVARCHAR(500) NULL,
        OtherBusinessOperationsDetail NVARCHAR(1000) NULL,

        -- Paso 2: Operaciones y Finanzas
        PctGeneralContractor        DECIMAL(5,2) NOT NULL DEFAULT 0,
        PctSubcontractor            DECIMAL(5,2) NOT NULL DEFAULT 0,
        PctConstructionManager      DECIMAL(5,2) NOT NULL DEFAULT 0,
        UsesSubcontractors          BIT NOT NULL DEFAULT 0,
        SubcontractedWorkPct        DECIMAL(5,2) NULL,
        AnnualSubcontractingCost    DECIMAL(18,2) NULL,
        CollectsCertificates        BIT NOT NULL DEFAULT 0,
        SubcontractorRequiredLimit  DECIMAL(18,2) NULL,
        EstimatedPayroll            DECIMAL(18,2) NOT NULL DEFAULT 0,
        EstimatedSubContractCost    DECIMAL(18,2) NOT NULL DEFAULT 0,
        EstimatedGrossReceipts      DECIMAL(18,2) NOT NULL DEFAULT 0,
        FullTimeEmployees           INT NOT NULL DEFAULT 0,
        PartTimeEmployees           INT NOT NULL DEFAULT 0,
        Owners                      INT NOT NULL DEFAULT 1,
        GrossReceiptsYear1          DECIMAL(18,2) NULL,
        GrossReceiptsYear2          DECIMAL(18,2) NULL,
        GrossReceiptsYear3          DECIMAL(18,2) NULL,
        GrossReceiptsYear4          DECIMAL(18,2) NULL,

        -- Paso 3: Distribución de Trabajo
        PctResidential              DECIMAL(5,2) NOT NULL DEFAULT 0,
        PctResidentialNewConstruction DECIMAL(5,2) NOT NULL DEFAULT 0,
        PctResidentialRemodeling    DECIMAL(5,2) NOT NULL DEFAULT 0,
        PctCommercial               DECIMAL(5,2) NOT NULL DEFAULT 0,
        PctCommercialNewConstruction DECIMAL(5,2) NOT NULL DEFAULT 0,
        PctCommercialRemodeling     DECIMAL(5,2) NOT NULL DEFAULT 0,
        OtherWorkType               NVARCHAR(200) NULL,
        PctOtherWork                DECIMAL(5,2) NOT NULL DEFAULT 0,
        WorkTypesJson               NVARCHAR(MAX) NULL,

        -- Paso 4: Proyectos
        LargestProject1             NVARCHAR(1000) NULL,
        LargestProject2             NVARCHAR(1000) NULL,
        LargestProject3             NVARCHAR(1000) NULL,
        LargestProject4             NVARCHAR(1000) NULL,
        CurrentPlannedProjects      NVARCHAR(2000) NULL,
        NewHomesNextYear            INT NULL,
        HasBuiltHomeFromGround      BIT NOT NULL DEFAULT 0,
        HomeBuiltHowLongAgo         NVARCHAR(100) NULL,
        HomeBuiltHowMany            INT NULL,
        AdditionalInsuredEndorsements INT NULL,
        WaiversOfSubrogation        INT NULL,

        -- Paso 5: Detalles de Operaciones
        LicenseUsedByOthers         BIT NOT NULL DEFAULT 0,
        LicensingAuthorityAction    BIT NOT NULL DEFAULT 0,
        WorksOnHillsides            BIT NOT NULL DEFAULT 0,
        HillsidesExplanation        NVARCHAR(500) NULL,
        UsesScaffolding             BIT NOT NULL DEFAULT 0,
        ScaffoldingExplanation      NVARCHAR(500) NULL,
        InvolvedInBlasting          BIT NOT NULL DEFAULT 0,
        BlastingExplanation         NVARCHAR(500) NULL,
        PerformsEIFS                BIT NOT NULL DEFAULT 0,
        SubcontractorsPerformEIFS   BIT NOT NULL DEFAULT 0,
        WorksOnOver4Stories         BIT NOT NULL DEFAULT 0,
        Over4StoriesExplanation     NVARCHAR(500) NULL,
        WorksAbove2Stories          BIT NOT NULL DEFAULT 0,
        Above2StoriesPct            DECIMAL(5,2) NULL,
        Above2StoriesMaxHeight      NVARCHAR(100) NULL,
        Above2StoriesDescription    NVARCHAR(500) NULL,
        WorksAtAirports             BIT NOT NULL DEFAULT 0,
        AirportsExplanation         NVARCHAR(500) NULL,
        UsesCranes                  BIT NOT NULL DEFAULT 0,
        CranesExplanation           NVARCHAR(500) NULL,
        InvolvedInHazardousMaterials BIT NOT NULL DEFAULT 0,
        WorksOnFuelTanks            BIT NOT NULL DEFAULT 0,

        -- Paso 6: Trabajo Especializado
        IsRoofingContractor         BIT NOT NULL DEFAULT 0,
        RoofingTypesJson            NVARCHAR(MAX) NULL,
        CertaCertified              BIT NOT NULL DEFAULT 0,
        PerformsMoldRemediation     BIT NOT NULL DEFAULT 0,
        SubcontractorsMoldRemediation BIT NOT NULL DEFAULT 0,
        MoldCoverageInPlace         BIT NOT NULL DEFAULT 0,
        MoldCarrierName             NVARCHAR(200) NULL,
        WorksBelowGrade             BIT NOT NULL DEFAULT 0,
        MaxDepthFeet                DECIMAL(10,2) NULL,
        BelowGradePctOperations     DECIMAL(5,2) NULL,
        ShoreUnderpinningWork       BIT NOT NULL DEFAULT 0,
        ShoreWorkExplanation        NVARCHAR(500) NULL,
        WorksUnderLongshoremansAct  BIT NOT NULL DEFAULT 0,
        HasFormalSafetyProgram      BIT NOT NULL DEFAULT 0,

        -- Paso 7: Residencial / Multi-familiar
        WorksOnCondos               BIT NOT NULL DEFAULT 0,
        CondoIsNewConstruction      BIT NOT NULL DEFAULT 0,
        CondoNewConstructionPct     DECIMAL(5,2) NULL,
        CondoCoveredByWrap          BIT NOT NULL DEFAULT 0,
        CondoMaxUnitsInDevelopment  INT NULL,
        CondoMaxUnitsWorkedOn       INT NULL,
        CondoIsRepair               BIT NOT NULL DEFAULT 0,
        CondoRepairPct              DECIMAL(5,2) NULL,
        CondoRepairForWhom          NVARCHAR(100) NULL,
        WorksOnApartments           BIT NOT NULL DEFAULT 0,
        ApartmentIsNewConstruction  BIT NOT NULL DEFAULT 0,
        ApartmentTotalUnits         INT NULL,
        ApartmentRepairOnly         BIT NOT NULL DEFAULT 0,
        WorksOnDuplexes             BIT NOT NULL DEFAULT 0,
        DuplexMaxInDevelopment      INT NULL,
        DuplexIndividuallyOwned     BIT NOT NULL DEFAULT 0,
        HasWorkedOnDuplexes         BIT NOT NULL DEFAULT 0,
        DuplexHowLongAgo            NVARCHAR(100) NULL,
        WorksOnNewTracts            BIT NOT NULL DEFAULT 0,
        TractPctOperations          DECIMAL(5,2) NULL,
        TractMaxHomesInDevelopment  INT NULL,
        TractMaxHomesWorkedOn       INT NULL,
        WorksWithNationalBuilders   BIT NOT NULL DEFAULT 0,
        NationalBuildersDetail      NVARCHAR(500) NULL,
        HasWorkedOnNewCondos        BIT NOT NULL DEFAULT 0,
        CondosHowLongAgo            NVARCHAR(100) NULL,
        HasWorkedOnNewApartments    BIT NOT NULL DEFAULT 0,
        ApartmentsHowLongAgo        NVARCHAR(100) NULL,
        ApartmentBuildingTotalUnits INT NULL,
        HasWorkedOnNewTracts        BIT NOT NULL DEFAULT 0,
        TractsHowLongAgo            NVARCHAR(100) NULL,
        TractsTotalUnits            INT NULL,
        HasWrapOcipProjects         BIT NOT NULL DEFAULT 0,
        WrapPayroll                 DECIMAL(18,2) NULL,
        WrapSubcosts                DECIMAL(18,2) NULL,
        WrapReceipts                DECIMAL(18,2) NULL,
        HasWorkedOnAssistedLiving   BIT NOT NULL DEFAULT 0,
        AssistedLivingHowLongAgo    NVARCHAR(100) NULL,
        AssistedLivingTotalUnits    INT NULL,
        ConvertsApartmentsToCondos  BIT NOT NULL DEFAULT 0,

        -- Paso 8: Reclamaciones
        HasUnusualExposures         BIT NOT NULL DEFAULT 0,
        UnusualExposuresExplanation NVARCHAR(1000) NULL,
        HasLossesOrClaims           BIT NOT NULL DEFAULT 0,
        HasPendingClaims            BIT NOT NULL DEFAULT 0,
        HasPreExistingConditions    BIT NOT NULL DEFAULT 0,
        AccusedOfFaultyConstruction BIT NOT NULL DEFAULT 0,
        AccusedOfBreachOfContract   BIT NOT NULL DEFAULT 0,
        FiledMechanicLiens          BIT NOT NULL DEFAULT 0,
        ApplicantSignature          NVARCHAR(500) NOT NULL,
        ApplicantNameAndTitle       NVARCHAR(300) NOT NULL,
        SignatureDate               DATE NOT NULL
    );
END
GO

-- Índice para búsquedas por solicitante
CREATE INDEX IF NOT EXISTS IX_InsuranceQuotes_ApplicantName
    ON InsuranceQuotes(ApplicantName);
GO

PRINT 'Base de datos InsuranceQuoteDB creada exitosamente.';
GO
