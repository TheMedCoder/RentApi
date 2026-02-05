using FluentValidation;
using RentARideApplication.DTOs.Rental;

namespace RentARideApplication.Validators
{
    public class CreateRentalRequestValidator : AbstractValidator<CreateRentalRequest>
    {
        public CreateRentalRequestValidator()
        {
            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate)
                .WithMessage("End Date must be greater than Start Date.");
        }
    }
}
