using DAV.Application.Dtos;
using DAV.Application.Dtos.Settings;
using DAV.Domain.Common;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS;
using DAV.Domain.Models.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS.VMSSetting
{
    public class VehicleInformationDto :AuditableDto
    {
        public int VehicleRegistrationId { get; set; }
        public string? ChassisNumber { get; set; }
        public string? PlateNumber { get; set; }
        public string? FirstName { get; set; }
        public VehicleRegistrationDto VehicleRegistration { get; set; } = default!;
        public PlateNumberIssuanceDto CurrentPlate { get; set; } = default!;
        public OwnerDto CurrentOwner { get; set; } = default!;
        public VehicleInjunctionDto CurrentInjunction { get; set; } = default!;
        public VehicleInspectionDto CurrentInspection { get; set; } = default!;
        public AnnualInspectionDto CurrentAnnualInspection { get; set; } = default!;
       
        public List<OwnerDto> PreviousOwners { get; set; } = new List<OwnerDto>();
        public List<VehicleRegistrationDto> Vehicles { get; set; } = new List<VehicleRegistrationDto>();
        public List<VehicleInjunctionDto> PreviousInjunctions { get; set; } = new List<VehicleInjunctionDto>();
        public List<AnnualInspectionDto> PreviousAnnualInspections { get; set; } = new List<AnnualInspectionDto>();
        public List<VehicleTransferOutDto> TansferHistory { get; set; } = new List<VehicleTransferOutDto>();
        public List<VehicleInspectionDto> PreviousInspections { get; set; } = new List<VehicleInspectionDto>();
        public List< PlateNumberIssuanceDto> PreviousPlates { get; set; } = new  List<PlateNumberIssuanceDto>();
        public List< PlateNumberIssuanceDto>? CurrentPlates { get; set; } = new  List<PlateNumberIssuanceDto>();
        public List<VehicleInspectionDto>? CurrentInspections { get; set; } = new  List<VehicleInspectionDto>();
    }
}