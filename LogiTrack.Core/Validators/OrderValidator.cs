using FluentValidation;
using LogiTrack.Core.Models;

namespace LogiTrack.Core.Validators;

public class OrderValidator : AbstractValidator<Order>
{
    public OrderValidator()
    {
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Items).NotNull();
    }
}
