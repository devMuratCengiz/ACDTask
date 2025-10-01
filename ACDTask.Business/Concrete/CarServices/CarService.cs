using ACDTask.Business.Abstract.CarServices;
using ACDTask.DAL.Abstract.CarRepositories;
using ACDTask.Entity.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACDTask.Business.Concrete.CarServices
{
    public class CarService : ICarService
    {
        private readonly ICarRepository _carRepository;

        public CarService(ICarRepository carRepository)
        {
            _carRepository = carRepository;
        }

        public void TDelete(int id)
        {
            _carRepository.Delete(id);
        }

        public Car TGetById(int id)
        {
            return _carRepository.GetById(id);
        }

        public void TCreate(Car car)
        {
            if(string.IsNullOrEmpty(car.Plate) || string.IsNullOrEmpty(car.Name))
                throw new NotImplementedException();
            _carRepository.Create(car);
        }

        public List<Car> TGetAll()
        {
            return _carRepository.GetAll();
        }

        public void TUpdate(Car car)
        {
            if (string.IsNullOrEmpty(car.Plate) || string.IsNullOrEmpty(car.Name))
                throw new NotImplementedException();
            car.IdleHours = 168 - (car.ActiveHours + car.MaintenanceHours);
            _carRepository.Update(car);
        }
    }
}
