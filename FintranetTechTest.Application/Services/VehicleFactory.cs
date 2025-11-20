using FintranetTechTest.Application.Interfaces;
using FintranetTechTest.Domain.Entities;

namespace FintranetTechTest.Application.Services;
public class VehicleFactory : IVehicleFactory
{
    public Vehicle Create(string vehicleType)
    {
        return vehicleType.ToLower() switch
        {
            "car" => new Car(),
            "motorbike" => new Motorbike(),
            _ => throw new ArgumentException($"Unknown vehicle type: {vehicleType}")
        };
    }
}

