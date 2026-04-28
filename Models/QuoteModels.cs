using System.ComponentModel.DataAnnotations;

namespace InsuranceQuoteApp.Models
{
    // ── Paso 1: Información del Solicitante ──────────────────────────────
    public class Step1Model
    {
        [Required(ErrorMessage = "El nombre del solicitante es requerido")]
        [Display(Name = "Nombre del Solicitante")]
        public string ApplicantName { get; set; } = "";

        [Required, Range(0, 200)]
        [Display(Name = "Años en el negocio bajo el nombre actual")]
        public int YearsInBusiness { get; set; }

        [Required]
        [Display(Name = "Describa sus operaciones")]
        public string OperationsDescription { get; set; } = "";

        [Display(Name = "¿Tiene otras operaciones activas o inactivas?")]
        public bool HasOtherOperations { get; set; }

        [Display(Name = "Si es sí, explique")]
        public string? OtherOperationsExplanation { get; set; }

        [Required]
        [Display(Name = "Número de licencia de contratista")]
        public string ContractorLicenseNumber { get; set; } = "";

        [Required]
        [Display(Name = "Estados en los que opera")]
        public string StatesOfOperation { get; set; } = "";

        [Display(Name = "¿Trabaja en los cinco condados de Nueva York?")]
        public bool WorksInNYBoroughs { get; set; }

        [Display(Name = "Otros nombres de negocio y licencias (últimos 10 años)")]
        public string? OtherBusinessNames { get; set; }

        [Display(Name = "¿Cuáles eran las operaciones?")]
        public string? OtherBusinessOperations { get; set; }

        [Display(Name = "¿Opera actualmente otro negocio?")]
        public bool OwnsOtherBusiness { get; set; }

        [Display(Name = "Nombre y porcentaje de propiedad")]
        public string? OtherBusinessNameAndOwnership { get; set; }

        [Display(Name = "¿Cuáles son las operaciones del otro negocio?")]
        public string? OtherBusinessOperationsDetail { get; set; }
    }

    // ── Paso 2: Operaciones y Finanzas ───────────────────────────────────
    public class Step2Model
    {
        [Range(0, 100, ErrorMessage = "El valor debe estar entre 0 y 100")]
        [Display(Name = "% Contratista General")]
        public decimal PctGeneralContractor { get; set; }

        [Range(0, 100, ErrorMessage = "El valor debe estar entre 0 y 100")]
        [Display(Name = "% Subcontratista")]
        public decimal PctSubcontractor { get; set; }

        [Range(0, 100, ErrorMessage = "El valor debe estar entre 0 y 100")]
        [Display(Name = "% Gerente de Construcción")]
        public decimal PctConstructionManager { get; set; }

        // Validación personalizada para unir los 3 porcentajes de Contractor
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (PctGeneralContractor + PctSubcontractor + PctConstructionManager != 100)
            {
                yield return new ValidationResult(
                    "La suma de los tres campos debe ser exactamente 100.",
                    new[] { nameof(PctGeneralContractor), nameof(PctSubcontractor), nameof(PctConstructionManager) } // Campos asociados al error
                );
            }
        }

        [Display(Name = "¿Utiliza Subcontratistas?")]
        public bool UsesSubcontractors { get; set; }

        [Range(0, 100)]
        [Display(Name = "% de trabajo subcontratado")]
        public decimal? SubcontractedWorkPct { get; set; }

        [Display(Name = "Costo anual de subcontratación ($)")]
        public decimal? AnnualSubcontractingCost { get; set; }

        [Display(Name = "¿Recolecta certificados de todos los subcontratistas?")]
        public bool CollectsCertificates { get; set; }

        [Display(Name = "Límite requerido de subcontratistas ($)")]
        public decimal? SubcontractorRequiredLimit { get; set; }

        [Display(Name = "Nómina estimada próximos 12 meses ($)")]
        public decimal EstimatedPayroll { get; set; }

