using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InsuranceQuoteApp.Data;
using InsuranceQuoteApp.Models;
using System.Text.Json;

namespace InsuranceQuoteApp.Controllers
{
    public class QuoteController : Controller
    {
        private readonly QuoteDbContext _db;
        private const string SessionKey = "QuoteData";

        public QuoteController(QuoteDbContext db)
        {
            _db = db;
        }

        // ── GET /Quote (redirección al inicio) ──────────────────────────
        public IActionResult Index() => RedirectToAction(nameof(Step1));

        // ── PASO 1: Información del Solicitante ─────────────────────────
        [HttpGet]
        public IActionResult Step1()
        {
            var model = GetSessionModel<Step1Model>("Step1") ?? new Step1Model();
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Step1(Step1Model model)
        {
            if (!ModelState.IsValid) return View(model);
            SaveSessionModel("Step1", model);
            return RedirectToAction(nameof(Step2));
        }

        // ── PASO 2: Operaciones y Finanzas ──────────────────────────────
        [HttpGet]
        public IActionResult Step2()
        {
            var model = GetSessionModel<Step2Model>("Step2") ?? new Step2Model { Owners = 1 };
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Step2(Step2Model model)
        {
            if (!ModelState.IsValid) return View(model);

            decimal total = model.PctConstructionManager + model.PctSubcontractor + model.PctGeneralContractor;

            if (total != 100)
            {
                ModelState.AddModelError(string.Empty, "La suma de los porcentajes debe ser igual a 100%.");
                return View(model);
            }

            SaveSessionModel("Step2", model);
            return RedirectToAction(nameof(Step3));
        }

        // ── PASO 3: Distribución del Trabajo ────────────────────────────
        [HttpGet]
        public IActionResult Step3()
        {
            var model = GetSessionModel<Step3Model>("Step3") ?? new Step3Model();
            if (model.WorkTypes == null || model.WorkTypes.Length == 0)
                model.WorkTypes = WorkTypeRow.DefaultRows();
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Step3(Step3Model model)
        {
            if (!ModelState.IsValid) return View(model);
            SaveSessionModel("Step3", model);
            return RedirectToAction(nameof(Step4));
        }

        // ── PASO 4: Proyectos e Historial ───────────────────────────────
        [HttpGet]
        public IActionResult Step4()
        {
            var model = GetSessionModel<Step4Model>("Step4") ?? new Step4Model();
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Step4(Step4Model model)
        {
            if (!ModelState.IsValid) return View(model);
            SaveSessionModel("Step4", model);
            return RedirectToAction(nameof(Step5));
        }

        // ── PASO 5: Detalles de Operaciones ─────────────────────────────
        [HttpGet]
        public IActionResult Step5()
        {
            var model = GetSessionModel<Step5Model>("Step5") ?? new Step5Model();
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Step5(Step5Model model)
        {
            if (!ModelState.IsValid) return View(model);
            SaveSessionModel("Step5", model);
            return RedirectToAction(nameof(Step6));
        }

        // ── PASO 6: Trabajo Especializado ───────────────────────────────
        [HttpGet]
        public IActionResult Step6()
        {
            var model = GetSessionModel<Step6Model>("Step6") ?? new Step6Model();
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Step6(Step6Model model)
        {
            if (!ModelState.IsValid) return View(model);
            SaveSessionModel("Step6", model);
            return RedirectToAction(nameof(Step7));
        }

        // ── PASO 7: Residencial / Multi-familiar ────────────────────────
        [HttpGet]
        public IActionResult Step7()
        {
            var model = GetSessionModel<Step7Model>("Step7") ?? new Step7Model();
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Step7(Step7Model model)
        {
            if (!ModelState.IsValid) return View(model);
            SaveSessionModel("Step7", model);
            return RedirectToAction(nameof(Step8));
        }

        // ── PASO 8: Reclamaciones y Firma ───────────────────────────────
        [HttpGet]
        public IActionResult Step8()
        {
            var model = GetSessionModel<Step8Model>("Step8") ?? new Step8Model
            {
                SignatureDate = DateTime.Today
            };
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Step8(Step8Model model)
        {
            if (!ModelState.IsValid) return View(model);
            SaveSessionModel("Step8", model);
            return RedirectToAction(nameof(Review));
        }

        // ── REVISIÓN FINAL ──────────────────────────────────────────────
        [HttpGet]
        public IActionResult Review()
        {
            var quote = BuildQuoteFromSession();
            if (quote == null) return RedirectToAction(nameof(Step1));
            return View(quote);
        }

        // ── ENVÍO FINAL ─────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit()
        {
            var quote = BuildQuoteFromSession();
            if (quote == null) return RedirectToAction(nameof(Step1));

            quote.Status = "Submitted";
            quote.CreatedAt = DateTime.UtcNow;

            _db.InsuranceQuotes.Add(quote);
            await _db.SaveChangesAsync();

            ClearSession();

            return RedirectToAction(nameof(Confirmation), new { id = quote.Id });
        }

        [HttpGet]
        public IActionResult Confirmation(int id)
        {
            ViewBag.QuoteId = id;
            return View();
        }

        // ── Navegación hacia atrás ──────────────────────────────────────
        [HttpGet]
        public IActionResult GoBack(int step)
        {
            return step switch
            {
                2 => RedirectToAction(nameof(Step1)),
                3 => RedirectToAction(nameof(Step2)),
                4 => RedirectToAction(nameof(Step3)),
                5 => RedirectToAction(nameof(Step4)),
                6 => RedirectToAction(nameof(Step5)),
                7 => RedirectToAction(nameof(Step6)),
                8 => RedirectToAction(nameof(Step7)),
                9 => RedirectToAction(nameof(Step8)),
                _ => RedirectToAction(nameof(Step1))
            };
        }

        // ── Helpers de sesión ───────────────────────────────────────────
        private T? GetSessionModel<T>(string key) where T : class
        {
            var json = HttpContext.Session.GetString(key);
            if (string.IsNullOrEmpty(json)) return null;
            return JsonSerializer.Deserialize<T>(json);
        }

        private void SaveSessionModel<T>(string key, T model)
        {
            HttpContext.Session.SetString(key, JsonSerializer.Serialize(model));
        }

        private void ClearSession()
        {
            foreach (var key in new[] { "Step1","Step2","Step3","Step4","Step5","Step6","Step7","Step8" })
                HttpContext.Session.Remove(key);
        }

        private InsuranceQuote? BuildQuoteFromSession()
        {
            var s1 = GetSessionModel<Step1Model>("Step1");
            if (s1 == null) return null;

            var s2 = GetSessionModel<Step2Model>("Step2") ?? new Step2Model();
            var s3 = GetSessionModel<Step3Model>("Step3") ?? new Step3Model();
            var s4 = GetSessionModel<Step4Model>("Step4") ?? new Step4Model();
            var s5 = GetSessionModel<Step5Model>("Step5") ?? new Step5Model();
            var s6 = GetSessionModel<Step6Model>("Step6") ?? new Step6Model();
            var s7 = GetSessionModel<Step7Model>("Step7") ?? new Step7Model();
            var s8 = GetSessionModel<Step8Model>("Step8") ?? new Step8Model();

            return new InsuranceQuote
            {
                // Paso 1
                ApplicantName = s1.ApplicantName,
                YearsInBusiness = s1.YearsInBusiness,
                OperationsDescription = s1.OperationsDescription,
                HasOtherOperations = s1.HasOtherOperations,
                OtherOperationsExplanation = s1.OtherOperationsExplanation,
                ContractorLicenseNumber = s1.ContractorLicenseNumber,
                StatesOfOperation = s1.StatesOfOperation,
                WorksInNYBoroughs = s1.WorksInNYBoroughs,
                OtherBusinessNames = s1.OtherBusinessNames,
                OtherBusinessOperations = s1.OtherBusinessOperations,
                OwnsOtherBusiness = s1.OwnsOtherBusiness,
                OtherBusinessNameAndOwnership = s1.OtherBusinessNameAndOwnership,
                OtherBusinessOperationsDetail = s1.OtherBusinessOperationsDetail,

                // Paso 2
                PctGeneralContractor = s2.PctGeneralContractor,
                PctSubcontractor = s2.PctSubcontractor,
                PctConstructionManager = s2.PctConstructionManager,
                UsesSubcontractors = s2.UsesSubcontractors,
                SubcontractedWorkPct = s2.SubcontractedWorkPct,
                AnnualSubcontractingCost = s2.AnnualSubcontractingCost,
                CollectsCertificates = s2.CollectsCertificates,
                SubcontractorRequiredLimit = s2.SubcontractorRequiredLimit,
                EstimatedPayroll = s2.EstimatedPayroll,
                EstimatedSubContractCost = s2.EstimatedSubContractCost,
                EstimatedGrossReceipts = s2.EstimatedGrossReceipts,
                FullTimeEmployees = s2.FullTimeEmployees,
                PartTimeEmployees = s2.PartTimeEmployees,
                Owners = s2.Owners,
                GrossReceiptsYear1 = s2.GrossReceiptsYear1,
                GrossReceiptsYear2 = s2.GrossReceiptsYear2,
                GrossReceiptsYear3 = s2.GrossReceiptsYear3,
                GrossReceiptsYear4 = s2.GrossReceiptsYear4,

                // Paso 3
                PctResidential = s3.PctResidential,
                PctResidentialNewConstruction = s3.PctResidentialNewConstruction,
                PctResidentialRemodeling = s3.PctResidentialRemodeling,
                PctCommercial = s3.PctCommercial,
                PctCommercialNewConstruction = s3.PctCommercialNewConstruction,
                PctCommercialRemodeling = s3.PctCommercialRemodeling,
                OtherWorkType = s3.OtherWorkType,
                PctOtherWork = s3.PctOtherWork,
                WorkTypesJson = JsonSerializer.Serialize(s3.WorkTypes),

                // Paso 4
                LargestProject1 = s4.LargestProject1,
                LargestProject2 = s4.LargestProject2,
                LargestProject3 = s4.LargestProject3,
                LargestProject4 = s4.LargestProject4,
                CurrentPlannedProjects = s4.CurrentPlannedProjects,
                NewHomesNextYear = s4.NewHomesNextYear,
                HasBuiltHomeFromGround = s4.HasBuiltHomeFromGround,
                HomeBuiltHowLongAgo = s4.HomeBuiltHowLongAgo,
                HomeBuiltHowMany = s4.HomeBuiltHowMany,
                AdditionalInsuredEndorsements = s4.AdditionalInsuredEndorsements,
                WaiversOfSubrogation = s4.WaiversOfSubrogation,

                // Paso 5
                LicenseUsedByOthers = s5.LicenseUsedByOthers,
                LicensingAuthorityAction = s5.LicensingAuthorityAction,
                WorksOnHillsides = s5.WorksOnHillsides,
                HillsidesExplanation = s5.HillsidesExplanation,
                UsesScaffolding = s5.UsesScaffolding,
                ScaffoldingExplanation = s5.ScaffoldingExplanation,
                InvolvedInBlasting = s5.InvolvedInBlasting,
                BlastingExplanation = s5.BlastingExplanation,
                PerformsEIFS = s5.PerformsEIFS,
                SubcontractorsPerformEIFS = s5.SubcontractorsPerformEIFS,
                WorksOnOver4Stories = s5.WorksOnOver4Stories,
                Over4StoriesExplanation = s5.Over4StoriesExplanation,
                WorksAbove2Stories = s5.WorksAbove2Stories,
                Above2StoriesPct = s5.Above2StoriesPct,
                Above2StoriesMaxHeight = s5.Above2StoriesMaxHeight,
                Above2StoriesDescription = s5.Above2StoriesDescription,
                WorksAtAirports = s5.WorksAtAirports,
                AirportsExplanation = s5.AirportsExplanation,
                UsesCranes = s5.UsesCranes,
                CranesExplanation = s5.CranesExplanation,
                InvolvedInHazardousMaterials = s5.InvolvedInHazardousMaterials,
                WorksOnFuelTanks = s5.WorksOnFuelTanks,

                // Paso 6
                IsRoofingContractor = s6.IsRoofingContractor,
                CertaCertified = s6.CertaCertified,
                PerformsMoldRemediation = s6.PerformsMoldRemediation,
                SubcontractorsMoldRemediation = s6.SubcontractorsMoldRemediation,
                MoldCoverageInPlace = s6.MoldCoverageInPlace,
                MoldCarrierName = s6.MoldCarrierName,
                WorksBelowGrade = s6.WorksBelowGrade,
                MaxDepthFeet = s6.MaxDepthFeet,
                BelowGradePctOperations = s6.BelowGradePctOperations,
                ShoreUnderpinningWork = s6.ShoreUnderpinningWork,
                ShoreWorkExplanation = s6.ShoreWorkExplanation,
                WorksUnderLongshoremansAct = s6.WorksUnderLongshoremansAct,
                HasFormalSafetyProgram = s6.HasFormalSafetyProgram,

                // Paso 7
                WorksOnCondos = s7.WorksOnCondos,
                CondoIsNewConstruction = s7.CondoIsNewConstruction,
                CondoNewConstructionPct = s7.CondoNewConstructionPct,
                CondoCoveredByWrap = s7.CondoCoveredByWrap,
                CondoMaxUnitsInDevelopment = s7.CondoMaxUnitsInDevelopment,
                CondoMaxUnitsWorkedOn = s7.CondoMaxUnitsWorkedOn,
                CondoIsRepair = s7.CondoIsRepair,
                CondoRepairPct = s7.CondoRepairPct,
                CondoRepairForWhom = s7.CondoRepairForWhom,
                WorksOnApartments = s7.WorksOnApartments,
                ApartmentIsNewConstruction = s7.ApartmentIsNewConstruction,
                ApartmentTotalUnits = s7.ApartmentTotalUnits,
                ApartmentRepairOnly = s7.ApartmentRepairOnly,
                WorksOnDuplexes = s7.WorksOnDuplexes,
                DuplexMaxInDevelopment = s7.DuplexMaxInDevelopment,
                DuplexIndividuallyOwned = s7.DuplexIndividuallyOwned,
                HasWorkedOnDuplexes = s7.HasWorkedOnDuplexes,
                DuplexHowLongAgo = s7.DuplexHowLongAgo,
                WorksOnNewTracts = s7.WorksOnNewTracts,
                TractPctOperations = s7.TractPctOperations,
                TractMaxHomesInDevelopment = s7.TractMaxHomesInDevelopment,
                TractMaxHomesWorkedOn = s7.TractMaxHomesWorkedOn,
                WorksWithNationalBuilders = s7.WorksWithNationalBuilders,
                NationalBuildersDetail = s7.NationalBuildersDetail,
                HasWorkedOnNewCondos = s7.HasWorkedOnNewCondos,
                CondosHowLongAgo = s7.CondosHowLongAgo,
                HasWorkedOnNewApartments = s7.HasWorkedOnNewApartments,
                ApartmentsHowLongAgo = s7.ApartmentsHowLongAgo,
                ApartmentBuildingTotalUnits = s7.ApartmentBuildingTotalUnits,
                HasWorkedOnNewTracts = s7.HasWorkedOnNewTracts,
                TractsHowLongAgo = s7.TractsHowLongAgo,
                TractsTotalUnits = s7.TractsTotalUnits,
                HasWrapOcipProjects = s7.HasWrapOcipProjects,
                WrapPayroll = s7.WrapPayroll,
                WrapSubcosts = s7.WrapSubcosts,
                WrapReceipts = s7.WrapReceipts,
                HasWorkedOnAssistedLiving = s7.HasWorkedOnAssistedLiving,
                AssistedLivingHowLongAgo = s7.AssistedLivingHowLongAgo,
                AssistedLivingTotalUnits = s7.AssistedLivingTotalUnits,
                ConvertsApartmentsToCondos = s7.ConvertsApartmentsToCondos,

                // Paso 8
                HasUnusualExposures = s8.HasUnusualExposures,
                UnusualExposuresExplanation = s8.UnusualExposuresExplanation,
                HasLossesOrClaims = s8.HasLossesOrClaims,
                HasPendingClaims = s8.HasPendingClaims,
                HasPreExistingConditions = s8.HasPreExistingConditions,
                AccusedOfFaultyConstruction = s8.AccusedOfFaultyConstruction,
                AccusedOfBreachOfContract = s8.AccusedOfBreachOfContract,
                FiledMechanicLiens = s8.FiledMechanicLiens,
                ApplicantSignature = s8.ApplicantSignature,
                ApplicantNameAndTitle = s8.ApplicantNameAndTitle,
                ApplicantEmail = s8.ApplicantEmail,
                SignatureDate = s8.SignatureDate
            };
        }
    }
}
