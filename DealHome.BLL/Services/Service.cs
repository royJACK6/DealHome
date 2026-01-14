using AutoMapper;
using DealHome.DAL.Interfaces;

namespace DealHome.BLL.Services
{
    public class Service<T, K> : IService<K> where T : class where K : class
    {
        private IMapper _mapper;
        private IRepository<T> _repository;

        public Service(IMapper mapper, IRepository<T> repository)
        {
            _mapper = mapper;
            _repository = repository;
        }
        public void Add(K entity)
        {
           var newEntity = _mapper.Map<T>(entity);
           _repository.Add(newEntity);
           _repository.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null)
                throw new ArgumentException("Entity not found");

            _repository.Delete(entity);
            _repository.SaveChanges();
        }

        public IEnumerable<K> GetAll()
        {
            var entities = _repository.GetAll();
            var models = _mapper.Map<IEnumerable<K>>(entities);
            return models;
        }

        public K GetById(int id)
        {
            var entity = _repository.GetById(id);
            var model = _mapper.Map<K>(entity);
            return model;
        }

        public void Update(K entity)
        {
            var idProperty = entity.GetType().GetProperty("Id");
            int id = (int)idProperty.GetValue(entity);

            var existingEntity = _repository.GetById(id);
            if (existingEntity == null)
            {
                throw new InvalidOperationException("Entity does not exist!");
            }
            _mapper.Map(entity, existingEntity);

            _repository.Update(existingEntity);
            _repository.SaveChanges();
        }

        public void SaveChanges()
        {
            _repository.SaveChanges();
        }
    }
}
