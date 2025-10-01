using ACDTask.Entity.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACDTask.Business.Abstract.CarServices
{
    public interface ICarService
    {
        void TCreate(Car car);
        List<Car> TGetAll();
        Car TGetById(int id);
        void TUpdate(Car car);
        void TDelete(int id);
    }
}
