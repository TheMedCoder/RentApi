using FluentValidation;
using RentARideApplication.DTOs.Vehicle;

namespace RentARideApplication.Validators
{
    public class CreateVehicleRequestValidator : AbstractValidator<CreateVehicleRequest>
    {
        public CreateVehicleRequestValidator()
        {
            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("Model is required.")
                .MaximumLength(100).WithMessage("Model must not exceed 100 characters.");

            RuleFor(x => x.LicensePlate)
                .NotEmpty().WithMessage("License Plate is required.")
                .MaximumLength(20).WithMessage("License Plate must not exceed 20 characters.");

            RuleFor(x => x.Year)
                .GreaterThan(1900).WithMessage("Year must be greater than 1900.")
                .LessThanOrEqualTo(DateTime.UtcNow.Year + 1).WithMessage($"Year cannot be in the future.");

            RuleFor(x => x.DailyPrice)
                .GreaterThan(0).WithMessage("Daily Price must be greater than 0.");

            RuleFor(x => x.VehicleTypeId)
                .GreaterThan(0).WithMessage("Vehicle Type ID is required and must be valid.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid Vehicle Status.");
        }
    }
}
