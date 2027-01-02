using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;

namespace QuanLy.Services
{
    public record GroomerOption(int EmployeeId, string FullName, int PetCount)
    {
        public string Display => $"{FullName} (đang nhận {PetCount} pet)";
    }
    public class AppointmentService
    {
        private readonly AppDbContext _context;
        public AppointmentService(AppDbContext context) => _context = context;

        private IQueryable<Appointment> Full() => _context.Appointments
            .AsNoTracking()
            .Include(a => a.Pet).ThenInclude(p => p!.PetType)
            .Include(a => a.Details).ThenInclude(d => d.Service)
            .Include(a => a.Details).ThenInclude(d => d.Employee);

        public List<Appointment> GetAppointment() =>
            Full().OrderByDescending(a => a.CreatedAt).ToList();

        public Appointment? GetById(int id) =>
            Full().FirstOrDefault(a => a.AppointmentId == id);

        public List<Pet> GetPets(int customerId) => _context.Pets
            .AsNoTracking()
            .Include(p => p.PetType)
            .Where(p => p.CustomerId == customerId)
            .OrderBy(p => p.PetName)
            .ToList();

        public List<PetType> GetPetTypes() =>
            _context.PetTypes.AsNoTracking().ToList();

        public void AddPet(Pet pet)
        {
            _context.Pets.Add(pet);
            _context.SaveChanges();
        }

        public int GetOrAddPetType(string name)
        {
            var type = _context.PetTypes.ToList().FirstOrDefault(t =>
                t.TypeName.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (type == null)
            {
                type = new PetType { TypeName = name };
                _context.PetTypes.Add(type);
                _context.SaveChanges();
            }
            return type.PetTypeId;
        }

        public void UpdateAppointment(Appointment a, int? employeeId = null)
        {
            var current = _context.Appointments.Find(a.AppointmentId)
                ?? throw new Exception("Lịch hẹn không còn tồn tại.");

            current.CustomerName = a.CustomerName;
            current.Phone = a.Phone;
            current.Email = a.Email;
            current.AppointmentDate = a.AppointmentDate;
            current.Status = a.Status;
            current.Notes = a.Notes;
            current.PetId = a.PetId;

            if (employeeId != null)
            {
                var details = _context.AppointmentDetails
                    .Where(d => d.AppointmentId == a.AppointmentId)
                    .ToList();

                foreach (var d in details)
                    d.EmployeeId = employeeId;
            }

            _context.SaveChanges();
        }

        public void DeleteAppointment(Appointment a)
        {
            var current = _context.Appointments
                .Include(x => x.Details)
                .FirstOrDefault(x => x.AppointmentId == a.AppointmentId)
                ?? throw new Exception("Lịch hẹn không còn tồn tại.");

            _context.Appointments.Remove(current);
            _context.SaveChanges();
        }

        public async Task AddAppointmentAsync(BookingRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CustomerName))
                throw new Exception("Vui lòng nhập tên khách hàng.");
            if (string.IsNullOrWhiteSpace(request.Phone))
                throw new Exception("Vui lòng nhập số điện thoại.");
            if (request.AppointmentDate == default)
                throw new Exception("Ngày đặt lịch không hợp lệ.");

            var serviceIds = request.ServiceIds.Distinct().ToList();
            if (serviceIds.Count == 0)
                throw new Exception("Vui lòng chọn ít nhất một dịch vụ.");

            var services = await _context.Services
                .Where(s => serviceIds.Contains(s.ServiceId) && s.IsActive)
                .ToListAsync();
            if (services.Count != serviceIds.Count)
                throw new Exception("Một hoặc nhiều dịch vụ không hợp lệ.");

            var phone = request.Phone.Trim();
            var customer =
                await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == request.CustomerId)
                ?? await _context.Customers.FirstOrDefaultAsync(c => c.Phone == phone)
                ?? new Customer
                {
                    FullName = request.CustomerName.Trim(),
                    Phone = phone,
                    Email = request.Email?.Trim()
                };

            var appointment = new Appointment
            {
                Customer = customer,
                CustomerName = request.CustomerName.Trim(),
                Phone = phone,
                Email = request.Email?.Trim(),
                RequestedPetName = request.PetName?.Trim(),
                RequestedPetType = request.PetType == "Other"
                     ? request.OtherPetType?.Trim() : request.PetType,
                AppointmentDate = request.AppointmentDate,
                Notes = request.Notes
            };

            foreach (var s in services)
                appointment.Details.Add(new AppointmentDetail { ServiceId = s.ServiceId, UnitPrice = s.Price });

            // Một lần SaveChanges đã là một transaction
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();
        }
        public List<GroomerOption> GetGroomers()
        {
            var busy = _context.AppointmentDetails.AsNoTracking()
                .Where(d => d.EmployeeId != null &&
                    (d.Appointment.Status == "Pending" || d.Appointment.Status == "Confirmed"))
                .Select(d => new { d.EmployeeId, d.AppointmentId, d.Appointment.PetId })
                .ToList();

            return _context.Employees.AsNoTracking()
                .Where(e => e.IsActive && e.Position != null && e.Position.ToLower() == "groomer")
                .OrderBy(e => e.FullName)
                .ToList()
                .Select(e => new GroomerOption(e.EmployeeId, e.FullName,
                    busy.Where(b => b.EmployeeId == e.EmployeeId)
                        .Select(b => b.PetId ?? -b.AppointmentId)  
                        .Distinct().Count()))
                .ToList();
        }
    }
}