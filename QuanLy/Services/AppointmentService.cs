using QuanLy.Models;
using System;
using System.Collections.Generic;
using System.Text;
using QuanLy.Data;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
namespace QuanLy.Services
{
    public class AppointmentService
    {
        private readonly AppDbContext _context;
        public AppointmentService(AppDbContext context)
        {
            _context = context;
        }
        public List<Appointment> GetAppointment()
        {
            return _context.Appointments
                .AsNoTracking()
                .Include(appointment => appointment.Pet)
                .Include(appointment => appointment.Customer)
                .Include(appointment => appointment.Details)
                    .ThenInclude(detail => detail.Service)
                .Include(appointment => appointment.Details)
                    .ThenInclude(detail => detail.Employee)
                .OrderBy(appointment => appointment.AppointmentDate)
                .ToList();
        }


        public async Task AddAppointmentAsync(BookingRequest request)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                if (request.AppointmentDate == default)
                    throw new InvalidOperationException("The appointment date and start time are required.");
                if (request.AppointmentDate <= DateTime.Now)
                    throw new InvalidOperationException("The appointment start time must be later than the current time.");

                if (request.CustomerId is null)
                    throw new InvalidOperationException("A signed-in customer is required to submit a request.");

                // Resolve the customer from the signed-in account; profile data is never re-entered here.
                Customer? customer = null;

                customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.CustomerId == request.CustomerId.Value)
                    ?? throw new InvalidOperationException("The signed-in customer profile no longer exists.");

                // 4. Kiểm tra danh sách dịch vụ
                var serviceIds = request.ServiceIds
                    .Distinct()
                    .ToList();

                if (serviceIds.Count == 0)
                    throw new Exception("Vui lòng chọn ít nhất một dịch vụ.");

                var services = await _context.Services
                    .Where(s =>
                        serviceIds.Contains(s.ServiceId) &&
                        s.IsActive)
                    .ToListAsync();

                if (services.Count != serviceIds.Count)
                    throw new Exception("Một hoặc nhiều dịch vụ không hợp lệ.");

                // 5. Resolve pet identity: owner customer + pet name.
                Pet? pet = null;
                bool needsReview = false;

                if (!string.IsNullOrWhiteSpace(request.PetName))
                {
                    var petName = request.PetName.Trim();
                    pet = await _context.Pets
                        .Include(p => p.PetType)
                        .FirstOrDefaultAsync(p =>
                            p.CustomerId == customer.CustomerId &&
                            p.PetName.ToLower() == petName.ToLower());

                    if (pet == null)
                    {
                        needsReview = true;
                    }
                    else
                    {
                        PetType? submittedType = null;
                        if (!string.IsNullOrWhiteSpace(request.PetTypeName))
                        {
                            submittedType = await _context.PetTypes
                                .FirstOrDefaultAsync(t => t.TypeName == request.PetTypeName);
                        }
                        submittedType ??= request.PetTypeId > 0
                            ? await _context.PetTypes
                                .FirstOrDefaultAsync(t => t.PetTypeId == request.PetTypeId)
                            : null;
                        var typeMatches = submittedType == null ||
                            submittedType.PetTypeId == pet.PetTypeId;
                        var breedMatches = string.IsNullOrWhiteSpace(request.Breed) ||
                            string.Equals(pet.Breed?.Trim(), request.Breed.Trim(),
                                StringComparison.OrdinalIgnoreCase);

                        needsReview = !typeMatches || !breedMatches;
                    }
                }

                // 6. Tạo Appointment
                var appointment = new Appointment
                {
                    CustomerId = customer.CustomerId,
                    PetId = pet?.PetId,
                    PetNameSnapshot = string.IsNullOrWhiteSpace(request.PetName)
                        ? null
                        : request.PetName.Trim(),
                    PetTypeSnapshot = !string.IsNullOrWhiteSpace(request.PetTypeName)
                        ? request.PetTypeName.Trim()
                        : request.PetTypeId > 0
                            ? await _context.PetTypes
                                .Where(t => t.PetTypeId == request.PetTypeId)
                                .Select(t => t.TypeName)
                                .FirstOrDefaultAsync()
                            : null,
                    PetBreedSnapshot = string.IsNullOrWhiteSpace(request.Breed)
                        ? null
                        : request.Breed.Trim(),
                    NeedsReview = needsReview,
                    ClerkMessage = needsReview
                        ? string.IsNullOrWhiteSpace(request.PetName)
                            ? "Pet information is missing. Clerk must create a pet profile."
                            : pet == null
                                ? "Pet is not registered. Clerk must create this pet before approval."
                                : "Pet information needs clerk verification."
                        : null,

                    CustomerName = customer.FullName,
                    Phone = customer.Phone,
                    Email = customer.Email,

                    AppointmentDate = request.AppointmentDate,
                    Status = needsReview ? "Needs Review" : "Pending",
                    Notes = request.Notes,
                    CreatedAt = DateTime.Now
                };

                // 6. Tạo AppointmentDetail cho từng dịch vụ
                foreach (var service in services)
                {
                    appointment.Details.Add(new AppointmentDetail
                    {
                        ServiceId = service.ServiceId,
                        Quantity = 1,
                        UnitPrice = service.Price,
                        EmployeeId = null,
                        Notes = null
                    });
                }

                _context.Appointments.Add(appointment);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public void DeleteAppointment(Appointment appointment)
        {
            ArgumentNullException.ThrowIfNull(appointment);
            var tracked = _context.Appointments.Include(item => item.Details)
                .FirstOrDefault(item => item.AppointmentId == appointment.AppointmentId)
                ?? throw new InvalidOperationException("The appointment no longer exists.");
            if (tracked.Status is not ("Completed" or "Cancelled"))
                throw new InvalidOperationException("Only completed or rejected appointments can be deleted.");

            _context.Appointments.Remove(tracked);
            _context.SaveChanges();
        }
        public void UpdateAppointment(Appointment appointment)
        {
           /* using var context = new AppDbContext();
            var currAppointment = context.Appointments.FirstOrDefault(s => s.Id == appointment.Id);
            if (currAppointment == null)
            {
                MessageBox.Show("Selected appointment doesnt exist in database");
                return;
            }
            currAppointment.Status = appointment.Status;
            currAppointment.Phone = appointment.Phone;
            try
            {
                context.SaveChanges();
            } catch
            {
                MessageBox.Show("Error updating appointment");
                return;
            } */
        }
    }
}
