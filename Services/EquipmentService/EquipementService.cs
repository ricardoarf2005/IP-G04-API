using AssetLog.Api.DTOs;
using AssetLog.Api.Models;
using AssetLog.Api.Models.Enums;
using AssetLog.Api.Repositories.EquipmentRepository;
using AssetLog.Api.Repositories.UserRepository;

namespace AssetLog.Api.Services.EquipmentService
{
    public class EquipmentService(IEquipmentRepository equipmentRepository, IUserRepository userRepository) : IEquipmentService
    {
        public async Task<EquipmentDto> CreateEquipment(CreateEquipmentDto newEquipment, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(newEquipment.Name))
            {
                throw new ArgumentException("Equipment name cannot be empty.");
            }
            if (newEquipment.MinStock < 0)
            {
                throw new ArgumentException("Minimum stock cannot be negative.");
            }
            if (newEquipment.Stock < 0)
            {
                throw new ArgumentException("Stock cannot be negative.");
            }
            if (newEquipment.Stock < newEquipment.MinStock)
            {
                throw new ArgumentException("Can't create equipment with stock lower than its minimum stock value.");
            }
        
            var equip = new Equipment
            {
                Name = newEquipment.Name,
                Description = newEquipment.Description,
                Category = newEquipment.Category,
                MinStock = newEquipment.MinStock,
                Stock = newEquipment.Stock,
                IsActive = true
            };
            await equipmentRepository.AddEquipment(equip, cancellationToken);
            await equipmentRepository.SaveChangesAsync(cancellationToken);

            return MapToEquipmentDto(equip!);
        }

        public async Task<EquipmentDto> UpdateEquipment(int Id, UpdateEquipmentDto updatedEquipment, bool canModifyStock, CancellationToken cancellationToken = default)
        {
            var equipment = await equipmentRepository.GetEquipmentById(Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Equipment with ID {Id} not found.");

            if (string.IsNullOrWhiteSpace(updatedEquipment.Name))
            {
                throw new ArgumentException("Equipment name cannot be empty.");
            }

            var isChangingStock = updatedEquipment.Stock.HasValue && updatedEquipment.Stock.Value != equipment.Stock;
            var isChangingMinStock = updatedEquipment.MinStock.HasValue && updatedEquipment.MinStock.Value != equipment.MinStock;

            if (!canModifyStock && (isChangingStock || isChangingMinStock))
            {
                throw new UnauthorizedAccessException("Only an IT Manager can modify equipment stock or minimum stock.");
            }

            if (updatedEquipment.MinStock.HasValue && updatedEquipment.MinStock.Value < 0)
            {
                throw new ArgumentException("Minimum stock cannot be negative.");
            }
            if (updatedEquipment.Stock.HasValue && updatedEquipment.Stock.Value < 0)
            {
                throw new ArgumentException("Stock cannot be negative.");
            }

            if (updatedEquipment.Name != null)
            {
                equipment.Name = updatedEquipment.Name;
            }
            if (updatedEquipment.Description != null)
            {
                equipment.Description = updatedEquipment.Description;
            }
            if (updatedEquipment.Category != null)
            {
                equipment.Category = updatedEquipment.Category.Value;
            }
            if (updatedEquipment.MinStock.HasValue)
            {
                equipment.MinStock = updatedEquipment.MinStock.Value;
            }
            if (updatedEquipment.Stock.HasValue)
            {
                equipment.Stock = updatedEquipment.Stock.Value;
            }

            await equipmentRepository.SaveChangesAsync(cancellationToken);

            return MapToEquipmentDto(equipment);
        }
        public async Task<EquipmentDto> GetEquipmentByIdAsync(int Id, CancellationToken cancellationToken = default)
        {
            var equipment = await equipmentRepository.GetEquipmentById(Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Equipment with ID {Id} not found.");
            return MapToEquipmentDto(equipment);
        }

        public async Task<List<EquipmentDto>> GetEquipmentByUserId(int userId, CancellationToken cancellationToken = default)
        {
            var users = await userRepository.GetUserById(userId, cancellationToken)
            ?? throw new KeyNotFoundException($"User with ID {userId} was not found.");

            var equipment = await equipmentRepository.GetEquipmentsByUserId(userId, cancellationToken);
            return equipment.Select(MapToEquipmentDto).ToList();


        }

        public async Task<List<EquipmentDto>> GetAllEquipment(CancellationToken cancellationToken = default)
        {
            var equipments = await equipmentRepository.GetAllEquipment(cancellationToken);
            return equipments.Select(MapToEquipmentDto).ToList();
        }

        public async Task<EquipmentDto> DeactivateEquipment(int Id, CancellationToken cancellationToken = default)
        {
            var equipment = await equipmentRepository.GetEquipmentById(Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Equipment with ID {Id} not found.");

            equipment.IsActive = false;
            await equipmentRepository.SaveChangesAsync(cancellationToken);

            return MapToEquipmentDto(equipment);
        }

        public async Task<EquipmentDto> ActivateEquipment(int Id, CancellationToken cancellationToken = default)
        {
            var equipment = await equipmentRepository.GetEquipmentById(Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Equipment with ID {Id} not found.");

            equipment.IsActive = true;
            await equipmentRepository.SaveChangesAsync(cancellationToken);

            return MapToEquipmentDto(equipment);
        }

        private static EquipmentDto MapToEquipmentDto(Equipment equipment)
        {
            return new EquipmentDto
            {
                Id = equipment.Id,
                Name = equipment.Name,
                Description = equipment.Description,
                Category = equipment.Category,
                IsActive = equipment.IsActive,
                MinStock = equipment.MinStock,
                Stock = equipment.Stock
            };
        }
    }


}