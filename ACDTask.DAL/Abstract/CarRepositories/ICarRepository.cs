using ACDTask.Entity.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACDTask.DAL.Abstract.CarRepositories
{
    public interface ICarRepository
    {
        void Create(Car car);
        List<Car> GetAll();
        Car GetById(int id);
        void Update(Car car);
        void Delete(int id);
    }
}
