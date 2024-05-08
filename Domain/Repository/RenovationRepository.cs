using BookingApp.Domain.Model;
using BookingApp.Domain.Model.Enums;
using BookingApp.IRepository;
using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.Repository
{
    public class RenovationRepository : IRenovationReository
    {
        private const string filePath = "../../../Resources/Data/renovations.csv";
        private readonly Serializer<Renovation> _serializer;
        private List<Renovation> _renovations;

        public RenovationRepository()
        {
            _serializer = new Serializer<Renovation>();
            _renovations = _serializer.FromCSV(filePath);
        }

       

        public List<Renovation> BindOwners()
        {
            IUserRepository userRepository = Injector.CreateInstance<IUserRepository>();
            _renovations.ForEach(acc => { acc.Owner = userRepository.GetById(acc.Owner.Id); });
            return _renovations;
        }
        public List<Renovation> BindAccommodation()
        {
            IAccommodationRepository accommodationRepository = Injector.CreateInstance<IAccommodationRepository>();
            _renovations.ForEach(acc => { acc.Accommodation = accommodationRepository.GetById(acc.Accommodation.id); });
            return _renovations;
        }


        public List<Renovation> GetAllWithOwners()
        {
            _renovations = _serializer.FromCSV(filePath);
            BindOwners();
            return _renovations;
        }
        public List<Renovation> GetAllByAccomodationId(int id)
        {
            _renovations = _serializer.FromCSV(filePath);
            BindOwners();
            BindAccommodation();

            return _renovations.FindAll(acc => acc.Accommodation.id == id);
        }
        public Renovation Save(Renovation renovation)
        {
            renovation.Id = NextId();
            _renovations = _serializer.FromCSV(filePath);
            _renovations.Add(renovation);
            _serializer.ToCSV(filePath, _renovations);
            return renovation;


        }

        public int NextId()
        {
            _renovations = _serializer.FromCSV(filePath);
            if (_renovations.Count < 1)
            {
                return 1;
            }
            return _renovations.Max(c => c.Id) + 1;
        }

        public Renovation GetById(int id)
        {
            _renovations = _serializer.FromCSV(filePath);
            BindAccommodation();
            BindOwners();
            return _renovations.FirstOrDefault(a => a.Id == id);
        }

        public void Delete(Renovation renovation)
        {
            _renovations.Remove(renovation);
            _serializer.ToCSV(filePath, _renovations);
        }
        
        public List<Renovation> GetAllByOwnerId(int ownerId)
        {
            _renovations = _serializer.FromCSV(filePath);
            BindOwners();
            BindAccommodation();

            return _renovations.FindAll(acc => acc.Owner.Id == ownerId && acc.Accommodation.id !=null);

        }
        public Renovation Update(Renovation renovation)
        {
            var existingRenovation = _renovations.FirstOrDefault(a => a.Id == renovation.Id);
            if (existingRenovation == null) return renovation;
            int index = _renovations.IndexOf(existingRenovation);
            _renovations[index] = renovation;
            _serializer.ToCSV(filePath, _renovations);

            return renovation;
        }

        public List<Renovation> GetAll()
        {
            _renovations = _serializer.FromCSV(filePath);
            BindAccommodation();
            BindOwners();

            return _renovations;
        }
        public List<Renovation> GetReservationsForAccommodation(int renovationId)
        {
            List<Renovation> renovations = new List<Renovation>();

            try
            {
                using StreamReader sr = new StreamReader(filePath);
                while (sr.ReadLine() is { } line)
                {
                    string[] parts = line.Split('|');

                    if (parts.Length < 7) continue;
                    Renovation renovation = new Renovation();
                    CheckingAgruments(renovation, parts);

                    if (renovation.Id == renovationId)
                    {
                        renovations.Add(renovation);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return renovations;
        }
        private static void CheckingAgruments(Renovation renovation, string[] parts)
        {
            renovation.Id = int.Parse(parts[1]);
            renovation.Accommodation.id = int.Parse(parts[2]);
            renovation.Owner.Id = int.Parse(parts[0]);
            renovation.StartDate = DateTime.Parse(parts[3]);
            renovation.EndDate = DateTime.Parse(parts[4]);
            renovation.Status =  (StatusOfRenovation)Enum.Parse(typeof(StatusOfRenovation), parts[5]);
            renovation.Description = parts[6];
        }
    }
}