        [Display(Name = "Costo de subcontratos estimado ($)")]
        public decimal EstimatedSubContractCost { get; set; }

        [Display(Name = "Ingresos brutos estimados ($)")]
        public decimal EstimatedGrossReceipts { get; set; }

        [Display(Name = "# Empleados tiempo completo")]
        public int FullTimeEmployees { get; set; }

        [Display(Name = "# Empleados tiempo parcial")]
        public int PartTimeEmployees { get; set; }

        [Display(Name = "# Propietarios")]
        public int Owners { get; set; }

        [Display(Name = "Ingresos brutos Año 1 ($)")]
        public decimal? GrossReceiptsYear1 { get; set; }

        [Display(Name = "Ingresos brutos Año 2 ($)")]
        public decimal? GrossReceiptsYear2 { get; set; }

        [Display(Name = "Ingresos brutos Año 3 ($)")]
        public decimal? GrossReceiptsYear3 { get; set; }

        [Display(Name = "Ingresos brutos Año 4 ($)")]
        public decimal? GrossReceiptsYear4 { get; set; }
    }

    // ── Paso 3: Tipo de Trabajo ──────────────────────────────────────────
    public class Step3Model
    {
        [Range(0, 100)]
        [Display(Name = "% Residencial")]
        public decimal PctResidential { get; set; }

        [Range(0, 100)]
        [Display(Name = "  % Nueva Construcción Residencial")]
        public decimal PctResidentialNewConstruction { get; set; }

        [Range(0, 100)]
        [Display(Name = "  % Remodelación/Reparación Residencial")]
        public decimal PctResidentialRemodeling { get; set; }

        [Range(0, 100)]
        [Display(Name = "% Comercial")]
        public decimal PctCommercial { get; set; }

        [Range(0, 100)]
        [Display(Name = "  % Nueva Construcción Comercial")]
        public decimal PctCommercialNewConstruction { get; set; }

        [Range(0, 100)]
        [Display(Name = "  % Remodelación/Reparación Comercial")]
        public decimal PctCommercialRemodeling { get; set; }

        [Display(Name = "Otro tipo de trabajo")]
        public string? OtherWorkType { get; set; }

        [Range(0, 100)]
        public decimal PctOtherWork { get; set; }

        // Tabla de tipos de trabajo (% Directo / % Subcontratado)
        public WorkTypeRow[] WorkTypes { get; set; } = WorkTypeRow.DefaultRows();
    }

    public class WorkTypeRow
    {
        public string WorkType { get; set; } = "";
        [Range(0, 100)] public decimal? PctDirect { get; set; }
        [Range(0, 100)] public decimal? PctSubbed { get; set; }

        public static WorkTypeRow[] DefaultRows() => new[]
        {
            new WorkTypeRow { WorkType = "Airport Runways" },
            new WorkTypeRow { WorkType = "Blasting" },
            new WorkTypeRow { WorkType = "Bridge Building" },
            new WorkTypeRow { WorkType = "Carpentry" },
            new WorkTypeRow { WorkType = "Concrete" },
            new WorkTypeRow { WorkType = "Demolition" },
            new WorkTypeRow { WorkType = "Drilling" },
            new WorkTypeRow { WorkType = "Drywall" },
            new WorkTypeRow { WorkType = "Earthquake" },
            new WorkTypeRow { WorkType = "Electrical" },
            new WorkTypeRow { WorkType = "Excavation" },
            new WorkTypeRow { WorkType = "HVAC" },
            new WorkTypeRow { WorkType = "Grading" },
            new WorkTypeRow { WorkType = "Insulation" },
            new WorkTypeRow { WorkType = "Maintenance" },
            new WorkTypeRow { WorkType = "Masonry" },
            new WorkTypeRow { WorkType = "Mechanical" },
            new WorkTypeRow { WorkType = "Painting" },
            new WorkTypeRow { WorkType = "Plastering" },
            new WorkTypeRow { WorkType = "Plumbing" },
            new WorkTypeRow { WorkType = "Roofing" },
            new WorkTypeRow { WorkType = "Seismic/Retrofitting" },
            new WorkTypeRow { WorkType = "Sewer" },
            new WorkTypeRow { WorkType = "Steel/Structural" },
            new WorkTypeRow { WorkType = "Steel/Ornamental" },
            new WorkTypeRow { WorkType = "Street/Road" },
            new WorkTypeRow { WorkType = "Traffic Signals" },
            new WorkTypeRow { WorkType = "Water/Gas Mains" },
            new WorkTypeRow { WorkType = "Window Install" },
            new WorkTypeRow { WorkType = "Other" },
        };
    }

    // ── Paso 4: Proyectos e Historial ────────────────────────────────────
    public class Step4Model
    {
        [Display(Name = "Proyecto 1 (descripción y valor)")]
        public string? LargestProject1 { get; set; }

        [Display(Name = "Proyecto 2 (descripción y valor)")]
        public string? LargestProject2 { get; set; }

        [Display(Name = "Proyecto 3 (descripción y valor)")]
        public string? LargestProject3 { get; set; }

        [Display(Name = "Proyecto 4 (descripción y valor)")]
        public string? LargestProject4 { get; set; }

        [Display(Name = "Proyectos actuales o planificados para el próximo año")]
        public string? CurrentPlannedProjects { get; set; }

        [Display(Name = "¿Cuántas casas nuevas construirá desde cero el próximo año?")]
        public int? NewHomesNextYear { get; set; }

        [Display(Name = "¿Ha construido alguna vez una casa desde cero?")]
        public bool HasBuiltHomeFromGround { get; set; }

        [Display(Name = "¿Hace cuánto tiempo?")]
        public string? HomeBuiltHowLongAgo { get; set; }

        [Display(Name = "¿Cuántas?")]
        public int? HomeBuiltHowMany { get; set; }

        [Display(Name = "# Endosos de asegurado adicional esperados el próximo año")]
        public int? AdditionalInsuredEndorsements { get; set; }

        [Display(Name = "# Renuncias de Subrogación esperadas el próximo año")]
        public int? WaiversOfSubrogation { get; set; }
    }

    // ── Paso 5: Detalles de Operaciones ─────────────────────────────────
    public class Step5Model
    {
        [Display(Name = "¿Ha permitido que su licencia sea usada por otro contratista?")]
        public bool LicenseUsedByOthers { get; set; }

        [Display(Name = "¿Alguna autoridad de licencias ha tomado acción en su contra?")]
        public bool LicensingAuthorityAction { get; set; }

        [Display(Name = "¿Ha construido o construirá en laderas, terraplenes, rellenos o zonas de subsidencia?")]
        public bool WorksOnHillsides { get; set; }

        [Display(Name = "Si es sí, explique")]
        public string? HillsidesExplanation { get; set; }

        [Display(Name = "¿Utiliza andamios?")]
        public bool UsesScaffolding { get; set; }

        [Display(Name = "Si es sí, explique")]
        public string? ScaffoldingExplanation { get; set; }

        [Display(Name = "¿Ha estado involucrado en operaciones de voladura u otras actividades de alto riesgo?")]
        public bool InvolvedInBlasting { get; set; }

        [Display(Name = "Si es sí, explique")]
        public string? BlastingExplanation { get; set; }

        [Display(Name = "¿Realiza trabajo de estuco sintético (EIFS)?")]
        public bool PerformsEIFS { get; set; }

        [Display(Name = "¿Algún subcontratista suyo realiza trabajo EIFS?")]
        public bool SubcontractorsPerformEIFS { get; set; }

        [Display(Name = "¿Ha construido/demolido estructuras de más de 4 pisos?")]
        public bool WorksOnOver4Stories { get; set; }

        [Display(Name = "Si es sí, explique")]
        public string? Over4StoriesExplanation { get; set; }

        [Display(Name = "¿Realiza trabajo por encima de 2 pisos (sin remodelación interior)?")]
        public bool WorksAbove2Stories { get; set; }

        [Range(0, 100)]
        [Display(Name = "¿Qué porcentaje?")]
        public decimal? Above2StoriesPct { get; set; }

        [Display(Name = "Altura máxima")]
        public string? Above2StoriesMaxHeight { get; set; }

        [Display(Name = "Describa")]
        public string? Above2StoriesDescription { get; set; }

        [Display(Name = "¿Realiza algún trabajo en Aeropuertos?")]
        public bool WorksAtAirports { get; set; }

        [Display(Name = "Si es sí, explique")]
        public string? AirportsExplanation { get; set; }

        [Display(Name = "¿Es dueño, arrienda o subcontrata grúas?")]
        public bool UsesCranes { get; set; }

        [Display(Name = "Si es sí, explique")]
        public string? CranesExplanation { get; set; }

        [Display(Name = "¿Ha estado involucrado en remoción de asbesto, PCB u otros materiales peligrosos?")]
        public bool InvolvedInHazardousMaterials { get; set; }

        [Display(Name = "¿Remoción o trabajo en tanques de combustible o tuberías?")]
        public bool WorksOnFuelTanks { get; set; }
    }

    // ── Paso 6: Trabajo Especializado ────────────────────────────────────
    public class Step6Model
    {
        [Display(Name = "¿Es contratista de techado o realiza trabajo de techado?")]
        public bool IsRoofingContractor { get; set; }

        // Tipos de techo
        public decimal? PctCompositeShingle { get; set; }
        public decimal? PctWoodShingle { get; set; }
        public decimal? PctSlateTile { get; set; }
        public decimal? PctMetal { get; set; }
        public decimal? PctPolyFoam { get; set; }
        public decimal? PctHotTar { get; set; }
        public decimal? PctTorchDown { get; set; }
        public decimal? PctHotAirWeld { get; set; }
        public decimal? PctModifiedBitHot { get; set; }
        public decimal? PctModifiedBitCold { get; set; }
        public decimal? PctEPDMHot { get; set; }
        public decimal? PctEPDMCold { get; set; }
        public decimal? PctOtherRoofing { get; set; }

        [Display(Name = "¿Certificado CERTA (Torch Applicator)?")]
        public bool CertaCertified { get; set; }

        [Display(Name = "¿Realiza trabajo de Remediación de Moho?")]
        public bool PerformsMoldRemediation { get; set; }

        [Display(Name = "¿Algún subcontratista realiza Remediación de Moho?")]
        public bool SubcontractorsMoldRemediation { get; set; }

        [Display(Name = "¿Tiene cobertura vigente para moho?")]
        public bool MoldCoverageInPlace { get; set; }

        [Display(Name = "Nombre de la aseguradora de moho")]
        public string? MoldCarrierName { get; set; }

        [Display(Name = "¿Ha realizado o realizará trabajo bajo el nivel del suelo?")]
        public bool WorksBelowGrade { get; set; }

        [Display(Name = "Profundidad máxima (pies)")]
        public decimal? MaxDepthFeet { get; set; }

        [Range(0, 100)]
        [Display(Name = "% de operaciones")]
        public decimal? BelowGradePctOperations { get; set; }

        [Display(Name = "¿Realiza apuntalamiento, cofres de cimentación o trabajo de cajón?")]
        public bool ShoreUnderpinningWork { get; set; }

        [Display(Name = "Si es sí, explique")]
        public string? ShoreWorkExplanation { get; set; }

        [Display(Name = "¿Ha trabajado bajo la Ley de Trabajadores Marítimos de EE.UU.?")]
        public bool WorksUnderLongshoremansAct { get; set; }

        [Display(Name = "¿Tiene un programa formal de seguridad vigente?")]
        public bool HasFormalSafetyProgram { get; set; }
    }

    // ── Paso 7: Residencial / Multi-familiar ─────────────────────────────
    public class Step7Model
    {
        [Display(Name = "¿Trabajo en condominios o townhouses?")]
        public bool WorksOnCondos { get; set; }

        [Display(Name = "¿Es nueva construcción?")]
        public bool CondoIsNewConstruction { get; set; }

        [Range(0, 100)]
        [Display(Name = "% del total de operaciones")]
        public decimal? CondoNewConstructionPct { get; set; }

        [Display(Name = "¿Está cubierto por WRAP?")]
        public bool CondoCoveredByWrap { get; set; }

        [Display(Name = "Número máximo de unidades en cualquier desarrollo")]
        public int? CondoMaxUnitsInDevelopment { get; set; }

        [Display(Name = "Número máximo de unidades en que trabajará")]
        public int? CondoMaxUnitsWorkedOn { get; set; }

        [Display(Name = "¿Es reparación/remodelación?")]
        public bool CondoIsRepair { get; set; }

        [Range(0, 100)]
        [Display(Name = "% reparación/remodelación")]
        public decimal? CondoRepairPct { get; set; }

        [Display(Name = "Trabajo para: propietario individual, HOA o ambos")]
        public string? CondoRepairForWhom { get; set; }

        [Display(Name = "¿Trabajo en apartamentos?")]
        public bool WorksOnApartments { get; set; }

        [Display(Name = "¿Es nueva construcción de apartamentos?")]
        public bool ApartmentIsNewConstruction { get; set; }

        [Display(Name = "¿Cuántas unidades en el proyecto completo?")]
        public int? ApartmentTotalUnits { get; set; }

        [Display(Name = "¿Solo reparación o remodelación?")]
        public bool ApartmentRepairOnly { get; set; }

        [Display(Name = "¿Trabajo en Dúplex, Tríplex, Cuádruplex o Casas Patio nuevos?")]
        public bool WorksOnDuplexes { get; set; }

        [Display(Name = "Número máximo en cualquier desarrollo")]
        public int? DuplexMaxInDevelopment { get; set; }

        [Display(Name = "¿Cada unidad es individualmente propia y titulada?")]
        public bool DuplexIndividuallyOwned { get; set; }

        [Display(Name = "¿Ha trabajado en Dúplex/Tríplex/Cuádruplex nuevos?")]
        public bool HasWorkedOnDuplexes { get; set; }

        [Display(Name = "¿Hace cuánto tiempo?")]
        public string? DuplexHowLongAgo { get; set; }

        [Display(Name = "¿Trabajará en nuevas urbanizaciones?")]
        public bool WorksOnNewTracts { get; set; }

        [Range(0, 100)]
        [Display(Name = "% del total de operaciones en urbanizaciones")]
        public decimal? TractPctOperations { get; set; }

        [Display(Name = "Número máximo de casas en cualquier urbanización")]
        public int? TractMaxHomesInDevelopment { get; set; }

        [Display(Name = "Número máximo de casas en que trabajará")]
        public int? TractMaxHomesWorkedOn { get; set; }

        [Display(Name = "¿Trabajará con grandes constructoras nacionales?")]
        public bool WorksWithNationalBuilders { get; set; }

        [Display(Name = "¿Con quién y qué % del trabajo total?")]
        public string? NationalBuildersDetail { get; set; }

        [Display(Name = "¿Ha trabajado en condominios/townhouses nuevos?")]
        public bool HasWorkedOnNewCondos { get; set; }

        [Display(Name = "¿Hace cuánto tiempo?")]
        public string? CondosHowLongAgo { get; set; }

        [Display(Name = "¿Ha trabajado en Apartamentos nuevos?")]
        public bool HasWorkedOnNewApartments { get; set; }

        [Display(Name = "¿Hace cuánto tiempo?")]
        public string? ApartmentsHowLongAgo { get; set; }

        [Display(Name = "# unidades en el edificio completo")]
        public int? ApartmentBuildingTotalUnits { get; set; }

        [Display(Name = "¿Ha trabajado en nuevas urbanizaciones?")]
        public bool HasWorkedOnNewTracts { get; set; }

        [Display(Name = "¿Hace cuánto tiempo?")]
        public string? TractsHowLongAgo { get; set; }

        [Display(Name = "# unidades en el desarrollo completo")]
        public int? TractsTotalUnits { get; set; }

        [Display(Name = "¿Proyectos WRAP/OCIP en los próximos 12 meses?")]
        public bool HasWrapOcipProjects { get; set; }

        [Display(Name = "Nómina WRAP/OCIP ($)")]
        public decimal? WrapPayroll { get; set; }

        [Display(Name = "Subcontratos WRAP/OCIP ($)")]
        public decimal? WrapSubcosts { get; set; }

        [Display(Name = "Ingresos WRAP/OCIP ($)")]
        public decimal? WrapReceipts { get; set; }

        [Display(Name = "¿Ha trabajado en instalaciones de vida asistida nuevas?")]
        public bool HasWorkedOnAssistedLiving { get; set; }

        [Display(Name = "¿Hace cuánto tiempo?")]
        public string? AssistedLivingHowLongAgo { get; set; }

        [Display(Name = "# unidades en el edificio completo")]
        public int? AssistedLivingTotalUnits { get; set; }

        [Display(Name = "¿Ha convertido o convertirá apartamentos en condominios?")]
        public bool ConvertsApartmentsToCondos { get; set; }
    }

    // ── Paso 8: Reclamaciones e Historial ────────────────────────────────
    public class Step8Model
    {
        [Display(Name = "¿Exposures o operaciones inusuales no cubiertas en este cuestionario?")]
        public bool HasUnusualExposures { get; set; }

        [Display(Name = "Si es sí, explique")]
        public string? UnusualExposuresExplanation { get; set; }

        [Display(Name = "¿Ha habido pérdidas, reclamaciones o demandas en los últimos 5 años?")]
        public bool HasLossesOrClaims { get; set; }

        [Display(Name = "¿Hay reclamaciones o acciones legales pendientes?")]
        public bool HasPendingClaims { get; set; }

        [Display(Name = "¿Alguna entidad tiene conocimiento de actos/omisiones que puedan dar lugar a reclamaciones futuras?")]
        public bool HasPreExistingConditions { get; set; }

        [Display(Name = "¿Ha sido acusado de construcción defectuosa en los últimos 5 años?")]
        public bool AccusedOfFaultyConstruction { get; set; }

        [Display(Name = "¿Ha sido acusado de incumplimiento de contrato en los últimos 5 años?")]
        public bool AccusedOfBreachOfContract { get; set; }

        [Display(Name = "¿Ha presentado algún Gravamen Mecánico en los últimos 5 años?")]
        public bool FiledMechanicLiens { get; set; }

        [Required(ErrorMessage = "Firma del solicitante es requerida")]
        [Display(Name = "Firma del solicitante")]
        public string ApplicantSignature { get; set; } = "";

        [Required]
        [Display(Name = "Nombre y Título")]
        public string ApplicantNameAndTitle { get; set; } = "";

        [Required(ErrorMessage = "El correo electrónico es requerido")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido")]
        [Display(Name = "Correo Electrónico")]
        public string ApplicantEmail { get; set; } = "";

        [Required]
        [Display(Name = "Fecha")]
        public DateTime SignatureDate { get; set; } = DateTime.Today;
    }

    // ── Modelo completo de cotización (para guardar en BD) ───────────────
    public class InsuranceQuote
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Draft";

        // Paso 1
        public string ApplicantName { get; set; } = "";
        public int YearsInBusiness { get; set; }
        public string OperationsDescription { get; set; } = "";
        public bool HasOtherOperations { get; set; }
        public string? OtherOperationsExplanation { get; set; }
        public string ContractorLicenseNumber { get; set; } = "";
        public string StatesOfOperation { get; set; } = "";
        public bool WorksInNYBoroughs { get; set; }
        public string? OtherBusinessNames { get; set; }
        public string? OtherBusinessOperations { get; set; }
        public bool OwnsOtherBusiness { get; set; }
        public string? OtherBusinessNameAndOwnership { get; set; }
        public string? OtherBusinessOperationsDetail { get; set; }

        // Paso 2
        public decimal PctGeneralContractor { get; set; }
        public decimal PctSubcontractor { get; set; }
        public decimal PctConstructionManager { get; set; }
        public bool UsesSubcontractors { get; set; }
        public decimal? SubcontractedWorkPct { get; set; }
        public decimal? AnnualSubcontractingCost { get; set; }
        public bool CollectsCertificates { get; set; }
        public decimal? SubcontractorRequiredLimit { get; set; }
        public decimal EstimatedPayroll { get; set; }
        public decimal EstimatedSubContractCost { get; set; }
        public decimal EstimatedGrossReceipts { get; set; }
        public int FullTimeEmployees { get; set; }
        public int PartTimeEmployees { get; set; }
        public int Owners { get; set; }
        public decimal? GrossReceiptsYear1 { get; set; }
        public decimal? GrossReceiptsYear2 { get; set; }
        public decimal? GrossReceiptsYear3 { get; set; }
        public decimal? GrossReceiptsYear4 { get; set; }

        // Paso 3
        public decimal PctResidential { get; set; }
        public decimal PctResidentialNewConstruction { get; set; }
        public decimal PctResidentialRemodeling { get; set; }
        public decimal PctCommercial { get; set; }
        public decimal PctCommercialNewConstruction { get; set; }
        public decimal PctCommercialRemodeling { get; set; }
        public string? OtherWorkType { get; set; }
        public decimal PctOtherWork { get; set; }
        public string? WorkTypesJson { get; set; }

        // Paso 4
        public string? LargestProject1 { get; set; }
        public string? LargestProject2 { get; set; }
        public string? LargestProject3 { get; set; }
        public string? LargestProject4 { get; set; }
        public string? CurrentPlannedProjects { get; set; }
        public int? NewHomesNextYear { get; set; }
        public bool HasBuiltHomeFromGround { get; set; }
        public string? HomeBuiltHowLongAgo { get; set; }
        public int? HomeBuiltHowMany { get; set; }
        public int? AdditionalInsuredEndorsements { get; set; }
        public int? WaiversOfSubrogation { get; set; }

        // Paso 5
        public bool LicenseUsedByOthers { get; set; }
        public bool LicensingAuthorityAction { get; set; }
        public bool WorksOnHillsides { get; set; }
        public string? HillsidesExplanation { get; set; }
        public bool UsesScaffolding { get; set; }
        public string? ScaffoldingExplanation { get; set; }
        public bool InvolvedInBlasting { get; set; }
        public string? BlastingExplanation { get; set; }
        public bool PerformsEIFS { get; set; }
        public bool SubcontractorsPerformEIFS { get; set; }
        public bool WorksOnOver4Stories { get; set; }
        public string? Over4StoriesExplanation { get; set; }
        public bool WorksAbove2Stories { get; set; }
        public decimal? Above2StoriesPct { get; set; }
        public string? Above2StoriesMaxHeight { get; set; }
        public string? Above2StoriesDescription { get; set; }
        public bool WorksAtAirports { get; set; }
        public string? AirportsExplanation { get; set; }
        public bool UsesCranes { get; set; }
        public string? CranesExplanation { get; set; }
        public bool InvolvedInHazardousMaterials { get; set; }
        public bool WorksOnFuelTanks { get; set; }

        // Paso 6
        public bool IsRoofingContractor { get; set; }
        public string? RoofingTypesJson { get; set; }
        public bool CertaCertified { get; set; }
        public bool PerformsMoldRemediation { get; set; }
        public bool SubcontractorsMoldRemediation { get; set; }
        public bool MoldCoverageInPlace { get; set; }
        public string? MoldCarrierName { get; set; }
        public bool WorksBelowGrade { get; set; }
        public decimal? MaxDepthFeet { get; set; }
        public decimal? BelowGradePctOperations { get; set; }
        public bool ShoreUnderpinningWork { get; set; }
        public string? ShoreWorkExplanation { get; set; }
        public bool WorksUnderLongshoremansAct { get; set; }
        public bool HasFormalSafetyProgram { get; set; }

        // Paso 7
        public bool WorksOnCondos { get; set; }
        public bool CondoIsNewConstruction { get; set; }
        public decimal? CondoNewConstructionPct { get; set; }
        public bool CondoCoveredByWrap { get; set; }
        public int? CondoMaxUnitsInDevelopment { get; set; }
        public int? CondoMaxUnitsWorkedOn { get; set; }
        public bool CondoIsRepair { get; set; }
        public decimal? CondoRepairPct { get; set; }
        public string? CondoRepairForWhom { get; set; }
        public bool WorksOnApartments { get; set; }
        public bool ApartmentIsNewConstruction { get; set; }
        public int? ApartmentTotalUnits { get; set; }
        public bool ApartmentRepairOnly { get; set; }
        public bool WorksOnDuplexes { get; set; }
        public int? DuplexMaxInDevelopment { get; set; }
        public bool DuplexIndividuallyOwned { get; set; }
        public bool HasWorkedOnDuplexes { get; set; }
        public string? DuplexHowLongAgo { get; set; }
        public bool WorksOnNewTracts { get; set; }
        public decimal? TractPctOperations { get; set; }
        public int? TractMaxHomesInDevelopment { get; set; }
        public int? TractMaxHomesWorkedOn { get; set; }
        public bool WorksWithNationalBuilders { get; set; }
        public string? NationalBuildersDetail { get; set; }
        public bool HasWorkedOnNewCondos { get; set; }
        public string? CondosHowLongAgo { get; set; }
        public bool HasWorkedOnNewApartments { get; set; }
        public string? ApartmentsHowLongAgo { get; set; }
        public int? ApartmentBuildingTotalUnits { get; set; }
        public bool HasWorkedOnNewTracts { get; set; }
        public string? TractsHowLongAgo { get; set; }
        public int? TractsTotalUnits { get; set; }
        public bool HasWrapOcipProjects { get; set; }
        public decimal? WrapPayroll { get; set; }
        public decimal? WrapSubcosts { get; set; }
        public decimal? WrapReceipts { get; set; }
        public bool HasWorkedOnAssistedLiving { get; set; }
        public string? AssistedLivingHowLongAgo { get; set; }
        public int? AssistedLivingTotalUnits { get; set; }
        public bool ConvertsApartmentsToCondos { get; set; }

        // Paso 8
        public bool HasUnusualExposures { get; set; }
        public string? UnusualExposuresExplanation { get; set; }
        public bool HasLossesOrClaims { get; set; }
        public bool HasPendingClaims { get; set; }
        public bool HasPreExistingConditions { get; set; }
        public bool AccusedOfFaultyConstruction { get; set; }
        public bool AccusedOfBreachOfContract { get; set; }
        public bool FiledMechanicLiens { get; set; }
        public string ApplicantSignature { get; set; } = "";
        public string ApplicantNameAndTitle { get; set; } = "";
        public string ApplicantEmail { get; set; } = "";
        public DateTime SignatureDate { get; set; }
    }
}
