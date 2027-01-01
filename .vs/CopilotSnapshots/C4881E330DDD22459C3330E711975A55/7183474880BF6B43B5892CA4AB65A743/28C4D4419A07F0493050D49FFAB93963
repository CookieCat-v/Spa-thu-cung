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
        private AppDbContext _context;
        public AppointmentService(AppDbContext context)
        {
            _context = context;
        }
        public List<Appointment> GetAppointment()
        {
           
            return _context.Appointments.ToList();
        }


        public async Task AddAppointmentAsync(BookingRequest request)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Kiểm tra thông tin booking
                if (string.IsNullOrWhiteSpace(request.CustomerName))
                    throw new Exception("Vui lòng nhập tên khách hàng.");

                if (string.IsNullOrWhiteSpace(request.Phone))
                    throw new Exception("Vui lòng nhập số điện thoại.");

                if (request.AppointmentDate == default)
                    throw new Exception("Ngày đặt lịch không hợp lệ.");

                // 2. Tìm Customer theo CustomerId hiện tại
                Customer? customer = null;

                if (request.CustomerId.HasValue)
                {
                    customer = await _context.Customers
                        .FirstOrDefaultAsync(c =>
                            c.CustomerId == request.CustomerId.Value);
                }

                // Nếu chưa có CustomerId hoặc ID không tồn tại,
                // thử tìm theo số điện thoại
                if (customer == null)
                {
                    customer = await _context.Customers
                        .FirstOrDefaultAsync(c =>
                            c.Phone == request.Phone.Trim());
                }

                // 3. Nếu Customer chưa tồn tại thì tạo mới
                if (customer == null)
                {
                    customer = new Customer
                    {
                        FullName = request.CustomerName.Trim(),
                        Phone = request.Phone.Trim(),
                        Email = request.Email?.Trim()
                    };

                    _context.Customers.Add(customer);

                    await _context.SaveChangesAsync();
                }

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
                        PetType? petType = null;
                        if (!string.IsNullOrWhiteSpace(request.PetTypeName))
                        {
                            petType = await _context.PetTypes
                                .FirstOrDefaultAsync(t => t.TypeName == request.PetTypeName);
                        }
                        if (petType == null && request.PetTypeId > 0)
                        {
                            petType = await _context.PetTypes
                                .FirstOrDefaultAsync(t => t.PetTypeId == request.PetTypeId);
                        }

                        petType ??= await _context.PetTypes
                            .FirstOrDefaultAsync(t => t.TypeName == "Other")
                            ?? await _context.PetTypes.FirstOrDefaultAsync();

                        if (petType == null)
                            throw new Exception("Chưa có loại thú cưng trong hệ thống.");

                        pet = new Pet
                        {
                            CustomerId = customer.CustomerId,
                            PetTypeId = petType.PetTypeId,
                            PetName = petName,
                            Breed = string.IsNullOrWhiteSpace(request.Breed)
                                ? null
                                : request.Breed.Trim()
                        };
                        _context.Pets.Add(pet);
                        await _context.SaveChangesAsync();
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
                        ? "Pet information needs clerk verification."
                        : null,

                    // Lưu thông tin Customer tại thời điểm booking
                    CustomerName = request.CustomerName.Trim(),
                    Phone = request.Phone.Trim(),
                    Email = request.Email?.Trim(),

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
           /* using var context = new AppDbContext();
            if (appointment != null)
            {
                context.Appointments.Remove(appointment);
                try
                {
                    context.SaveChanges();
                }
                catch
                {
                    MessageBox.Show("Error deleting appointment");
                    return;
                }
            }*/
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
