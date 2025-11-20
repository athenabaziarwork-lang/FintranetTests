using FintranetTechTest.Domain.Entities;

namespace FintranetTechTest.Application.Interfaces;
public interface IVehicleFactory
{
    Vehicle Create(string vehicleType);
}
