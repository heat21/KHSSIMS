using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Repositories.VMS.VMSSetting;
using DAV.Domain.Models.VMS;

namespace DAV.Infrastructure.Persistence.Repositories.VMS.VMSSetting

{
    public class VehicleModelRepository : GenericRepository<VehicleModel>, IVehicleModelRepository
    {
        private readonly DaVDbContext _context;

        public VehicleModelRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<VehicleModel>> GetPageable(Pageable pageable)
        {
            var list = new List<VehicleModel>();

            list = await _context.VehicleModels.ToListAsync();

            return list.UsePageable(pageable);
        }
        public async Task<Page<VehicleModel>> GetPageable(Pageable pageable, int? modelid, string? model)
        {
            var list = _context
                 .VehicleModels
                 .AsNoTracking()
                 .OrderByDescending(p => p.VehicleModelId)
                 .AsEnumerable();

            if (modelid.HasValue)
            {
                list = list
                    .Where(p => p.VehicleModelId == modelid);
            }
            if (!string.IsNullOrEmpty(model))
            {
                list = list
                    .Where(p => p.Model.Contains(model));
            }
            return list.UsePageable(pageable);
        }

        public async Task<int> BatchUpdateRelatedInspection(VehicleModel vehicleModel)
        {
            var inspections = await _context.VehicleInspection
                .Where(i => i.VehicleModelId == vehicleModel.VehicleModelId)
                .ToListAsync();
            foreach (var inspection in inspections)
            {
                inspection.Width = vehicleModel.Width;
                inspection.Length = vehicleModel.Length;
                inspection.Height = vehicleModel.Height;
                inspection.FrontBoardSize = vehicleModel.FrontBoardSize;
                inspection.AxelLength = vehicleModel.AxelLength;
                inspection.EngineCapacity = vehicleModel.EngineCapacity;
                inspection.CylinderQuantity = vehicleModel.CylinderQuantity;
                inspection.HorsePower = vehicleModel.HorsePower;
                inspection.FuelType = vehicleModel.FuelType;
                inspection.ManfacturerFactory = vehicleModel.ManfacturerFactory;
                inspection.MarshType = vehicleModel.MarshType;
                inspection.TyerFrontType = vehicleModel.TyerFrontType;
                inspection.TyerRearType = vehicleModel.TyerRearType;
                inspection.TyerFrontQuantity = vehicleModel.TyerFrontQuantity;
                inspection.TyerRearQuantity = vehicleModel.TyerRearQuantity;
                inspection.AxleFrontQuantity = vehicleModel.AxleFrontQuantity;
                inspection.AxleRearQuantity = vehicleModel.AxleRearQuantity;
                inspection.Totalweight = vehicleModel.Totalweight;
                inspection.Unitweight = vehicleModel.Unitweight;
                inspection.LoadSize = vehicleModel.LoadSize;
                inspection.LoadAmount = vehicleModel.LoadAmount;
                inspection.DrivingType = vehicleModel.DrivingType;

                _context.VehicleInspection.Attach(inspection);
                _context.Entry(inspection).State = EntityState.Modified;
            }
            var result = await _context.SaveChangesAsync();
            return result;
        }
    }
}
